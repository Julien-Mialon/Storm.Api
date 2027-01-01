-- Sqlite
SELECT "t0"."Id", "t0"."Email", "t0"."DisplayName", "t0"."LoginCount", "t0"."LastLoginDate", "t0"."UpdatedBy", "t0"."DeletedBy", "t0"."IsDeleted", "t0"."EntityCreatedDate", "t0"."EntityUpdatedDate", "t0"."EntityDeletedDate" FROM "users" "t0" WHERE ("t0"."LoginCount" + @p0) * @p1 > @p2 AND "t0"."LoginCount" - @p3 < @p4
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 10
--   @p3 = Int32 1
--   @p4 = Int32 5

-- MySql
SELECT `t0`.`Id`, `t0`.`Email`, `t0`.`DisplayName`, `t0`.`LoginCount`, `t0`.`LastLoginDate`, `t0`.`UpdatedBy`, `t0`.`DeletedBy`, `t0`.`IsDeleted`, `t0`.`EntityCreatedDate`, `t0`.`EntityUpdatedDate`, `t0`.`EntityDeletedDate` FROM `users` `t0` WHERE (`t0`.`LoginCount` + @p0) * @p1 > @p2 AND `t0`.`LoginCount` - @p3 < @p4
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 10
--   @p3 = Int32 1
--   @p4 = Int32 5

-- PostgreSql
SELECT "t0"."id", "t0"."email", "t0"."display_name", "t0"."login_count", "t0"."last_login_date", "t0"."updated_by", "t0"."deleted_by", "t0"."is_deleted", "t0"."entity_created_date", "t0"."entity_updated_date", "t0"."entity_deleted_date" FROM "users" "t0" WHERE ("t0"."login_count" + @p0) * @p1 > @p2 AND "t0"."login_count" - @p3 < @p4
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 10
--   @p3 = Int32 1
--   @p4 = Int32 5

-- SqlServer
SELECT [t0].[Id], [t0].[Email], [t0].[DisplayName], [t0].[LoginCount], [t0].[LastLoginDate], [t0].[UpdatedBy], [t0].[DeletedBy], [t0].[IsDeleted], [t0].[EntityCreatedDate], [t0].[EntityUpdatedDate], [t0].[EntityDeletedDate] FROM [users] [t0] WHERE ([t0].[LoginCount] + @p0) * @p1 > @p2 AND [t0].[LoginCount] - @p3 < @p4
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 10
--   @p3 = Int32 1
--   @p4 = Int32 5

