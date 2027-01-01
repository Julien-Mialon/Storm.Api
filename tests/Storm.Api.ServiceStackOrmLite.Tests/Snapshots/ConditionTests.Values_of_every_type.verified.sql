-- Sqlite
-- x => x.DateTime > date
SELECT "Id" 
FROM "EveryType"
WHERE ("DateTime" > @0)
--   @0 = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- x => x.DateTime > dateWithoutKind
SELECT "Id" 
FROM "EveryType"
WHERE ("DateTime" > @0)
--   @0 = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- x => x.NullableDateTime < date
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableDateTime" < @0)
--   @0 = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- x => x.DateTimeOffset > dateWithOffset
SELECT "Id" 
FROM "EveryType"
WHERE ("DateTimeOffset" > @0)
--   @0 = '2026-02-03T04:05:06.7890000+02:00' (String, DbType.String, size 4000)
-- x => x.DateOnly == day
SELECT "Id" 
FROM "EveryType"
WHERE ("DateOnly" = @0)
--   @0 = 2026-02-03T00:00:00.0000000 Local (DateTime, DbType.DateTime)
-- x => x.TimeOnly == time
SELECT "Id" 
FROM "EveryType"
WHERE ("TimeOnly" = @0)
--   @0 = 147067890000 (Int64, DbType.Int64)
-- x => x.TimeSpan > duration
SELECT "Id" 
FROM "EveryType"
WHERE ("TimeSpan" > @0)
--   @0 = 937845670000 (Int64, DbType.Int64)
-- x => x.Guid == guid
SELECT "Id" 
FROM "EveryType"
WHERE ("Guid" = @0)
--   @0 = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
-- x => x.NullableGuid == guid
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableGuid" = @0)
--   @0 = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
-- x => x.Decimal > 12.5m
SELECT "Id" 
FROM "EveryType"
WHERE ("Decimal" > @0)
--   @0 = 12.5 (Decimal, DbType.Decimal)
-- x => x.ShortDecimal == 12.345m
SELECT "Id" 
FROM "EveryType"
WHERE ("ShortDecimal" = @0)
--   @0 = 12.345 (Decimal, DbType.Decimal)
-- x => x.Double > 1.5
SELECT "Id" 
FROM "EveryType"
WHERE ("Double" > @0)
--   @0 = 1.5 (Double, DbType.Double)
-- x => x.Float > 1.5f
SELECT "Id" 
FROM "EveryType"
WHERE ("Float" > @0)
--   @0 = 1.5 (Single, DbType.Single)
-- x => x.Long > 5_000_000_000
SELECT "Id" 
FROM "EveryType"
WHERE ("Long" > @0)
--   @0 = 5000000000 (Int64, DbType.Int64)
-- x => x.Short == 5
SELECT "Id" 
FROM "EveryType"
WHERE ("Short" = @0)
--   @0 = 5 (Int32, DbType.Int32)
-- x => x.Byte == 5
SELECT "Id" 
FROM "EveryType"
WHERE ("Byte" = @0)
--   @0 = 5 (Int32, DbType.Int32)
-- x => x.Bytes == bytes
SELECT "Id" 
FROM "EveryType"
WHERE ("Bytes" = @0)
--   @0 = 0x0102 (Byte[], DbType.Binary)

-- MySql
-- x => x.DateTime > date
SELECT `Id` 
FROM `EveryType`
WHERE (`DateTime` > @0)
--   @0 = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- x => x.DateTime > dateWithoutKind
SELECT `Id` 
FROM `EveryType`
WHERE (`DateTime` > @0)
--   @0 = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, MySqlDbType.DateTime)
-- x => x.NullableDateTime < date
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableDateTime` < @0)
--   @0 = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- x => x.DateTimeOffset > dateWithOffset
SELECT `Id` 
FROM `EveryType`
WHERE (`DateTimeOffset` > @0)
--   @0 = 2026-02-03T04:05:06.7890000+02:00 (DateTimeOffset, MySqlDbType.VarChar)
-- x => x.DateOnly == day
SELECT `Id` 
FROM `EveryType`
WHERE (`DateOnly` = @0)
--   @0 = 2026-02-03T00:00:00.0000000 Local (DateTime, MySqlDbType.DateTime)
-- x => x.TimeOnly == time
SELECT `Id` 
FROM `EveryType`
WHERE (`TimeOnly` = @0)
--   @0 = 147067890000 (Int64, MySqlDbType.Int64)
-- x => x.TimeSpan > duration
SELECT `Id` 
FROM `EveryType`
WHERE (`TimeSpan` > @0)
--   @0 = 937845670000 (Int64, MySqlDbType.Int64)
-- x => x.Guid == guid
SELECT `Id` 
FROM `EveryType`
WHERE (`Guid` = @0)
--   @0 = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
-- x => x.NullableGuid == guid
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableGuid` = @0)
--   @0 = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
-- x => x.Decimal > 12.5m
SELECT `Id` 
FROM `EveryType`
WHERE (`Decimal` > @0)
--   @0 = 12.5 (Decimal, MySqlDbType.Decimal)
-- x => x.ShortDecimal == 12.345m
SELECT `Id` 
FROM `EveryType`
WHERE (`ShortDecimal` = @0)
--   @0 = 12.345 (Decimal, MySqlDbType.Decimal)
-- x => x.Double > 1.5
SELECT `Id` 
FROM `EveryType`
WHERE (`Double` > @0)
--   @0 = 1.5 (Double, MySqlDbType.Double)
-- x => x.Float > 1.5f
SELECT `Id` 
FROM `EveryType`
WHERE (`Float` > @0)
--   @0 = 1.5 (Single, MySqlDbType.Float)
-- x => x.Long > 5_000_000_000
SELECT `Id` 
FROM `EveryType`
WHERE (`Long` > @0)
--   @0 = 5000000000 (Int64, MySqlDbType.Int64)
-- x => x.Short == 5
SELECT `Id` 
FROM `EveryType`
WHERE (`Short` = @0)
--   @0 = 5 (Int32, MySqlDbType.Int32)
-- x => x.Byte == 5
SELECT `Id` 
FROM `EveryType`
WHERE (`Byte` = @0)
--   @0 = 5 (Int32, MySqlDbType.Int32)
-- x => x.Bytes == bytes
SELECT `Id` 
FROM `EveryType`
WHERE (`Bytes` = @0)
--   @0 = 0x0102 (Byte[], MySqlDbType.Blob, size 2)

-- PostgreSql
-- x => x.DateTime > date
SELECT "id" 
FROM "every_type"
WHERE ("date_time" > :0)
--   :0 = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- x => x.DateTime > dateWithoutKind
SELECT "id" 
FROM "every_type"
WHERE ("date_time" > :0)
--   :0 = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, NpgsqlDbType.Timestamp)
-- x => x.NullableDateTime < date
SELECT "id" 
FROM "every_type"
WHERE ("nullable_date_time" < :0)
--   :0 = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- x => x.DateTimeOffset > dateWithOffset
SELECT "id" 
FROM "every_type"
WHERE ("date_time_offset" > :0)
--   :0 = 2026-02-03T04:05:06.7890000+02:00 (DateTimeOffset, NpgsqlDbType.TimestampTz)
-- x => x.DateOnly == day
SELECT "id" 
FROM "every_type"
WHERE ("date_only" = :0)
--   :0 = 2026-02-03T00:00:00.0000000 Utc (DateTime, NpgsqlDbType.Timestamp)
-- x => x.TimeOnly == time
SELECT "id" 
FROM "every_type"
WHERE ("time_only" = :0)
--   :0 = 147067890000 (Int64, NpgsqlDbType.Bigint)
-- x => x.TimeSpan > duration
SELECT "id" 
FROM "every_type"
WHERE ("time_span" > :0)
--   :0 = 937845670000 (Int64, NpgsqlDbType.Bigint)
-- x => x.Guid == guid
SELECT "id" 
FROM "every_type"
WHERE ("guid" = :0)
--   :0 = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
-- x => x.NullableGuid == guid
SELECT "id" 
FROM "every_type"
WHERE ("nullable_guid" = :0)
--   :0 = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
-- x => x.Decimal > 12.5m
SELECT "id" 
FROM "every_type"
WHERE ("decimal" > :0)
--   :0 = 12.5 (Decimal, NpgsqlDbType.Numeric)
-- x => x.ShortDecimal == 12.345m
SELECT "id" 
FROM "every_type"
WHERE ("short_decimal" = :0)
--   :0 = 12.345 (Decimal, NpgsqlDbType.Numeric)
-- x => x.Double > 1.5
SELECT "id" 
FROM "every_type"
WHERE ("double" > :0)
--   :0 = 1.5 (Double, NpgsqlDbType.Double)
-- x => x.Float > 1.5f
SELECT "id" 
FROM "every_type"
WHERE ("float" > :0)
--   :0 = 1.5 (Single, NpgsqlDbType.Real)
-- x => x.Long > 5_000_000_000
SELECT "id" 
FROM "every_type"
WHERE ("long" > :0)
--   :0 = 5000000000 (Int64, NpgsqlDbType.Bigint)
-- x => x.Short == 5
SELECT "id" 
FROM "every_type"
WHERE ("short" = :0)
--   :0 = 5 (Int32, NpgsqlDbType.Integer)
-- x => x.Byte == 5
SELECT "id" 
FROM "every_type"
WHERE ("byte" = :0)
--   :0 = 5 (Int32, NpgsqlDbType.Integer)
-- x => x.Bytes == bytes
SELECT "id" 
FROM "every_type"
WHERE ("bytes" = :0)
--   :0 = 0x0102 (Byte[], NpgsqlDbType.Bytea)

-- SqlServer
-- x => x.DateTime > date
SELECT "Id" 
FROM "EveryType"
WHERE ("DateTime" > @0)
--   @0 = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- x => x.DateTime > dateWithoutKind
SELECT "Id" 
FROM "EveryType"
WHERE ("DateTime" > @0)
--   @0 = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, SqlDbType.DateTime)
-- x => x.NullableDateTime < date
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableDateTime" < @0)
--   @0 = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- x => x.DateTimeOffset > dateWithOffset
SELECT "Id" 
FROM "EveryType"
WHERE ("DateTimeOffset" > @0)
--   @0 = 2026-02-03T04:05:06.7890000+02:00 (DateTimeOffset, SqlDbType.DateTimeOffset)
-- x => x.DateOnly == day
SELECT "Id" 
FROM "EveryType"
WHERE ("DateOnly" = @0)
--   @0 = '2026-02-03' (String, SqlDbType.NVarChar)
-- x => x.TimeOnly == time
SELECT "Id" 
FROM "EveryType"
WHERE ("TimeOnly" = @0)
--   @0 = '04:05:06.789' (String, SqlDbType.NVarChar)
-- x => x.TimeSpan > duration
SELECT "Id" 
FROM "EveryType"
WHERE ("TimeSpan" > @0)
--   @0 = 937845670000 (Int64, SqlDbType.BigInt)
-- x => x.Guid == guid
SELECT "Id" 
FROM "EveryType"
WHERE ("Guid" = @0)
--   @0 = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
-- x => x.NullableGuid == guid
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableGuid" = @0)
--   @0 = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
-- x => x.Decimal > 12.5m
SELECT "Id" 
FROM "EveryType"
WHERE ("Decimal" > @0)
--   @0 = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
-- x => x.ShortDecimal == 12.345m
SELECT "Id" 
FROM "EveryType"
WHERE ("ShortDecimal" = @0)
--   @0 = 12.345 (Decimal, SqlDbType.Decimal, precision 5.3)
-- x => x.Double > 1.5
SELECT "Id" 
FROM "EveryType"
WHERE ("Double" > @0)
--   @0 = 1.5 (Double, SqlDbType.Float)
-- x => x.Float > 1.5f
SELECT "Id" 
FROM "EveryType"
WHERE ("Float" > @0)
--   @0 = 1.5 (Single, SqlDbType.Real)
-- x => x.Long > 5_000_000_000
SELECT "Id" 
FROM "EveryType"
WHERE ("Long" > @0)
--   @0 = 5000000000 (Int64, SqlDbType.BigInt)
-- x => x.Short == 5
SELECT "Id" 
FROM "EveryType"
WHERE ("Short" = @0)
--   @0 = 5 (Int32, SqlDbType.Int)
-- x => x.Byte == 5
SELECT "Id" 
FROM "EveryType"
WHERE ("Byte" = @0)
--   @0 = 5 (Int32, SqlDbType.Int)
-- x => x.Bytes == bytes
SELECT "Id" 
FROM "EveryType"
WHERE ("Bytes" = @0)
--   @0 = 0x0102 (Byte[], SqlDbType.VarBinary, size 2)
