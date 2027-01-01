-- Sqlite
UPDATE "users" SET "Email" = @p0, "LoginCount" = "LoginCount" + @p1, "DisplayName" = @p2, "LastLoginDate" = @p3, "EntityUpdatedDate" = @p4, "UpdatedBy" = @p5 WHERE "Id" = @p6 AND "IsDeleted" = @p7
--   @p0 = String new@x
--   @p1 = Int32 1
--   @p2 = NULL
--   @p3 = NULL
--   @p4 = String 2027-01-01 09:00:00
--   @p5 = String julie
--   @p6 = Byte[] 0x11111111222233334444555555555555
--   @p7 = Int32 0

-- MySql
UPDATE `users` SET `Email` = @p0, `LoginCount` = `LoginCount` + @p1, `DisplayName` = @p2, `LastLoginDate` = @p3, `EntityUpdatedDate` = @p4, `UpdatedBy` = @p5 WHERE `Id` = @p6 AND `IsDeleted` = @p7
--   @p0 = String new@x
--   @p1 = Int32 1
--   @p2 = NULL
--   @p3 = NULL
--   @p4 = DateTime 2027-01-01T09:00:00.0000000
--   @p5 = String julie
--   @p6 = Guid 11111111-2222-3333-4444-555555555555
--   @p7 = Boolean False

-- PostgreSql
UPDATE "users" SET "email" = @p0, "login_count" = "login_count" + @p1, "display_name" = @p2, "last_login_date" = @p3, "entity_updated_date" = @p4, "updated_by" = @p5 WHERE "id" = @p6 AND "is_deleted" = @p7
--   @p0 = String new@x
--   @p1 = Int32 1
--   @p2 = NULL
--   @p3 = NULL
--   @p4 = DateTime 2027-01-01T09:00:00.0000000
--   @p5 = String julie
--   @p6 = Guid 11111111-2222-3333-4444-555555555555
--   @p7 = Boolean False

-- SqlServer
UPDATE [users] SET [Email] = @p0, [LoginCount] = [LoginCount] + @p1, [DisplayName] = @p2, [LastLoginDate] = @p3, [EntityUpdatedDate] = @p4, [UpdatedBy] = @p5 WHERE [Id] = @p6 AND [IsDeleted] = @p7
--   @p0 = String new@x
--   @p1 = Int32 1
--   @p2 = NULL
--   @p3 = NULL
--   @p4 = DateTime 2027-01-01T09:00:00.0000000
--   @p5 = String julie
--   @p6 = Guid 11111111-2222-3333-4444-555555555555
--   @p7 = Boolean False

