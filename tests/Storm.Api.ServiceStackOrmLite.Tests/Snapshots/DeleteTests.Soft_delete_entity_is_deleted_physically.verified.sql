-- Sqlite
-- entity
DELETE FROM "Users" WHERE "Id"=@Id AND "Email"=@Email AND "DisplayName"=@DisplayName AND "LoginCount"=@LoginCount AND "IsAdmin"=@IsAdmin AND "IsDeleted"=@IsDeleted AND "EntityCreatedDate"=@EntityCreatedDate AND "EntityUpdatedDate" IS NULL AND "EntityDeletedDate" IS NULL
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Email = 'user@example.com' (String, DbType.String, size 4000)
--   @DisplayName = 'User' (String, DbType.String, size 4000)
--   @LoginCount = 3 (Int32, DbType.Int32)
--   @IsAdmin = 1 (Int32, DbType.Int32)
--   @IsDeleted = 0 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- by condition
DELETE FROM "Users" WHERE ("Email" = @0)
--   @0 = 'user@example.com' (String, DbType.String, size 4000)
-- by id
DELETE FROM "Users" WHERE "Id" = @0
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)

-- MySql
-- entity
DELETE FROM `Users` WHERE `Id`=@Id AND `Email`=@Email AND `DisplayName`=@DisplayName AND `LoginCount`=@LoginCount AND `IsAdmin`=@IsAdmin AND `IsDeleted`=@IsDeleted AND `EntityCreatedDate`=@EntityCreatedDate AND `EntityUpdatedDate` IS NULL AND `EntityDeletedDate` IS NULL
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Email = 'user@example.com' (String, MySqlDbType.VarChar, size 16)
--   @DisplayName = 'User' (String, MySqlDbType.VarChar, size 4)
--   @LoginCount = 3 (Int32, MySqlDbType.Int32)
--   @IsAdmin = True (Boolean, MySqlDbType.UByte)
--   @IsDeleted = False (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- by condition
DELETE FROM `Users` WHERE (`Email` = @0)
--   @0 = 'user@example.com' (String, MySqlDbType.VarChar, size 16)
-- by id
DELETE FROM `Users` WHERE `Id` = @0
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)

-- PostgreSql
-- entity
DELETE FROM "Users" WHERE "id"=:Id AND "email"=:Email AND "display_name"=:DisplayName AND "login_count"=:LoginCount AND "is_admin"=:IsAdmin AND "is_deleted"=:IsDeleted AND "entity_created_date"=:EntityCreatedDate AND "entity_updated_date" IS NULL AND "entity_deleted_date" IS NULL
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Email = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)
--   :DisplayName = 'User' (String, NpgsqlDbType.Text, size 4000)
--   :LoginCount = 3 (Int32, NpgsqlDbType.Integer)
--   :IsAdmin = True (Boolean, NpgsqlDbType.Boolean)
--   :IsDeleted = False (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- by condition
DELETE FROM "Users" WHERE ("email" = :0)
--   :0 = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)
-- by id
DELETE FROM "Users" WHERE "id" = :0
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)

-- SqlServer
-- entity
DELETE FROM "Users" WHERE "Id"=@Id AND "Email"=@Email AND "DisplayName"=@DisplayName AND "LoginCount"=@LoginCount AND "IsAdmin"=@IsAdmin AND "IsDeleted"=@IsDeleted AND "EntityCreatedDate"=@EntityCreatedDate AND "EntityUpdatedDate" IS NULL AND "EntityDeletedDate" IS NULL
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Email = 'user@example.com' (String, SqlDbType.NVarChar, size 4000)
--   @DisplayName = 'User' (String, SqlDbType.NVarChar, size 4000)
--   @LoginCount = 3 (Int32, SqlDbType.Int)
--   @IsAdmin = True (Boolean, SqlDbType.Bit)
--   @IsDeleted = False (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- by condition
DELETE FROM "Users" WHERE ("Email" = @0)
--   @0 = 'user@example.com' (String, SqlDbType.NVarChar)
-- by id
DELETE FROM "Users" WHERE "Id" = @0
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
