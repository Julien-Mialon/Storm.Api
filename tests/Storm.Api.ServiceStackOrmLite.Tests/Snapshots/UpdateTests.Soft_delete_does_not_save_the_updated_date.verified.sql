-- Sqlite
UPDATE "Users" SET "IsDeleted"=@IsDeleted, "EntityDeletedDate"=@EntityDeletedDate WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @IsDeleted = 1 (Int32, DbType.Int32)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)

-- MySql
UPDATE `Users` SET `IsDeleted`=@IsDeleted, `EntityDeletedDate`=@EntityDeletedDate WHERE (`Id` = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @IsDeleted = True (Boolean, MySqlDbType.UByte)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)

-- PostgreSql
UPDATE "Users" SET "is_deleted"=:IsDeleted, "entity_deleted_date"=:EntityDeletedDate WHERE ("id" = :0)
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :IsDeleted = True (Boolean, NpgsqlDbType.Boolean)
--   :EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)

-- SqlServer
UPDATE "Users" SET "IsDeleted"=@IsDeleted, "EntityDeletedDate"=@EntityDeletedDate WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @IsDeleted = True (Boolean, SqlDbType.Bit)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
