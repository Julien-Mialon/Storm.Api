-- Sqlite
SELECT "t0"."Id", "t0"."Email", "t0"."DisplayName", "t0"."LoginCount", "t0"."LastLoginDate", "t0"."UpdatedBy", "t0"."DeletedBy", "t0"."IsDeleted", "t0"."EntityCreatedDate", "t0"."EntityUpdatedDate", "t0"."EntityDeletedDate" FROM "users" "t0" WHERE "t0"."Email" = @p0 AND "t0"."Email" <> @p1 AND "t0"."LoginCount" > @p2 AND "t0"."LoginCount" >= @p3 AND "t0"."LoginCount" < @p4 AND "t0"."LoginCount" <= @p5 AND "t0"."EntityUpdatedDate" > "t0"."EntityCreatedDate"
--   @p0 = String ann@x
--   @p1 = String bob@x
--   @p2 = Int32 1
--   @p3 = Int32 2
--   @p4 = Int32 10
--   @p5 = Int32 9

-- MySql
SELECT `t0`.`Id`, `t0`.`Email`, `t0`.`DisplayName`, `t0`.`LoginCount`, `t0`.`LastLoginDate`, `t0`.`UpdatedBy`, `t0`.`DeletedBy`, `t0`.`IsDeleted`, `t0`.`EntityCreatedDate`, `t0`.`EntityUpdatedDate`, `t0`.`EntityDeletedDate` FROM `users` `t0` WHERE `t0`.`Email` = @p0 AND `t0`.`Email` <> @p1 AND `t0`.`LoginCount` > @p2 AND `t0`.`LoginCount` >= @p3 AND `t0`.`LoginCount` < @p4 AND `t0`.`LoginCount` <= @p5 AND `t0`.`EntityUpdatedDate` > `t0`.`EntityCreatedDate`
--   @p0 = String ann@x
--   @p1 = String bob@x
--   @p2 = Int32 1
--   @p3 = Int32 2
--   @p4 = Int32 10
--   @p5 = Int32 9

-- PostgreSql
SELECT "t0"."id", "t0"."email", "t0"."display_name", "t0"."login_count", "t0"."last_login_date", "t0"."updated_by", "t0"."deleted_by", "t0"."is_deleted", "t0"."entity_created_date", "t0"."entity_updated_date", "t0"."entity_deleted_date" FROM "users" "t0" WHERE "t0"."email" = @p0 AND "t0"."email" <> @p1 AND "t0"."login_count" > @p2 AND "t0"."login_count" >= @p3 AND "t0"."login_count" < @p4 AND "t0"."login_count" <= @p5 AND "t0"."entity_updated_date" > "t0"."entity_created_date"
--   @p0 = String ann@x
--   @p1 = String bob@x
--   @p2 = Int32 1
--   @p3 = Int32 2
--   @p4 = Int32 10
--   @p5 = Int32 9

-- SqlServer
SELECT [t0].[Id], [t0].[Email], [t0].[DisplayName], [t0].[LoginCount], [t0].[LastLoginDate], [t0].[UpdatedBy], [t0].[DeletedBy], [t0].[IsDeleted], [t0].[EntityCreatedDate], [t0].[EntityUpdatedDate], [t0].[EntityDeletedDate] FROM [users] [t0] WHERE [t0].[Email] = @p0 AND [t0].[Email] <> @p1 AND [t0].[LoginCount] > @p2 AND [t0].[LoginCount] >= @p3 AND [t0].[LoginCount] < @p4 AND [t0].[LoginCount] <= @p5 AND [t0].[EntityUpdatedDate] > [t0].[EntityCreatedDate]
--   @p0 = String ann@x
--   @p1 = String bob@x
--   @p2 = Int32 1
--   @p3 = Int32 2
--   @p4 = Int32 10
--   @p5 = Int32 9

