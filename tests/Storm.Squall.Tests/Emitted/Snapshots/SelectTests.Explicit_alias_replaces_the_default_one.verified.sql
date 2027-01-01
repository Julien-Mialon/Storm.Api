-- Sqlite
SELECT "person"."Id", "person"."Email", "person"."DisplayName", "person"."LoginCount", "person"."LastLoginDate", "person"."UpdatedBy", "person"."DeletedBy", "person"."IsDeleted", "person"."EntityCreatedDate", "person"."EntityUpdatedDate", "person"."EntityDeletedDate" FROM "users" "person" WHERE "person"."Id" = @p0
--   @p0 = Byte[] 0x11111111222233334444555555555555

-- MySql
SELECT `person`.`Id`, `person`.`Email`, `person`.`DisplayName`, `person`.`LoginCount`, `person`.`LastLoginDate`, `person`.`UpdatedBy`, `person`.`DeletedBy`, `person`.`IsDeleted`, `person`.`EntityCreatedDate`, `person`.`EntityUpdatedDate`, `person`.`EntityDeletedDate` FROM `users` `person` WHERE `person`.`Id` = @p0
--   @p0 = Guid 11111111-2222-3333-4444-555555555555

-- PostgreSql
SELECT "person"."id", "person"."email", "person"."display_name", "person"."login_count", "person"."last_login_date", "person"."updated_by", "person"."deleted_by", "person"."is_deleted", "person"."entity_created_date", "person"."entity_updated_date", "person"."entity_deleted_date" FROM "users" "person" WHERE "person"."id" = @p0
--   @p0 = Guid 11111111-2222-3333-4444-555555555555

-- SqlServer
SELECT [person].[Id], [person].[Email], [person].[DisplayName], [person].[LoginCount], [person].[LastLoginDate], [person].[UpdatedBy], [person].[DeletedBy], [person].[IsDeleted], [person].[EntityCreatedDate], [person].[EntityUpdatedDate], [person].[EntityDeletedDate] FROM [users] [person] WHERE [person].[Id] = @p0
--   @p0 = Guid 11111111-2222-3333-4444-555555555555

