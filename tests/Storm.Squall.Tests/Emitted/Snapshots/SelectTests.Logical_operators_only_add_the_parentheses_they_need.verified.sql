-- Sqlite
SELECT "t0"."Id", "t0"."Email", "t0"."DisplayName", "t0"."LoginCount", "t0"."LastLoginDate", "t0"."UpdatedBy", "t0"."DeletedBy", "t0"."IsDeleted", "t0"."EntityCreatedDate", "t0"."EntityUpdatedDate", "t0"."EntityDeletedDate" FROM "users" "t0" WHERE ("t0"."LoginCount" = @p0 OR "t0"."LoginCount" = @p1 OR "t0"."LoginCount" = @p2) AND "t0"."IsDeleted" = @p3 AND NOT ("t0"."Email" = @p4 AND "t0"."DisplayName" = @p5)
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 3
--   @p3 = Int32 0
--   @p4 = String ann@x
--   @p5 = String Ann

-- MySql
SELECT `t0`.`Id`, `t0`.`Email`, `t0`.`DisplayName`, `t0`.`LoginCount`, `t0`.`LastLoginDate`, `t0`.`UpdatedBy`, `t0`.`DeletedBy`, `t0`.`IsDeleted`, `t0`.`EntityCreatedDate`, `t0`.`EntityUpdatedDate`, `t0`.`EntityDeletedDate` FROM `users` `t0` WHERE (`t0`.`LoginCount` = @p0 OR `t0`.`LoginCount` = @p1 OR `t0`.`LoginCount` = @p2) AND `t0`.`IsDeleted` = @p3 AND NOT (`t0`.`Email` = @p4 AND `t0`.`DisplayName` = @p5)
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 3
--   @p3 = Boolean False
--   @p4 = String ann@x
--   @p5 = String Ann

-- PostgreSql
SELECT "t0"."id", "t0"."email", "t0"."display_name", "t0"."login_count", "t0"."last_login_date", "t0"."updated_by", "t0"."deleted_by", "t0"."is_deleted", "t0"."entity_created_date", "t0"."entity_updated_date", "t0"."entity_deleted_date" FROM "users" "t0" WHERE ("t0"."login_count" = @p0 OR "t0"."login_count" = @p1 OR "t0"."login_count" = @p2) AND "t0"."is_deleted" = @p3 AND NOT ("t0"."email" = @p4 AND "t0"."display_name" = @p5)
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 3
--   @p3 = Boolean False
--   @p4 = String ann@x
--   @p5 = String Ann

-- SqlServer
SELECT [t0].[Id], [t0].[Email], [t0].[DisplayName], [t0].[LoginCount], [t0].[LastLoginDate], [t0].[UpdatedBy], [t0].[DeletedBy], [t0].[IsDeleted], [t0].[EntityCreatedDate], [t0].[EntityUpdatedDate], [t0].[EntityDeletedDate] FROM [users] [t0] WHERE ([t0].[LoginCount] = @p0 OR [t0].[LoginCount] = @p1 OR [t0].[LoginCount] = @p2) AND [t0].[IsDeleted] = @p3 AND NOT ([t0].[Email] = @p4 AND [t0].[DisplayName] = @p5)
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 3
--   @p3 = Boolean False
--   @p4 = String ann@x
--   @p5 = String Ann

