# Storm.Squall: design and migration plan

Storm.Squall is a small, source-generated SQL library that replaces ServiceStack.OrmLite in Storm.Api.

## Goals

- **Licensing.** No AGPL/commercial dependency (ServiceStack), and no GPL driver (`ServiceStack.OrmLite.MySql` brings Oracle's `MySql.Data`).
- **Control.** The public API, attributes and entity interfaces belong to Storm.
- **Four engines.** SQLite, MySQL, PostgreSQL and SQL Server.
- **Compile-time safety.** Wrong column types, missing projection columns, unchecked left joins and writes without a filter do not compile.
- **Existing databases keep working.** Names and stored values match what ServiceStack.OrmLite writes today.

Performance is a bonus, not a goal: generated readers avoid reflection, but the network round trip usually dominates.

## Not included

These stay in raw SQL or in application code. Holding this line is what keeps the library small.

- Grouping, subqueries, CTEs, window functions, `DISTINCT`: use interpolated raw SQL.
- Upserts (`SaveAsync`), change tracking, lazy loading, loading child collections.
- Properties holding lists or objects. ServiceStack.OrmLite stores them as JSV text; see [Open points](#open-points).

## Projects

| Project | Target | Content |
|---|---|---|
| `src/Storm.Squall` | net10.0 | Runtime. No package dependency: the application brings its ADO.NET driver |
| `src/Storm.Squall.SourceGenerators` | netstandard2.0 | Generates table metadata, column classes, row readers and projections |
| `tests/Storm.Api.ServiceStackOrmLite.Tests` | net10.0 | Records the SQL ServiceStack.OrmLite emits today. Does not depend on Storm.Squall |
| `tests/Storm.Squall.Compatibility.Tests` | net10.0 | Both libraries on the same tables: same names and types, each reads what the other wrote |
| `tests/Storm.Squall.Tests` | net10.0 | Emitted SQL for the four engines, and behavior on real databases |
| `tests/Storm.Squall.SourceGenerators.Tests` | net10.0 | Generated code, diagnostics, and code that must not compile |

Supported drivers: `Microsoft.Data.Sqlite`, `MySqlConnector`, `Npgsql`, `Microsoft.Data.SqlClient`.

## API

Every database call is asynchronous, so methods have no `Async` suffix.

### Entities

```csharp
[Table("users")]
public partial class User : BaseDeletableGuidEntity
{
    [Index]
    public required string Email { get; set; }
    public string? DisplayName { get; set; }
    public int LoginCount { get; set; }
}
```

The generator adds `User.Table`, `UserColumns` and `UserNullableColumns` (the version a left join exposes).

| Attribute | On | Purpose |
|---|---|---|
| `[Table("name", Schema = "...")]` | class | Marks an entity. Without a name, the class name is used |
| `[Column("name")]` | property | Explicit column name |
| `[PrimaryKey]`, `[AutoIncrement]` | property | Key |
| `[Index]`, `[Unique]` | property | Single-column index, unique constraint |
| `[StringLength(n)]`, `[StringLength(StringLengthAttribute.MAX)]` | property | Text length |
| `[DecimalPrecision(p, s)]` | property | Decimal precision |
| `[Default("sql")]` | property | Default, as a SQL expression |
| `[References<TEntity>]` | property | Foreign key to the primary key of `TEntity` |
| `[Ignore]` | property | Not a column |
| `[EnumAsInt]` | enum | Stored as a number instead of text |

### Sessions

```csharp
SqlDatabase database = new(SqlEngine.PostgreSql, () => new NpgsqlConnection(connectionString));

await using SqlSession db = await database.Open(hooks);
await db.InTransaction(async () => { ... });
```

A session holds the connection, engine, clock, hooks and current transaction. Hooks are given per session, so they can be scoped services that know the current user. A nested `InTransaction` joins the outer one.

Dates are stored in UTC and returned in UTC. To receive local dates instead:

```csharp
SqlDatabase database = new(engine, createConnection) { UseLocalDates = true };
```

- Local dates are converted to UTC when saved or compared, with either setting, so saving an entity again never shifts its dates.
- A date without a kind is taken as UTC, or as local when `UseLocalDates` is on.
- `DateOnly` and `TimeOnly` are never converted. `DateTimeOffset` carries its own offset, so the option does not apply to it.

Two cases throw instead of losing data silently:

- The transaction was ended elsewhere, or by the server after an error. Continuing would save the next statements one by one.
- A statement failed on PostgreSQL and the exception was caught inside `InTransaction`. PostgreSQL can then only roll back, and its driver does not say so.

### Queries

```csharp
List<OrderApproval> approvals = await Sql.From(Order.Table)
    .Join(User.Table.As("creator"), (order, creator) => creator.Id == order.CreatorId)
    .LeftJoin(User.Table.As("approver"),
        (order, creator, approver) => approver.Id == order.ApproverId && approver.NotDeleted)
    .Where((order, creator, approver) => order.NotDeleted)
    .OrderBy((order, creator, approver) => order.Id)
    .Limit(20)
    .Select((order, creator, approver) => OrderApproval.Project(
        OrderId: order.Id,
        CreatorEmail: creator.Email,
        ApproverEmail: approver.Email))
    .ToList(db);
```

- Lambda parameters are column objects, not entities: operators build SQL directly and there are no expression trees to translate.
- Without `Select`, rows are entities: `User`, `(Order, User)`, or `(Order, User?)` after a left join.
- Up to 8 tables. Queries are immutable, so a base query can be reused safely.
- Run with `ToList`, `FirstOrDefault`, `Count` or `Exists`. `ToSql(engine)` returns the SQL without running it.

### Projections

```csharp
[SqlProjection]
public partial record OrderApproval(Guid OrderId, string CreatorEmail, string? ApproverEmail);
```

The generator adds `Project(...)`, with one typed parameter per property. `Project` and, on entities, `Table` are therefore reserved names.

### Raw SQL

```csharp
List<OrderSummary> totals = await db.Query<OrderSummary>($"""
    SELECT {user.Email}, SUM({order.Total}) AS Total
    FROM {user} JOIN {order} ON {order.UserId} = {user.Id}
    GROUP BY {user.Email} HAVING SUM({order.Total}) > {minimum}
    """);
```

Tables and columns become quoted names; any other value becomes a parameter, and a collection becomes a parameter list for `IN`. Results map by column name. `Scalar<T>` and `Execute` work the same way.

### Writes

```csharp
await db.Insert(user);        // fills the GUID or auto-increment id, and EntityCreatedDate
await db.InsertAll(users);    // all or nothing: one multi-row statement, or a transaction when the engine's limits require several
await db.Update(user);        // every column
await db.Update(user, x => [x.Email, x.DisplayName]);    // only these, plus the updated date and hook values
await db.Delete(user);        // soft if the entity supports it, hard otherwise
await db.SoftDelete(user);    // soft-delete entities only
await db.HardDelete(user);    // soft-delete entities only

await Sql.Update(User.Table)
    .Set(user => user.LoginCount, user => user.LoginCount + 1)
    .Where(user => user.Id == id)
    .Execute(db);

await Sql.Delete(User.Table).Where(user => user.Email == email).Execute(db);
```

`Sql.SoftDelete` and `Sql.HardDelete` follow the same rule as the session methods. `Execute` exists only after `Where` or `AllRows`.

- Listing columns in `db.Update` saves their value in the entity. Other changes made to the entity are not saved, so keep the list complete.
- An entity can derive from another `[Table]` class. Each class has its own table, and the declared type of the variable chooses it: an `Employee` in a `Person` variable is saved in the table of `Person`.
- Setting `IsDeleted` to `true` in `Sql.Update`, or listing it in `db.Update`, is refused, in favor of `SoftDelete`. Setting it to `false`, there or on an entity, also clears the deletion date.
- Inside a transaction, a failed `InsertAll` only undoes its own rows, so the transaction can continue.

### Hooks

```csharp
public class AuditHook(ICurrentUser currentUser) : WriteHook<IAuditedEntity>
{
    protected override void BeforeUpdate(EntityChange<IAuditedEntity> change)
        => change.Set(entity => entity.UpdatedBy, currentUser.Name);
}
```

| Hook | Runs for |
|---|---|
| `BeforeInsert` | `Insert`, `InsertAll` |
| `BeforeUpdate` | `db.Update`, `Sql.Update` |
| `BeforeSoftDelete` | Soft deletes, and `db.Update` on an entity just marked `IsDeleted` |
| `BeforeHardDelete` | Physical deletes, including on entities without soft delete. Receives the entity, or `null` when rows are deleted without being loaded. It can observe, or throw to prevent the delete |

Exactly one hook method runs per operation. Values set explicitly in `Sql.Update` win over hooks, hooks win over built-in values, and the last hook wins. Raw SQL runs no hook.

Built in: GUID and `CollationId` generation, `EntityCreatedDate`, `EntityUpdatedDate`, `IsDeleted` and `EntityDeletedDate`.

### Schema changes

`db.Schema` offers `CreateTable`, `DropTable`, `AddColumn`, `DropColumn`, `CreateIndex`, `DropIndex`, `AddForeignKey`, `DropForeignKey`, `TableExists` and `ColumnExists`, with `IfExists`/`IfNotExists` variants where they help. This covers what `BaseMigration` classes use today.

`AddColumn` also creates the index, unique index or foreign key declared on the property, and requires a value for existing rows when the column is not nullable.

## Engine rules

Names and stored values come from ServiceStack.OrmLite 10.6.0 as Storm.Api configures it, recorded by `Storm.Api.ServiceStackOrmLite.Tests` and compared by `Storm.Squall.Compatibility.Tests`.

| | SQLite | MySQL | PostgreSQL | SQL Server |
|---|---|---|---|---|
| Generated names | as written | as written | `snake_case` | as written |
| Explicit names | as written | as written | as written | as written |
| Schema | prefix: `crm_contacts` | prefix: `crm_contacts` | `crm.contacts` | `crm.contacts` |
| `Guid` | 16-byte blob | `CHAR(36)` | `UUID` | `UNIQUEIDENTIFIER` |
| `DateTime`, in UTC | text, no `Z` | `DATETIME` | `TIMESTAMP` | `DATETIME` |
| `DateTimeOffset` | ISO text, in UTC | ISO text, in UTC | `TIMESTAMP WITH TIME ZONE` | `DATETIMEOFFSET` |
| `DateOnly` | text, midnight | `DATETIME` | `TIMESTAMP` | `DATE` |
| `TimeOnly` | ticks | ticks | ticks | `TIME(3)` |
| `TimeSpan` | ticks | ticks | ticks | ticks |
| `decimal` | number, sent as `double` | `DECIMAL(38,6)` | `DECIMAL(38,6)` | `DECIMAL(38,6)` |
| `bool` | 0/1 | `TINYINT(1)` | `BOOLEAN` | `BIT` |
| enum | name, or a number with `[Flags]` / `[EnumAsInt]` | same | same | same |
| Generated key | `RETURNING` | `LAST_INSERT_ID()` | `RETURNING` | `SCOPE_IDENTITY()` |
| Parameters per statement | 999 | 65,535 | 65,535 | 2,090, and 1,000 rows |

Less obvious points:

- **PostgreSQL snake_case** copies ServiceStack.OrmLite's rule, oddities included: `HTMLUrl` is `html_url`, but `UserID` is `user_i_d`.
- **Index names** are `idx_{table}_{column}` in lowercase, from the names in code, on every engine. `AddForeignKey` uses the same names as today's `CreateForeignKey` helper.
- **SQLite** accepts 32,766 parameters, but its driver looks them up one by one: 3,000 rows took 2.3 s in one statement and 26 ms in statements of 20 rows.
- **SQLite drivers** send `decimal` as text, which never matches a computed value such as `SUM`, and may add `Z` to UTC dates, which shifts them on read. Storm.Squall converts both.
- **MySQL** assigns columns from left to right, so `Sql.Update` writes a column after the assignments that read it. Swapping two columns is refused there.
- **SQL Server** refuses `OUTPUT INSERTED` on tables with triggers, hence `SCOPE_IDENTITY()`.

## Intended differences from ServiceStack.OrmLite

| Case | ServiceStack.OrmLite today | Storm.Squall |
|---|---|---|
| Partial update | `EntityUpdatedDate` not saved, hooks cannot change the SQL | Both work |
| Delete on a soft-delete entity | Physical | Soft |
| Soft-deleting twice | Overwrites the deletion date | Second call returns `false` / 0 |
| Soft delete of a loaded entity | Saves every column | Saves only the deletion columns and hook values |
| `Delete(entity)` without soft delete | Filters on every column, so it silently deletes nothing if one changed | Filters on the key |
| `[Default]` column holding `0` or `null` | Left out of the insert, so the database default is stored | The value of the property is stored |
| Left join without a match | An empty entity | `null` |
| `InsertAll` | One statement per row, in a transaction | Multi-row statements |
| `DateTime` read from the database | No time zone, so Storm.Api's JSON converter takes it for a local date | UTC, or local when enabled |
| `DateTime` in local time when saved | Stored as is | Converted to UTC |
| `DateTimeOffset` on SQLite and MySQL | Keeps its offset, so comparisons, made on text, are wrong between offsets | Stored in UTC |
| `<`, `>` on an enum stored by name | Compares alphabetically | Throws |
| `[` in `StartsWith`, `Contains`, `EndsWith` on SQL Server | Read as a wildcard | Literal |
| Non-nullable `string` in a new table | `NULL` unless `[Required]` | `NOT NULL` |
| `NULL` read into a non-nullable property | Silently `null` or the default value | Throws, naming the column |

Some need attention when migrating an application:

- **`NULL` in a non-nullable property.** A text column created by ServiceStack.OrmLite accepts `NULL` even when the property is a non-nullable `string`. Make the property nullable, or fill the column.
- **Columns holding local dates.** Code that saved `DateTime.Now` stored local time. Storm.Squall reads it as UTC, so convert such columns once.
- **`DateTimeOffset` on SQLite and MySQL.** Rows written by ServiceStack.OrmLite with an offset other than UTC still compare wrongly until they are saved again. On MySQL, those rows are also in the format of the culture that wrote them, such as `03/02/2026 04:05:06 +02:00` in French. Storm.Squall reads them in the current culture, as ServiceStack.OrmLite does, and writes ISO dates. Convert the column once to remove the ambiguity.
- **`[Default]`.** Code that relied on the database default must set the value in C#, for example with a property initializer.

## Steps

1. **Record ServiceStack.OrmLite's behavior.** Snapshot tests of the SQL it emits for the four engines.
2. **Build Storm.Squall**, its generator and its tests. Nothing in Storm.Api changes.
3. **Check compatibility.** Each library reads what the other wrote; names and column types are compared.
4. **Port Storm.Api.** Repositories, refresh tokens, migration engine, connection handling and logging. `UseReadConnection(db => ...)` and similar then receive a `SqlSession`.
   Both libraries have a `Sql` class, so a file that imports both namespaces must qualify it, for example `ServiceStack.OrmLite.Sql.In(...)`.
5. **Ship a major version.** ServiceStack.OrmLite moves to an optional `Storm.Api.ServiceStack` package for one major version, so applications can migrate gradually. Both can share a connection and a transaction.
6. **Drop the ServiceStack.OrmLite package.** The licensing benefit is complete for an application once it no longer references it.

Steps 1 to 3 are the current work. Steps 4 to 6 need their own changes, including the release script, the README and the `storm-api-database` skills.

## Testing

- **Emitted SQL:** every feature has a snapshot with the SQL for the four engines. Set `UPDATE_SNAPSHOTS=1` to rewrite them, then review the diff.
- **Real databases:** SQLite always runs in memory. The other engines run when a connection string is set in `STORM_SQUALL_TEST_MYSQL`, `STORM_SQUALL_TEST_POSTGRESQL` or `STORM_SQUALL_TEST_SQLSERVER`, and are reported as skipped otherwise. The tests create a temporary database and drop it.
- **Status:** all tests pass on SQLite, MySQL 8.4, PostgreSQL 17 and SQL Server (LocalDB 2025), including the tests where ServiceStack.OrmLite and Storm.Squall share a database.
- **Must not compile:** the safety rules above are tested by compiling wrong code and checking the error.

## Problems found in the current code

Recording ServiceStack.OrmLite's behavior showed these, which exist today and are independent of Storm.Squall:

- **PostgreSQL migrations:** `AddColumnIfNotExists<T>(string)` and `DropColumnIfExists<T>(string)` look for the property name (`DisplayName`) while the column is `display_name`. Adding always runs, and dropping never does. The overload taking a lambda is correct.
- **`DeleteAsync(entity)`** in the repositories without soft delete filters on every column (see above).
- **MySQL:** `DateTimeOffset` is stored in the format of the server's culture, without milliseconds. If the culture changes, for example from French to invariant, existing dates are read with day and month swapped.
- **SQLite:** `RemoveForeignKey` throws, while `CreateForeignKey` does nothing. GUID keys do not sort by creation time, contrary to the comment in `SequentialGuid`.

## Open points

- **Lists and objects stored as JSV text.** The generator rejects them with a clear error. If applications use them, decide between a JSON column type and a converter that still reads JSV.
- **Foreign keys on SQLite** can only be declared when creating the table. `AddForeignKey` does nothing there, as today.
- **MySQL commits schema changes immediately**, so a failed migration cannot be rolled back. This is unchanged.
