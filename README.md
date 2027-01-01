# Storm.Api
Framework to build APIs

## Elasticsearch logging

Register the logger in `Startup.ConfigureServices` with `RegisterElasticSearchLogger(services)` or `RegisterElasticSearchHostedLogger(services)`. Both read the `ElasticSearch` configuration section by default:

```json
{
  "ElasticSearch": {
    "Hosts": "https://es1:9200,https://es2:9200,https://es3:9200",
    "User": "<username>",
    "Password": "<password>",
    "Index": "logs-{year}-{month}",
    "LogLevel": "Information",
    "MaxQueueSizeInMegabytes": 512
  }
}
```

| Key | Description |
|-----|-------------|
| `Host` | URL of a single node or load balancer. |
| `Hosts` | Comma-separated URLs of several nodes of the same cluster. Requests are spread across them and unavailable nodes are skipped. |
| `User`, `Password` | Optional basic authentication, used for every node. Ignored unless both are set. |
| `Index` | Required. Supports the `{year}`, `{month}` and `{day}` placeholders (UTC). |
| `LogLevel` | Minimum level to send. Defaults to `Information`. |
| `MaxQueueSizeInMegabytes` | Memory allowed for logs waiting to be sent. Beyond it, the oldest ones are discarded. Defaults to `512`. |

- Set `Host` or `Hosts`. If both are set, all the listed nodes are used.
- Each URL must include `http://` or `https://`.
- The node list is fixed at startup: nodes are not discovered from the cluster. List data or coordinating nodes rather than dedicated master nodes.
- When Elasticsearch is unavailable, each send is attempted 4 times, then its logs are discarded. Discarded and rejected logs are reported on stderr, never sent to Elasticsearch.

## Changelog

### 10.1.2 (January 1st)

#### New Features
- **Elasticsearch queue limit** — Logs waiting to be sent to Elasticsearch can no longer fill up the memory when the cluster is unavailable. Beyond `MaxQueueSizeInMegabytes` (512 by default), the oldest ones are discarded and their count is reported on stderr.

#### Improvements
- **Elasticsearch documentation** — The README and the `storm-api` skills now describe the Elasticsearch settings, including `Hosts` for clusters with several nodes.
- Upgraded dependencies, including ServiceStack 10.6.0 and Serilog.Sinks.File 8.0.0.

#### Fixes
- Fixed `RegisterElasticSearchLogger`, which never stored any log because Elasticsearch refused every request.
- Fixed log entries rejected by Elasticsearch in a bulk request being lost silently. They are now reported on stderr.
- Fixed the memory used by failure reports growing exponentially while Elasticsearch is unavailable. They are now written to stderr instead of being sent to Elasticsearch.

#### Upgrade notes
- Set a lower `MaxQueueSizeInMegabytes` for applications with about 1 GB of memory or less.
- Applications using `RegisterElasticSearchLogger` will start storing logs, so expect their index to grow.
- Rejected and discarded logs are written to stderr with their content, except those discarded by the queue limit, which are only counted.
- Custom implementations of `IElasticSearchConfigurationBuilder` must add `WithMaxQueueSizeInMegabytes`.

### 10.1.1 (December 31st)

#### Fixes
- Fixed `[WithAction<T>]` methods failing to compile when their accessibility differs from their controller's, such as an `internal` method in a `public` controller.

### 10.1.0 (November 26th)

#### New Features
- **Cancellable queue workers** — Queue workers now pass a `CancellationToken` to the item action and to the retry strategy, so a stopping hosted worker no longer waits for its retry delay to end.
- **Nullable `DateTime` predicates** — `IsPast`, `IsFuture`, `IsToday`, `IsNotToday`, `IsThisWeek` and `IsNotThisWeek` now accept a `DateTime?`, and return `false` when it is null.

#### Improvements
- Upgraded dependencies, including ServiceStack 10.5.0, Sentry 7.1.0 and Resend 0.28.0.

#### Fixes
- Fixed queue workers retrying immediately instead of waiting for the delay of their retry strategy.
- Fixed queue workers retrying forever an item whose action keeps returning `false`. It is now discarded after its last attempt, as when the action throws.
- Fixed background queue workers sometimes processing items concurrently and out of order.

#### Breaking changes
- `IRetryStrategy.Wait`, and the `DoAction` and `OnItemsError` methods of the queue workers, now take a `CancellationToken`.

### 10.0.18 / 10.0.19 (August 29th)

#### New Features
- **Skip the OrmLite license check** — Set `DefaultLauncherOptions.SkipOrmLiteLicenseCheck` to `true` to start without an OrmLite license check (10.0.18).

#### Fixes
- Removed `SslMode=None` from the default MySQL connection string, so the connector's default SSL mode applies (10.0.19).

### 10.0.16 / 10.0.17 (August 10th)

#### Fixes
- Fixed disposal order of JsonLogWriter which could cause an unflushed stream to be disposed before flush.

### 10.0.15 (June 5th)

#### Improvements
- **Source generator overhaul** — Rewrote the `[WithAction<T>]` generator to use `ForAttributeWithMetadataName` with a fully cached pipeline (caching context, diagnostic caching) for significantly faster, more incremental builds. Refactored the `ActionMethod` generator for efficiency and added a test suite.
- **GUID logging** — `JsonLogWriter` now supports writing `Guid` values directly through `IArrayWriter`/`IObjectWriter`.

#### Fixes
- Fixed attribute generation code in the source generator.

### 10.0.13 (May 21st)

#### Fixes
- Fixed `DefaultValuesExtensions` concurrency issue.
- Fixed `IsSuccess` not being set to `true` for `PaginatedResponse`.

### 10.0.11 (May 13th)

#### New Features
- **Default value from `Type`** — Added a `DefaultValuesExtensions` overload to generate a default value from a `Type` instance.

### 10.0.10 (May 9th)

#### Improvements
- **OpenAPI documentation** — The source generator now supports specifying multiple attributes on actions for OpenAPI documentation.
- **Customizable log timestamp field** — The `TimestampLogAppender` field name is now configurable.

### 10.0.9 (April 13th)

- Fix function **WithDatabaseTransaction** to pass the correct connection in the callback

### 10.0.8 (April 12th)

- Fix **BaseRefreshAction** / **BaseLogoutAction** to have generic input parameters

### 10.0.7 (April 11th)

- **IRepository.ExistsById** - New function added to check for existence

### 10.0.6 (April 11th)

#### New Features
- **Refresh token authentication** — New `BaseLoginAction`, `BaseRefreshAction`, and `BaseLogoutAction` with pluggable storage (database or JWT-only) and transport (cookie or JSON body). Replaces the previous cookie-only `JwtRefreshCookieService`.
- **Sequential GUID generation** — `SequentialGuid.NewGuid()` produces database-friendly ordered GUIDs: Guid v7 for PostgreSQL/MySQL/SQLite, COMB GUIDs for SQL Server.

#### Improvements
- **TimeProvider adoption** — All date/time usage now goes through the `TimeProvider` abstraction instead of `DateTime.Now`/`DateTime.UtcNow`, enabling deterministic testing.
- **Code quality pass** — Enforced `.editorconfig` rules, resolved all warnings under `TreatWarningsAsErrors`, and cleaned up code style across the solution.