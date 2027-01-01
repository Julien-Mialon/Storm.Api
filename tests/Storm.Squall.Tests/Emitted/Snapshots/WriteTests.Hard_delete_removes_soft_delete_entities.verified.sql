-- Sqlite
DELETE FROM "users" WHERE "Id" = @p0
--   @p0 = Byte[] 0x11111111222233334444555555555555
DELETE FROM "users" WHERE "IsDeleted" = @p0
--   @p0 = Int32 1

-- MySql
DELETE FROM `users` WHERE `Id` = @p0
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
DELETE FROM `users` WHERE `IsDeleted` = @p0
--   @p0 = Boolean True

-- PostgreSql
DELETE FROM "users" WHERE "id" = @p0
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
DELETE FROM "users" WHERE "is_deleted" = @p0
--   @p0 = Boolean True

-- SqlServer
DELETE FROM [users] WHERE [Id] = @p0
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
DELETE FROM [users] WHERE [IsDeleted] = @p0
--   @p0 = Boolean True

