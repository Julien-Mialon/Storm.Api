-- Sqlite
-- UpdateAsync with an anonymous type
UPDATE "Users" SET "DisplayName"=@DisplayName, "LoginCount"=@LoginCount WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @DisplayName = 'New' (String, DbType.String, size 4000)
--   @LoginCount = 4 (Int32, DbType.Int32)
-- UpdateOnlyAsync with an initializer
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Email = 'new@example.com' (String, DbType.String, size 4000)
--   @DisplayName = NULL (DBNull, DbType.String, size 4000)
-- UpdateOnlyFieldsAsync with an entity
UPDATE "Users" SET "DisplayName"=@DisplayName, "LoginCount"=@LoginCount WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @DisplayName = 'User' (String, DbType.String, size 4000)
--   @LoginCount = 3 (Int32, DbType.Int32)
-- UpdateAddAsync
UPDATE "Users" SET "LoginCount"="LoginCount"+@LoginCount WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @LoginCount = 1 (Int32, DbType.Int32)

-- MySql
-- UpdateAsync with an anonymous type
UPDATE `Users` SET `DisplayName`=@DisplayName, `LoginCount`=@LoginCount WHERE (`Id` = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @DisplayName = 'New' (String, MySqlDbType.VarChar, size 3)
--   @LoginCount = 4 (Int32, MySqlDbType.Int32)
-- UpdateOnlyAsync with an initializer
UPDATE `Users` SET `Email`=@Email, `DisplayName`=@DisplayName WHERE (`Id` = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Email = 'new@example.com' (String, MySqlDbType.VarChar, size 15)
--   @DisplayName = NULL (DBNull, MySqlDbType.VarChar, size 255)
-- UpdateOnlyFieldsAsync with an entity
UPDATE `Users` SET `DisplayName`=@DisplayName, `LoginCount`=@LoginCount WHERE (`Id` = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @DisplayName = 'User' (String, MySqlDbType.VarChar, size 4)
--   @LoginCount = 3 (Int32, MySqlDbType.Int32)
-- UpdateAddAsync
UPDATE `Users` SET `LoginCount`=`LoginCount`+@LoginCount WHERE (`Id` = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @LoginCount = 1 (Int32, MySqlDbType.Int32)

-- PostgreSql
-- UpdateAsync with an anonymous type
UPDATE "Users" SET "display_name"=:DisplayName, "login_count"=:LoginCount WHERE ("id" = :0)
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :DisplayName = 'New' (String, NpgsqlDbType.Text, size 4000)
--   :LoginCount = 4 (Int32, NpgsqlDbType.Integer)
-- UpdateOnlyAsync with an initializer
UPDATE "Users" SET "email"=:Email, "display_name"=:DisplayName WHERE ("id" = :0)
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Email = 'new@example.com' (String, NpgsqlDbType.Text, size 4000)
--   :DisplayName = NULL (DBNull, NpgsqlDbType.Text, size 4000)
-- UpdateOnlyFieldsAsync with an entity
UPDATE "Users" SET "display_name"=:DisplayName, "login_count"=:LoginCount WHERE ("id" = :0)
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :DisplayName = 'User' (String, NpgsqlDbType.Text, size 4000)
--   :LoginCount = 3 (Int32, NpgsqlDbType.Integer)
-- UpdateAddAsync
UPDATE "Users" SET "login_count"="login_count"+:LoginCount WHERE ("id" = :0)
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :LoginCount = 1 (Int32, NpgsqlDbType.Integer)

-- SqlServer
-- UpdateAsync with an anonymous type
UPDATE "Users" SET "DisplayName"=@DisplayName, "LoginCount"=@LoginCount WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @DisplayName = 'New' (String, SqlDbType.NVarChar, size 4000)
--   @LoginCount = 4 (Int32, SqlDbType.Int)
-- UpdateOnlyAsync with an initializer
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Email = 'new@example.com' (String, SqlDbType.NVarChar, size 4000)
--   @DisplayName = NULL (DBNull, SqlDbType.NVarChar, size 4000)
-- UpdateOnlyFieldsAsync with an entity
UPDATE "Users" SET "DisplayName"=@DisplayName, "LoginCount"=@LoginCount WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @DisplayName = 'User' (String, SqlDbType.NVarChar, size 4000)
--   @LoginCount = 3 (Int32, SqlDbType.Int)
-- UpdateAddAsync
UPDATE "Users" SET "LoginCount"="LoginCount"+@LoginCount WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @LoginCount = 1 (Int32, SqlDbType.Int)
