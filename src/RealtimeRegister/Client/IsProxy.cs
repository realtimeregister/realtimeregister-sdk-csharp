// The IsProxy interface: domain availability over a line protocol of its own on a host of its own,
// so it is no part of the REST api or of RealtimeRegisterClient. The host and the key are the caller's to
// supply - never bake them in.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace RealtimeRegister
{
    /// <summary>
    /// No session with IsProxy, or no answer on it that can be read. No api error: IsProxy is no part
    /// of the rest api, and this is no ApiException.
    /// </summary>
    public class IsProxyConnectionException : Exception
    {
        /// <summary>No session, or no answer that can be read, and why.</summary>
        /// <param name="message">What went wrong.</param>
        /// <param name="innerException">What .NET reported, if anything.</param>
        public IsProxyConnectionException(string message, Exception? innerException = null) : base(message, innerException)
        {
        }
    }

    /// <summary>What IsProxy answers for one domain name.</summary>
    public sealed class IsProxyDomain
    {
        /// <summary>The check failed at the registry.</summary>
        public const string StatusError = "error";
        /// <summary>The name can be registered.</summary>
        public const string StatusAvailable = "available";
        /// <summary>The name is taken.</summary>
        public const string StatusNotAvailable = "not available";
        /// <summary>The name is not a valid domain name for the extension.</summary>
        public const string StatusInvalidDomain = "invalid domain";

        /// <summary>An answer, for a test or a fake; IsProxy builds its own.</summary>
        /// <param name="domain">The domain name.</param>
        /// <param name="status">The status, one of the Status constants.</param>
        /// <param name="extras">What a function added.</param>
        public IsProxyDomain(string domain, string status, IReadOnlyDictionary<string, string> extras)
        {
            Domain = domain;
            Status = status;
            Extras = extras;
        }

        /// <summary>The domain name, as IsProxy answered it.</summary>
        public string Domain { get; }

        /// <summary>The status, one of the Status constants.</summary>
        public string Status { get; }

        /// <summary>What a function added: type, price and currency with premium, reason with reason.</summary>
        public IReadOnlyDictionary<string, string> Extras { get; }

        /// <summary>Whether the name can be registered.</summary>
        public bool IsAvailable => Status == StatusAvailable;

        /// <summary>Whether the name is taken.</summary>
        public bool IsNotAvailable => Status == StatusNotAvailable;

        /// <summary>Whether the name is not a valid domain name.</summary>
        public bool IsInvalid => Status == StatusInvalidDomain;

        /// <summary>Whether the check failed.</summary>
        public bool IsError => Status == StatusError;
    }

    /// <summary>
    /// A session with IsProxy. It opens at the first call and stays open, which is what makes the
    /// interface fast: <see cref="Close"/> ends it, as does the end of a using block. An object can be
    /// shared between threads and tasks: calls take turns on the session.
    ///
    /// Every session is encrypted: STARTTLS first, a certificate verified against the host, and only
    /// then the key. A server that refuses is an error, and the key is never sent in the clear.
    /// </summary>
    public sealed class IsProxy : IDisposable
    {
        /// <summary>The port IsProxy listens on.</summary>
        public const int DefaultPort = 2001;

        /// <summary>How long to wait for the connection itself.</summary>
        public static readonly TimeSpan DefaultConnectTimeout = TimeSpan.FromSeconds(10);

        /// <summary>How long to wait for the next line of an answer.</summary>
        public static readonly TimeSpan DefaultReadTimeout = TimeSpan.FromSeconds(60);

        // how many checks go out at once: both sides stop to write once their buffers fill up
        private const int Burst = 100;

        private static readonly Regex Ok = new Regex(@"^100\s+ok\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex LoginOk = new Regex(@"^100\s+login ok\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex Code = new Regex(@"^\d{3}\s", RegexOptions.ECMAScript);
        private static readonly Regex Answer = new Regex(@"^(?<domain>\S+)\s+(?<status>[^()\s][^()]*?)(?:\s*\((?<extras>.*)\))?$");
        private static readonly Regex ExtraSeparator = new Regex(@"(?<!\\),");
        private static readonly Regex Escape = new Regex(@"\\([(),])");
        private static readonly Regex NotInACommand = new Regex(@"[\s\x00-\x1F\x7F]");

        private readonly string _host;
        private readonly string _apiKey;
        private readonly int _port;
        private readonly TimeSpan _readTimeout;
        private readonly TimeSpan _connectTimeout;
        private readonly List<string> _enabled = new List<string>();
        private readonly SemaphoreSlim _turn = new SemaphoreSlim(1, 1);
        private readonly byte[] _chunk = new byte[65536];
        private readonly List<byte> _buffer = new List<byte>();
        private TcpClient? _client;
        private Stream? _stream;

        /// <exception cref="ArgumentException">The key holds whitespace or a control character, which
        /// would end the command it goes in. The message never carries the key.</exception>
        public IsProxy(string host, string apiKey, int port = DefaultPort, TimeSpan? readTimeout = null, TimeSpan? connectTimeout = null)
        {
            RefuseInCommand(apiKey, "the api key");
            _host = host;
            _apiKey = apiKey;
            _port = port;
            _readTimeout = readTimeout ?? DefaultReadTimeout;
            _connectTimeout = connectTimeout ?? DefaultConnectTimeout;
        }

        /// <exception cref="IsProxyConnectionException">No session or no readable answer.</exception>
        /// <exception cref="ArgumentException">The name holds whitespace or a control character.</exception>
        public IsProxyDomain Check(string domain, string tld) => CheckAsync(domain, tld).GetAwaiter().GetResult();

        /// <inheritdoc cref="Check"/>
        public async Task<IsProxyDomain> CheckAsync(string domain, string tld, CancellationToken cancellationToken = default) =>
            (await CheckManyAsync(domain, new[] { tld }, cancellationToken).ConfigureAwait(false))[0];

        /// <summary>
        /// Checks the name under each tld at once, as the api answers them side by side. The result has
        /// the order of the tlds, without a repeated one. Throws as <see cref="Check"/> does.
        /// </summary>
        public List<IsProxyDomain> CheckMany(string domain, IEnumerable<string> tlds) => CheckManyAsync(domain, tlds).GetAwaiter().GetResult();

        /// <inheritdoc cref="CheckMany"/>
        public async Task<List<IsProxyDomain>> CheckManyAsync(string domain, IEnumerable<string> tlds, CancellationToken cancellationToken = default)
        {
            var names = tlds.Select(tld => domain + "." + tld).Distinct().ToList();
            foreach (var name in names)
            {
                RefuseInCommand(name, "the domain name");
            }
            var results = new List<IsProxyDomain>(names.Count);
            foreach (var burst in names.Chunk(Burst))
            {
                results.AddRange(await OnSessionAsync(token => CheckBurstAsync(burst, token), cancellationToken).ConfigureAwait(false));
            }
            return results;
        }

        /// <summary>
        /// Turns on a function of the interface - premium adds a price to a premium name and reason why
        /// a name is invalid, where the api gives one - for this session and the next. Returns whether
        /// the api took it, and throws as <see cref="Check"/> does.
        /// </summary>
        public bool Enable(string function) => EnableAsync(function).GetAwaiter().GetResult();

        /// <inheritdoc cref="Enable"/>
        public Task<bool> EnableAsync(string function, CancellationToken cancellationToken = default)
        {
            RefuseInCommand(function, "the function");
            return OnSessionAsync(async token =>
            {
                if (!await SendEnableAsync(function, token).ConfigureAwait(false))
                {
                    return false;
                }
                if (!_enabled.Contains(function))
                {
                    _enabled.Add(function);
                }
                return true;
            }, cancellationToken);
        }

        /// <summary>Ends the session, if there is one. The next call opens another.</summary>
        public void Close()
        {
            _turn.Wait();
            try
            {
                if (_stream != null)
                {
                    try
                    {
                        _stream.Write(Encoding.UTF8.GetBytes("QUIT\r\n"));
                        _stream.Flush();
                    }
                    catch (Exception e) when (e is IOException or ObjectDisposedException)
                    {
                        // it is ending anyway
                    }
                }
                Drop();
            }
            finally
            {
                _turn.Release();
            }
        }

        /// <inheritdoc cref="Close"/>
        public void Dispose() => Close();

        // Runs the exchange on the session, and once more on a new one if a session left open from
        // earlier fails: the api closes one it has had enough of, which shows only when it is used.
        // Nothing here changes anything at the api, so a second try is safe.
        private async Task<T> OnSessionAsync<T>(Func<CancellationToken, Task<T>> exchange, CancellationToken cancellationToken)
        {
            await _turn.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var reused = _stream != null;
                try
                {
                    await ConnectAsync(cancellationToken).ConfigureAwait(false);
                    return await exchange(cancellationToken).ConfigureAwait(false);
                }
                catch (IsProxyConnectionException) when (reused)
                {
                }
                await ConnectAsync(cancellationToken).ConfigureAwait(false);
                return await exchange(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // a late answer on this session would be read as the answer to the next check
                Drop();
                throw;
            }
            finally
            {
                _turn.Release();
            }
        }

        private async Task ConnectAsync(CancellationToken cancellationToken)
        {
            if (_stream != null)
            {
                return;
            }
            var client = new TcpClient();
            using (var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                deadline.CancelAfter(_connectTimeout);
                try
                {
                    await client.ConnectAsync(_host, _port, deadline.Token).ConfigureAwait(false);
                }
                catch (Exception e) when (e is SocketException or IOException || (e is OperationCanceledException && !cancellationToken.IsCancellationRequested))
                {
                    client.Dispose();
                    throw new IsProxyConnectionException($"cannot connect to IsProxy at {_host}:{_port}: {e.Message}", e);
                }
                catch
                {
                    client.Dispose();
                    throw;
                }
            }
            _client = client;
            _stream = client.GetStream();
            _buffer.Clear();

            await WriteAsync("STARTTLS", cancellationToken).ConfigureAwait(false);
            var answer = await ReadAsync(cancellationToken).ConfigureAwait(false);
            if (!Ok.IsMatch(answer))
            {
                throw Fail($"IsProxy refused STARTTLS, so the key was not sent: {answer}");
            }
            // what is already here came in the clear: read after the handshake, it would pass for an
            // answer from inside it
            if (_buffer.Count > 0)
            {
                throw Fail($"IsProxy at {_host} sent more before the encryption than it should, so the key was not sent");
            }
            await EncryptAsync(cancellationToken).ConfigureAwait(false);
            await WriteAsync($"LOGIN {_apiKey}", cancellationToken).ConfigureAwait(false);
            answer = await ReadAsync(cancellationToken).ConfigureAwait(false);
            if (!LoginOk.IsMatch(answer))
            {
                throw Fail($"IsProxy refused the login: {answer}");
            }
            foreach (var function in _enabled)
            {
                if (!await SendEnableAsync(function, cancellationToken).ConfigureAwait(false))
                {
                    throw Fail($"IsProxy no longer takes the function {function}");
                }
            }
        }

        private async Task EncryptAsync(CancellationToken cancellationToken)
        {
            var secure = new SslStream(_stream!, leaveInnerStreamOpen: false);
            _stream = secure;
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            deadline.CancelAfter(_readTimeout);
            try
            {
                await secure.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
                {
                    TargetHost = _host,
                    EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
                }, deadline.Token).ConfigureAwait(false);
            }
            catch (Exception e) when (e is AuthenticationException or IOException || (e is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                throw Fail($"no TLS session with IsProxy at {_host}, so the key was not sent: is its certificate valid for this host? {e.Message}", e);
            }
        }

        private async Task<bool> SendEnableAsync(string function, CancellationToken cancellationToken)
        {
            await WriteAsync($"ENABLE {function}", cancellationToken).ConfigureAwait(false);
            return Ok.IsMatch(await ReadAsync(cancellationToken).ConfigureAwait(false));
        }

        // The checks go out together and the answers come as they are ready, in any order.
        private async Task<List<IsProxyDomain>> CheckBurstAsync(string[] names, CancellationToken cancellationToken)
        {
            await WriteAsync(string.Join("\r\n", names.Select(name => $"IS {name}")), cancellationToken).ConfigureAwait(false);
            var results = new List<IsProxyDomain>(names.Length);
            for (var i = 0; i < names.Length; i++)
            {
                results.Add(Parse(await ReadAsync(cancellationToken).ConfigureAwait(false)));
            }
            var positions = new Dictionary<string, int>();
            for (var position = 0; position < names.Length; position++)
            {
                positions[names[position].ToLowerInvariant()] = position;
            }
            return results.OrderBy(result => positions.TryGetValue(result.Domain.ToLowerInvariant(), out var at) ? at : names.Length).ToList();
        }

        // <domain> <status>, then (key=value,...) when a function adds to it, with (, ) and , in a value
        // escaped by a backslash. A status this client does not know yet is kept.
        private IsProxyDomain Parse(string line)
        {
            var match = Answer.Match(line);
            // `400 not authenticated` has the shape of an answer, and is an error
            if (Code.IsMatch(line) || !match.Success)
            {
                throw Fail($"an answer from IsProxy that is no check result: {line}");
            }
            var extras = new Dictionary<string, string>();
            var listed = match.Groups["extras"].Value;
            if (listed.Length > 0)
            {
                foreach (var extra in ExtraSeparator.Split(listed))
                {
                    var separator = extra.IndexOf('=');
                    var key = separator < 0 ? extra : extra.Substring(0, separator);
                    var value = separator < 0 ? "" : extra.Substring(separator + 1);
                    extras[key] = Escape.Replace(value, "$1");
                }
            }
            return new IsProxyDomain(match.Groups["domain"].Value, match.Groups["status"].Value, extras);
        }

        private async Task WriteAsync(string command, CancellationToken cancellationToken)
        {
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            deadline.CancelAfter(_readTimeout);
            try
            {
                await _stream!.WriteAsync(Encoding.UTF8.GetBytes(command + "\r\n"), deadline.Token).ConfigureAwait(false);
                await _stream.FlushAsync(deadline.Token).ConfigureAwait(false);
            }
            catch (Exception e) when (e is IOException or ObjectDisposedException or NullReferenceException || (e is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                throw Fail($"the connection to IsProxy at {_host} was lost", e);
            }
        }

        private async Task<string> ReadAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                var end = _buffer.IndexOf((byte)'\n');
                if (end >= 0)
                {
                    var line = Encoding.UTF8.GetString(_buffer.GetRange(0, end).ToArray());
                    _buffer.RemoveRange(0, end + 1);
                    return line.Trim();
                }
                using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                deadline.CancelAfter(_readTimeout);
                int count;
                try
                {
                    count = await _stream!.ReadAsync(_chunk.AsMemory(), deadline.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException e) when (!cancellationToken.IsCancellationRequested)
                {
                    throw Fail($"IsProxy at {_host} did not answer within {_readTimeout.TotalSeconds} seconds", e);
                }
                catch (Exception e) when (e is IOException or ObjectDisposedException)
                {
                    throw Fail($"the connection to IsProxy at {_host} was lost", e);
                }
                if (count == 0)
                {
                    throw Fail($"the connection to IsProxy at {_host} was lost");
                }
                _buffer.AddRange(_chunk.AsSpan(0, count).ToArray());
            }
        }

        // Ends the session, as a late answer on it would be read as the answer to the next check.
        private IsProxyConnectionException Fail(string message, Exception? cause = null)
        {
            Drop();
            return new IsProxyConnectionException(message, cause);
        }

        private void Drop()
        {
            _stream?.Dispose();
            _client?.Dispose();
            _stream = null;
            _client = null;
        }

        // It goes into a command of words on one line, so anything else would end the word or the
        // command: a line break in a name sends a command of its own, and a space in IS makes the first
        // word an api key. The message never carries the value.
        private static void RefuseInCommand(string value, string what)
        {
            if (string.IsNullOrEmpty(value) || NotInACommand.IsMatch(value))
            {
                throw new ArgumentException($"{what} is empty or holds whitespace or a control character, so it is refused");
            }
        }
    }
}
