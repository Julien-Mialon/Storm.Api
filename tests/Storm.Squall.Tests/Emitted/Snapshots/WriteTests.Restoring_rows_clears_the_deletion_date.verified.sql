-- Sqlite
UPDATE "users" SET "IsDeleted" = @p0, "EntityDeletedDate" = @p1, "EntityUpdatedDate" = @p2 WHERE "Id" = @p3
--   @p0 = Int32 0
--   @p1 = NULL
--   @p2 = String 2027-01-01 09:00:00
--   @p3 = Byte[] 0x11111111222233334444555555555555

-- MySql
UPDATE `users` SET `IsDeleted` = @p0, `EntityDeletedDate` = @p1, `EntityUpdatedDate` = @p2 WHERE `Id` = @p3
--   @p0 = Boolean False
--   @p1 = NULL
--   @p2 = DateTime 2027-01-01T09:00:00.0000000
--   @p3 = Guid 11111111-2222-3333-4444-555555555555

-- PostgreSql
UPDATE "users" SET "is_deleted" = @p0, "entity_deleted_date" = @p1, "entity_updated_date" = @p2 WHERE "id" = @p3
--   @p0 = Boolean False
--   @p1 = NULL
--   @p2 = DateTime 2027-01-01T09:00:00.0000000
--   @p3 = Guid 11111111-2222-3333-4444-555555555555

-- SqlServer
UPDATE [users] SET [IsDeleted] = @p0, [EntityDeletedDate] = @p1, [EntityUpdatedDate] = @p2 WHERE [Id] = @p3
--   @p0 = Boolean False
--   @p1 = NULL
--   @p2 = DateTime 2027-01-01T09:00:00.0000000
--   @p3 = Guid 11111111-2222-3333-4444-555555555555

