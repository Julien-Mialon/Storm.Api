-- Sqlite
UPDATE "EveryType" SET "Integer" = @p0, "renamed_Column" = "Integer", "WithDefault" = "renamed_Column" + @p1
--   @p0 = Int32 7
--   @p1 = Int32 1

-- MySql
UPDATE `EveryType` SET `WithDefault` = `renamed_Column` + @p0, `renamed_Column` = `Integer`, `Integer` = @p1
--   @p0 = Int32 1
--   @p1 = Int32 7

-- PostgreSql
UPDATE "every_type" SET "integer" = @p0, "renamed_Column" = "integer", "with_default" = "renamed_Column" + @p1
--   @p0 = Int32 7
--   @p1 = Int32 1

-- SqlServer
UPDATE [EveryType] SET [Integer] = @p0, [renamed_Column] = [Integer], [WithDefault] = [renamed_Column] + @p1
--   @p0 = Int32 7
--   @p1 = Int32 1

