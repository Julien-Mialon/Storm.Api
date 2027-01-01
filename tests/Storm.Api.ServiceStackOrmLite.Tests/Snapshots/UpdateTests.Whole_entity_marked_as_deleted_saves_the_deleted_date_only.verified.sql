-- Sqlite
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName, "LoginCount"=@LoginCount, "IsAdmin"=@IsAdmin, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Email = 'user@example.com' (String, DbType.String, size 4000)
--   @DisplayName = 'User' (String, DbType.String, size 4000)
--   @LoginCount = 3 (Int32, DbType.Int32)
--   @IsAdmin = 1 (Int32, DbType.Int32)
--   @IsDeleted = 1 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)

-- MySql
UPDATE `Users` SET `Email`=@Email, `DisplayName`=@DisplayName, `LoginCount`=@LoginCount, `IsAdmin`=@IsAdmin, `IsDeleted`=@IsDeleted, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate, `EntityDeletedDate`=@EntityDeletedDate WHERE `Id`=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Email = 'user@example.com' (String, MySqlDbType.VarChar, size 16)
--   @DisplayName = 'User' (String, MySqlDbType.VarChar, size 4)
--   @LoginCount = 3 (Int32, MySqlDbType.Int32)
--   @IsAdmin = True (Boolean, MySqlDbType.UByte)
--   @IsDeleted = True (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)

-- PostgreSql
UPDATE "Users" SET "email"=:Email, "display_name"=:DisplayName, "login_count"=:LoginCount, "is_admin"=:IsAdmin, "is_deleted"=:IsDeleted, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate, "entity_deleted_date"=:EntityDeletedDate WHERE "id"=:Id
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Email = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)
--   :DisplayName = 'User' (String, NpgsqlDbType.Text, size 4000)
--   :LoginCount = 3 (Int32, NpgsqlDbType.Integer)
--   :IsAdmin = True (Boolean, NpgsqlDbType.Boolean)
--   :IsDeleted = True (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)

-- SqlServer
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName, "LoginCount"=@LoginCount, "IsAdmin"=@IsAdmin, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Email = 'user@example.com' (String, SqlDbType.NVarChar, size 4000)
--   @DisplayName = 'User' (String, SqlDbType.NVarChar, size 4000)
--   @LoginCount = 3 (Int32, SqlDbType.Int)
--   @IsAdmin = True (Boolean, SqlDbType.Bit)
--   @IsDeleted = True (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
