-- Sqlite
UPDATE "users" SET "IsDeleted" = @p0, "EntityDeletedDate" = @p1, "DeletedBy" = @p2 WHERE "Id" = @p3 AND "IsDeleted" = @p4
--   @p0 = Int32 1
--   @p1 = String 2027-01-01 09:00:00
--   @p2 = String julie
--   @p3 = Byte[] 0x11111111222233334444555555555555
--   @p4 = Int32 0
UPDATE "users" SET "IsDeleted" = @p0, "EntityDeletedDate" = @p1, "DeletedBy" = @p2 WHERE "Id" = @p3 AND "IsDeleted" = @p4
--   @p0 = Int32 1
--   @p1 = String 2027-01-01 09:00:00
--   @p2 = String julie
--   @p3 = Byte[] 0x11111111222233334444555555555555
--   @p4 = Int32 0
UPDATE "users" SET "IsDeleted" = @p0, "EntityDeletedDate" = @p1, "DeletedBy" = @p2 WHERE ("Email" = @p3 OR "Email" = @p4) AND "IsDeleted" = @p5
--   @p0 = Int32 1
--   @p1 = String 2027-01-01 09:00:00
--   @p2 = String julie
--   @p3 = String a
--   @p4 = String b
--   @p5 = Int32 0
UPDATE "users" SET "IsDeleted" = @p0, "EntityDeletedDate" = @p1, "DeletedBy" = @p2 WHERE "IsDeleted" = @p3
--   @p0 = Int32 1
--   @p1 = String 2027-01-01 09:00:00
--   @p2 = String julie
--   @p3 = Int32 0

-- MySql
UPDATE `users` SET `IsDeleted` = @p0, `EntityDeletedDate` = @p1, `DeletedBy` = @p2 WHERE `Id` = @p3 AND `IsDeleted` = @p4
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = Guid 11111111-2222-3333-4444-555555555555
--   @p4 = Boolean False
UPDATE `users` SET `IsDeleted` = @p0, `EntityDeletedDate` = @p1, `DeletedBy` = @p2 WHERE `Id` = @p3 AND `IsDeleted` = @p4
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = Guid 11111111-2222-3333-4444-555555555555
--   @p4 = Boolean False
UPDATE `users` SET `IsDeleted` = @p0, `EntityDeletedDate` = @p1, `DeletedBy` = @p2 WHERE (`Email` = @p3 OR `Email` = @p4) AND `IsDeleted` = @p5
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = String a
--   @p4 = String b
--   @p5 = Boolean False
UPDATE `users` SET `IsDeleted` = @p0, `EntityDeletedDate` = @p1, `DeletedBy` = @p2 WHERE `IsDeleted` = @p3
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = Boolean False

-- PostgreSql
UPDATE "users" SET "is_deleted" = @p0, "entity_deleted_date" = @p1, "deleted_by" = @p2 WHERE "id" = @p3 AND "is_deleted" = @p4
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = Guid 11111111-2222-3333-4444-555555555555
--   @p4 = Boolean False
UPDATE "users" SET "is_deleted" = @p0, "entity_deleted_date" = @p1, "deleted_by" = @p2 WHERE "id" = @p3 AND "is_deleted" = @p4
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = Guid 11111111-2222-3333-4444-555555555555
--   @p4 = Boolean False
UPDATE "users" SET "is_deleted" = @p0, "entity_deleted_date" = @p1, "deleted_by" = @p2 WHERE ("email" = @p3 OR "email" = @p4) AND "is_deleted" = @p5
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = String a
--   @p4 = String b
--   @p5 = Boolean False
UPDATE "users" SET "is_deleted" = @p0, "entity_deleted_date" = @p1, "deleted_by" = @p2 WHERE "is_deleted" = @p3
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = Boolean False

-- SqlServer
UPDATE [users] SET [IsDeleted] = @p0, [EntityDeletedDate] = @p1, [DeletedBy] = @p2 WHERE [Id] = @p3 AND [IsDeleted] = @p4
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = Guid 11111111-2222-3333-4444-555555555555
--   @p4 = Boolean False
UPDATE [users] SET [IsDeleted] = @p0, [EntityDeletedDate] = @p1, [DeletedBy] = @p2 WHERE [Id] = @p3 AND [IsDeleted] = @p4
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = Guid 11111111-2222-3333-4444-555555555555
--   @p4 = Boolean False
UPDATE [users] SET [IsDeleted] = @p0, [EntityDeletedDate] = @p1, [DeletedBy] = @p2 WHERE ([Email] = @p3 OR [Email] = @p4) AND [IsDeleted] = @p5
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = String a
--   @p4 = String b
--   @p5 = Boolean False
UPDATE [users] SET [IsDeleted] = @p0, [EntityDeletedDate] = @p1, [DeletedBy] = @p2 WHERE [IsDeleted] = @p3
--   @p0 = Boolean True
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = String julie
--   @p3 = Boolean False

