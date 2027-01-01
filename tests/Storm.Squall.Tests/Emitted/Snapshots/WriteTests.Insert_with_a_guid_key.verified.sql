-- Sqlite
INSERT INTO "users" ("Id", "Email", "DisplayName", "LoginCount", "LastLoginDate", "UpdatedBy", "DeletedBy", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate") VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10)
--   @p0 = Byte[] 0x11111111222233334444555555555555
--   @p1 = String ann@x
--   @p2 = NULL
--   @p3 = Int32 0
--   @p4 = NULL
--   @p5 = NULL
--   @p6 = NULL
--   @p7 = Int32 0
--   @p8 = String 2027-01-01 09:00:00
--   @p9 = NULL
--   @p10 = NULL

-- MySql
INSERT INTO `users` (`Id`, `Email`, `DisplayName`, `LoginCount`, `LastLoginDate`, `UpdatedBy`, `DeletedBy`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate`) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10)
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = String ann@x
--   @p2 = NULL
--   @p3 = Int32 0
--   @p4 = NULL
--   @p5 = NULL
--   @p6 = NULL
--   @p7 = Boolean False
--   @p8 = DateTime 2027-01-01T09:00:00.0000000
--   @p9 = NULL
--   @p10 = NULL

-- PostgreSql
INSERT INTO "users" ("id", "email", "display_name", "login_count", "last_login_date", "updated_by", "deleted_by", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date") VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10)
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = String ann@x
--   @p2 = NULL
--   @p3 = Int32 0
--   @p4 = NULL
--   @p5 = NULL
--   @p6 = NULL
--   @p7 = Boolean False
--   @p8 = DateTime 2027-01-01T09:00:00.0000000
--   @p9 = NULL
--   @p10 = NULL

-- SqlServer
INSERT INTO [users] ([Id], [Email], [DisplayName], [LoginCount], [LastLoginDate], [UpdatedBy], [DeletedBy], [IsDeleted], [EntityCreatedDate], [EntityUpdatedDate], [EntityDeletedDate]) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10)
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = String ann@x
--   @p2 = NULL
--   @p3 = Int32 0
--   @p4 = NULL
--   @p5 = NULL
--   @p6 = NULL
--   @p7 = Boolean False
--   @p8 = DateTime 2027-01-01T09:00:00.0000000
--   @p9 = NULL
--   @p10 = NULL

