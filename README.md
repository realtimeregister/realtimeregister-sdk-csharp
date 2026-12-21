# RealtimeRegister

The .NET client for the [Realtime Register API](https://realtimeregister.com/docs/api/):
domains, contacts, DNS, SSL certificates and the rest of the REST API, for .NET 10 and later.

- API version: 2.18.0

## Installation

> **Beta.** This is a 0.x version: its surface can still change from one minor version to the
> next. Pin the minor: NuGet restores the lowest version a reference allows, so the version
> below stays until you change it.

From [NuGet](https://www.nuget.org/packages/RealtimeRegister):

```
dotnet add package RealtimeRegister --version 0.1.0
```

## Getting started

`RealtimeRegisterClient` is the one entry point, with a property per group of operations:
`client.Domains`, `client.Contacts`, `client.Dns` and the rest. Build one and keep it for the
life of the application; it is safe to share between threads, and disposing it closes its
connections. A client talks to production, or with `environment: ApiEnvironment.Ote` to OT&E,
the test environment with keys of its own. Keep the api key out of the code. A key holding a
control character, such as the newline it was read from a file with, is refused with an
`ArgumentException` when the client is built, and the message leaves the key out.

```csharp
using RealtimeRegister;
using RealtimeRegister.Client;
using RealtimeRegister.Model;

using var client = new RealtimeRegisterClient(
    Environment.GetEnvironmentVariable("RTR_API_KEY") ?? throw new InvalidOperationException("RTR_API_KEY is not set"),
    customer: Environment.GetEnvironmentVariable("RTR_CUSTOMER"));

// one page of domains
DomainsList page = client.Domains.ListDomains(limit: 10);

// how many a listing matches, without reading any
long dotCom = client.Domains.CountDomains(filter: new[] { DomainFilter.Tld.Eq("com") });

// every domain, read a page at a time as the loop needs them
foreach (Domain domain in client.Domains.ListDomainsAll(limit: 100))
{
    Console.WriteLine($"{domain.DomainName} expires {domain.ExpiryDate:d}");
}

// every domain in one request, each row read off the answer as it arrives: a row holds
// the domain name and the fields named, and reads the rest as null
foreach (SparseDomain row in client.Domains.ExportDomains(new[] { DomainFields.ExpiryDate }))
{
    Console.WriteLine($"{row.DomainName} expires {row.ExpiryDate:d}");
}

// a read of some fields only answers with the Sparse type, every property optional
SparseDomain some = client.Domains.GetDomainSparse("example.com", new[] { DomainFields.ExpiryDate });

// what a command would cost, without carrying it out; the client fills in its customer
var command = new CreateDomainCommand(registrant: "mycontact", period: 12);
QuoteResponse price = client.Domains.CreateDomainAsQuote("example.com", command);

// a command that starts a process answers with the process: its id, which the
// notifications and GetProcess refer to, and IsAsync, true when the api only accepted the
// command and a notification follows
ProcessResponse<CreateDomainResponse> created = client.Domains.CreateDomain("example.com", command);
if (created.IsAsync && created.ProcessId is long processId)
{
    Console.WriteLine($"registration of example.com continues as process {processId}");
}

// a command the api answers with its status alone is no different: CancelProcess starts no
// process, so ProcessId is null, and IsAsync is true when the api only accepted the
// cancellation
ProcessResponse cancelled = client.Processes.CancelProcess(5002134197);
```

Every method has an `...Async` variant that takes a `CancellationToken`, and every operation
a `...WithHttpInfo` variant answering with the response's status and headers next to its body.
What the client builds on an operation - `Count...`, `...Pages`, `...All`, `Export...`,
`...Cached` - has no `...WithHttpInfo`.
Each group is an interface (`IDomainsApi`, `IContactsApi`, ...), so a test can fake it.

## Errors

A failed call throws an `ApiException`. When the api answered with an error, the exception is
named after the api's error type and carries its body, typed, on `Model`: `ObjectExistsException`
for `ObjectExists`, `ProcessException`, `ValidationApiException` and so on. Each is a
`DiscriminatedApiException`, which is also what an error type added to the api after this
client was built arrives as. `StatusCode`, `Body` and `Headers` are the answer's, and
`ProcessId` is the process the call belongs to, when the api had started one.

```csharp
try
{
    client.Domains.CreateDomain("example.com", command);
}
catch (ObjectExistsException error)
{
    Console.WriteLine($"{error.Model.Identifier} is registered already");
}
catch (DiscriminatedApiException error)
{
    Console.WriteLine($"{error.Model.Type}: {error.Model.Message}");
}
```

An answer the client cannot read is an `ApiException` with the status the api sent. With a
process id the api did take the command: look the process up rather than send it again.

## Listings

A listing reads a page; `...Pages` reads every page and `...All` every record, one request
per page as the loop needs them. Those requests are independent listings, so a record
created or deleted while they are read can be missed or seen twice. When the result has to
be complete, export it: `Export...` is every matching record in one request, read row by
row as it arrives and never held whole, and `Export...To` writes the answer to a stream as
the api sent it, to put an export on disk or through a pipe.

```csharp
using (var file = File.Create("domains.json"))
{
    client.Domains.ExportDomainsTo(file, new[] { DomainFields.ExpiryDate, DomainFields.AutoRenew });
}
```

A listing's `filter` takes a list of conditions, each sent as one query parameter
(`field=value` for `eq`, `field:op=value` otherwise) in the order given. The same field
may repeat: the api matches what meets every condition. Each listing has a filter class
(`DomainFilter` for `ListDomains`, `ProcessFilter` for `ListProcesses`, ...) with a field
for every field it documents, and an order class (`DomainOrder`):

```csharp
var expiring = client.Domains.ListDomains(
    filter: new[]
    {
        DomainFilter.DomainName.NotLike("a%"),
        DomainFilter.ExpiryDate.Lt(DateTimeOffset.UtcNow.AddMonths(1)),
        DomainFilter.Status.IsIn(DomainStatus.Ok, DomainStatus.ClientHold),
    },
    order: new[] { DomainOrder.ExpiryDateDesc, DomainOrder.DomainName });

// a field known only as text
var custom = client.Domains.ListDomains(filter: new[] { DomainFilter.Field("customField").Eq("x") });
```

`DomainOrder.FromText("-customField")` and `DomainFields.FromText("customField")` are an
order value and a field known only as text. A listing's conditions, order values and fields
fit that listing and no other: the compiler refuses the rest. A field has one method per
operator its kind allows:

| kind | field | methods |
| --- | --- | --- |
| text | `TextField<TListing>` | `Eq Ne Like NotLike Gt Lt Gte Lte IsIn NotIn IsNull NotNull` |
| number | `NumberField<T, TListing>` | `Eq Ne Gt Lt Gte Lte IsIn NotIn IsNull NotNull` |
| time | `TimeField<TListing>` | `Eq Gt Lt Gte Lte IsNull NotNull` |
| boolean | `BooleanField<TListing>` | `Eq Ne IsNull NotNull` |
| enum | `EnumField<T, TListing>` | `Eq Ne Like NotLike IsIn NotIn IsNull NotNull` |

Values go out as the api reads them: an enum as the api spells it (`Like`/`NotLike` take a
pattern), a number in invariant culture, a time in UTC. A condition the api would misread
is refused with an `ArgumentException` when it is built: a field name that is not ASCII
letters, an empty `IsIn`/`NotIn`, and a value of one that contains a comma.

## Enums

An enum member is named in C# style (`DomainStatus.ClientHold`) and goes over the wire as
the api spells it (`CLIENT_HOLD`). A value the api added after this client was built reads
as the enum's `Unrecognized` member rather than failing the answer; a request carrying
`Unrecognized` is refused before it is sent, because it stands for no value the api takes.

## Consenting to a charge

Some charges need explicit consent, such as a premium domain or a registrant change:
without it the api refuses the command with a `BillableAcknowledgmentNeededException`.
You consent by sending a quote's lines back as the command's `Billables`; the quote comes
from a quote call before the command, or from the error. `ToCommandBillables()` makes the
billables from a quote, and leaves out a line whose action this client does not know.

```csharp
var transfer = new UpdateDomainCommand(registrant: "newcontact");
try
{
    client.Domains.UpdateDomain("example.com", transfer);
}
catch (BillableAcknowledgmentNeededException error)
{
    transfer.Billables = error.Model.Quote.ToCommandBillables();
    client.Domains.UpdateDomain("example.com", transfer);
}
```

## Dates and times

A time in a command or a filter is sent in UTC: a `DateTime` of kind `Local` is converted
from local time, and one of kind `Unspecified` - what `new DateTime(2025, 1, 2)` and
`DateTime.Parse` of a text without a zone give you - is taken as UTC. Build it with
`DateTimeKind.Utc`, or from a `DateTimeOffset`, to say what you mean.

## Reference data

TLD metadata, brand locales, countries, providers, price lists and the other reference
data have a `...Cached` method that answers from the client's cache for as long as the api
documents the data to hold, a day for most. The plain method always asks the api. The
cache is the client's own, in memory, unless it is given another, such as one over a
distributed cache that several processes share:

```csharp
var info = client.Providers.InfoTldCached("com");
info = client.Providers.InfoTldCached("com"); // answered from the cache

using var shared = new RealtimeRegisterClient(
    Environment.GetEnvironmentVariable("RTR_API_KEY")!,
    cache: myRedisCache); // any ICacheProvider
```

An entry's key starts with the api's address and the client's customer, so a cache two
clients share keeps their answers apart. The customer handle is no secret: that separates
tenants in a store you control, and is no protection against whoever can read the store.

## Binary content

A certificate download hands back the certificate's bytes, decoded from the base64 the api
sends. What they are depends on `format`: `Zip` a zip archive, `Crt`, `Csr`, `CaBundle` and
`Fullchain` PEM text, `Pkcs7` a PKCS#7 container, `Ca` a json array.
`DownloadCertificateWithHttpInfo` keeps the base64 text.

```csharp
File.WriteAllBytes("certificate.zip", client.Ssl.DownloadCertificate(5002000549, CertificateFormat.Zip));
```

## When a command's answer is lost

A command (POST, PUT, PATCH, DELETE) is sent once. When no answer comes - the connection
failed, or the api went past the client's deadline - the call throws an
`ApiTransportException` and is not resent: the api may have acted on it, and a second
`CreateDomain` or `RenewDomain` could register or charge twice. Cancelling the call through
its `CancellationToken` throws the `OperationCanceledException` .NET raises for it.

To find out whether a command ran, list the processes for its object since just before the
call:

```csharp
var sentAt = DateTimeOffset.UtcNow.AddMinutes(-1); // allow for clock skew
try
{
    client.Domains.CreateDomain("example.com", command);
}
catch (ApiTransportException)
{
    var found = client.Processes.ListProcesses(filter: new[]
    {
        ProcessFilter.Type.Eq("domain"),
        ProcessFilter.Identifier.Eq("example.com"),
        ProcessFilter.Action.Eq("create"),
        ProcessFilter.CreatedDate.Gte(sentAt),
    });
    // a process found: the command ran; none: it never arrived, and sending it again is safe
}
```

The deadlines are idle deadlines: one minute for a read, five for a command and an hour for
an export, each the longest the api may go without sending anything. `readTimeout`,
`writeTimeout` and `exportTimeout` change them.

## Logging, a proxy, a test double

`middleware` takes `DelegatingHandler`s, the first seeing a request first: a logger, or a
test double that answers instead of calling `base.SendAsync`. The client owns them from
then on. `proxy` takes an `IWebProxy`; without one, the client takes .NET's default proxy,
which reads `HTTPS_PROXY` and `NO_PROXY` from the environment. `handler` takes the handler
that sends the requests, such as one from `IHttpMessageHandlerFactory` to share the
application's connection pool; it stays yours, and disposing the client leaves it alone.

```csharp
using var logged = new RealtimeRegisterClient(
    Environment.GetEnvironmentVariable("RTR_API_KEY")!,
    middleware: new DelegatingHandler[] { new LoggingHandler() },
    proxy: new System.Net.WebProxy("http://proxy.internal:3128"));
```

## IsProxy

The [IsProxy interface](https://realtimeregister.com/docs/api/isproxy/) is the fastest way to
check many domain names. It is a protocol of its own on a host of its own, so it has a client
of its own. A session stays open between calls, because opening one is what costs the time;
dispose it to end it. One can be shared between threads and tasks, and every call has an
`...Async` variant.

```csharp
using var isProxy = new IsProxy("is.yoursrs.com", Environment.GetEnvironmentVariable("RTR_API_KEY")!);

var result = isProxy.Check("example", "com");
Console.WriteLine($"{result.Domain} {(result.IsAvailable ? "is available" : "is not available")}");

// these go out together, and the api answers them side by side
isProxy.Enable("premium");
foreach (var each in isProxy.CheckMany("example", new[] { "nl", "com", "net", "org" }))
{
    Console.WriteLine($"{each.Domain} {each.Status} {each.Extras.GetValueOrDefault("price")}");
}
```

Every session is encrypted: `STARTTLS`, a certificate verified against the host, and only
then the key. No session, an answer that cannot be read and a wait past the read deadline
each throw an `IsProxyConnectionException`. The test environment is `is.yoursrs-ote.com`.

## When the api is busy

The api runs only so many of a customer's commands at the same time. When that many are
running and the short queue behind them is full too, it turns the next command away with
`429 Too Many Requests`, before running it. The call throws `TooManyRequestsException`:
nothing was done and no process was started, so the same call is safe to send again once
one of the customer's running commands has finished. The client does not resend on its own.

```csharp
try
{
    client.Domains.CreateDomain("example.com", command);
}
catch (TooManyRequestsException)
{
    // nothing ran: send it again once one of the customer's commands has finished
}
```

## Source

This client is generated from the API description, and published from
<https://github.com/realtimeregister/realtimeregister-sdk-csharp>: report issues there.
