-- Sqlite
UPDATE "users" SET "Email" = @p0, "DisplayName" = @p1, "LoginCount" = @p2, "LastLoginDate" = @p3, "UpdatedBy" = @p4, "DeletedBy" = @p5, "IsDeleted" = @p6, "EntityCreatedDate" = @p7, "EntityUpdatedDate" = @p8, "EntityDeletedDate" = @p9 WHERE "Id" = @p10
--   @p0 = String ann@x
--   @p1 = NULL
--   @p2 = Int32 0
--   @p3 = NULL
--   @p4 = String julie
--   @p5 = NULL
--   @p6 = Int32 0
--   @p7 = String 2026-12-31 00:00:00
--   @p8 = String 2027-01-01 09:00:00
--   @p9 = NULL
--   @p10 = Byte[] 0x11111111222233334444555555555555

-- MySql
UPDATE `users` SET `Email` = @p0, `DisplayName` = @p1, `LoginCount` = @p2, `LastLoginDate` = @p3, `UpdatedBy` = @p4, `DeletedBy` = @p5, `IsDeleted` = @p6, `EntityCreatedDate` = @p7, `EntityUpdatedDate` = @p8, `EntityDeletedDate` = @p9 WHERE `Id` = @p10
--   @p0 = String ann@x
--   @p1 = NULL
--   @p2 = Int32 0
--   @p3 = NULL
--   @p4 = String julie
--   @p5 = NULL
--   @p6 = Boolean False
--   @p7 = DateTime 2026-12-31T00:00:00.0000000
--   @p8 = DateTime 2027-01-01T09:00:00.0000000
--   @p9 = NULL
--   @p10 = Guid 11111111-2222-3333-4444-555555555555

-- PostgreSql
UPDATE "users" SET "email" = @p0, "display_name" = @p1, "login_count" = @p2, "last_login_date" = @p3, "updated_by" = @p4, "deleted_by" = @p5, "is_deleted" = @p6, "entity_created_date" = @p7, "entity_updated_date" = @p8, "entity_deleted_date" = @p9 WHERE "id" = @p10
--   @p0 = String ann@x
--   @p1 = NULL
--   @p2 = Int32 0
--   @p3 = NULL
--   @p4 = String julie
--   @p5 = NULL
--   @p6 = Boolean False
--   @p7 = DateTime 2026-12-31T00:00:00.0000000
--   @p8 = DateTime 2027-01-01T09:00:00.0000000
--   @p9 = NULL
--   @p10 = Guid 11111111-2222-3333-4444-555555555555

-- SqlServer
UPDATE [users] SET [Email] = @p0, [DisplayName] = @p1, [LoginCount] = @p2, [LastLoginDate] = @p3, [UpdatedBy] = @p4, [DeletedBy] = @p5, [IsDeleted] = @p6, [EntityCreatedDate] = @p7, [EntityUpdatedDate] = @p8, [EntityDeletedDate] = @p9 WHERE [Id] = @p10
--   @p0 = String ann@x
--   @p1 = NULL
--   @p2 = Int32 0
--   @p3 = NULL
--   @p4 = String julie
--   @p5 = NULL
--   @p6 = Boolean False
--   @p7 = DateTime 2026-12-31T00:00:00.0000000
--   @p8 = DateTime 2027-01-01T09:00:00.0000000
--   @p9 = NULL
--   @p10 = Guid 11111111-2222-3333-4444-555555555555

