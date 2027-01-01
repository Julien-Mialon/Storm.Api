-- Sqlite
SELECT "t0"."Id", "t0"."Text", "t0"."OptionalText", "t0"."ShortText", "t0"."LongText", "t0"."Flag", "t0"."Byte", "t0"."Short", "t0"."Integer", "t0"."Long", "t0"."Float", "t0"."Double", "t0"."Decimal", "t0"."Price", "t0"."Date", "t0"."DateWithOffset", "t0"."Day", "t0"."Time", "t0"."Duration", "t0"."Data", "t0"."Status", "t0"."Permissions", "t0"."Priority", "t0"."UnsignedFlags", "t0"."LargeNumber", "t0"."OptionalInteger", "t0"."OptionalStatus", "t0"."renamed_Column", "t0"."WithDefault", "t0"."OptionalWithDefault" FROM "EveryType" "t0" WHERE "t0"."Id" = @p0 AND "t0"."Flag" = @p1 AND "t0"."Decimal" = @p2 AND "t0"."Date" = @p3 AND "t0"."DateWithOffset" = @p4 AND "t0"."Day" = @p5 AND "t0"."Time" = @p6 AND "t0"."Duration" = @p7 AND "t0"."Status" = @p8 AND "t0"."Permissions" = @p9 AND "t0"."Priority" = @p10
--   @p0 = Byte[] 0x11111111222233334444555555555555
--   @p1 = Int32 1
--   @p2 = Double 1.5
--   @p3 = String 2027-01-02 03:04:05
--   @p4 = String 2027-01-02T01:04:05.0000000+00:00
--   @p5 = String 2027-01-02 00:00:00
--   @p6 = Int64 486000000000
--   @p7 = Int64 600000000
--   @p8 = String Paid
--   @p9 = Int64 3
--   @p10 = Int64 1

-- MySql
SELECT `t0`.`Id`, `t0`.`Text`, `t0`.`OptionalText`, `t0`.`ShortText`, `t0`.`LongText`, `t0`.`Flag`, `t0`.`Byte`, `t0`.`Short`, `t0`.`Integer`, `t0`.`Long`, `t0`.`Float`, `t0`.`Double`, `t0`.`Decimal`, `t0`.`Price`, `t0`.`Date`, `t0`.`DateWithOffset`, `t0`.`Day`, `t0`.`Time`, `t0`.`Duration`, `t0`.`Data`, `t0`.`Status`, `t0`.`Permissions`, `t0`.`Priority`, `t0`.`UnsignedFlags`, `t0`.`LargeNumber`, `t0`.`OptionalInteger`, `t0`.`OptionalStatus`, `t0`.`renamed_Column`, `t0`.`WithDefault`, `t0`.`OptionalWithDefault` FROM `EveryType` `t0` WHERE `t0`.`Id` = @p0 AND `t0`.`Flag` = @p1 AND `t0`.`Decimal` = @p2 AND `t0`.`Date` = @p3 AND `t0`.`DateWithOffset` = @p4 AND `t0`.`Day` = @p5 AND `t0`.`Time` = @p6 AND `t0`.`Duration` = @p7 AND `t0`.`Status` = @p8 AND `t0`.`Permissions` = @p9 AND `t0`.`Priority` = @p10
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = Boolean True
--   @p2 = Decimal 1.5
--   @p3 = DateTime 2027-01-02T03:04:05.0000000
--   @p4 = String 2027-01-02T01:04:05.0000000+00:00
--   @p5 = DateTime 2027-01-02T00:00:00.0000000
--   @p6 = Int64 486000000000
--   @p7 = Int64 600000000
--   @p8 = String Paid
--   @p9 = Int64 3
--   @p10 = Int64 1

-- PostgreSql
SELECT "t0"."id", "t0"."text", "t0"."optional_text", "t0"."short_text", "t0"."long_text", "t0"."flag", "t0"."byte", "t0"."short", "t0"."integer", "t0"."long", "t0"."float", "t0"."double", "t0"."decimal", "t0"."price", "t0"."date", "t0"."date_with_offset", "t0"."day", "t0"."time", "t0"."duration", "t0"."data", "t0"."status", "t0"."permissions", "t0"."priority", "t0"."unsigned_flags", "t0"."large_number", "t0"."optional_integer", "t0"."optional_status", "t0"."renamed_Column", "t0"."with_default", "t0"."optional_with_default" FROM "every_type" "t0" WHERE "t0"."id" = @p0 AND "t0"."flag" = @p1 AND "t0"."decimal" = @p2 AND "t0"."date" = @p3 AND "t0"."date_with_offset" = @p4 AND "t0"."day" = @p5 AND "t0"."time" = @p6 AND "t0"."duration" = @p7 AND "t0"."status" = @p8 AND "t0"."permissions" = @p9 AND "t0"."priority" = @p10
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = Boolean True
--   @p2 = Decimal 1.5
--   @p3 = DateTime 2027-01-02T03:04:05.0000000
--   @p4 = DateTimeOffset 2027-01-02T01:04:05.0000000+00:00
--   @p5 = DateTime 2027-01-02T00:00:00.0000000
--   @p6 = Int64 486000000000
--   @p7 = Int64 600000000
--   @p8 = String Paid
--   @p9 = Int64 3
--   @p10 = Int64 1

-- SqlServer
SELECT [t0].[Id], [t0].[Text], [t0].[OptionalText], [t0].[ShortText], [t0].[LongText], [t0].[Flag], [t0].[Byte], [t0].[Short], [t0].[Integer], [t0].[Long], [t0].[Float], [t0].[Double], [t0].[Decimal], [t0].[Price], [t0].[Date], [t0].[DateWithOffset], [t0].[Day], [t0].[Time], [t0].[Duration], [t0].[Data], [t0].[Status], [t0].[Permissions], [t0].[Priority], [t0].[UnsignedFlags], [t0].[LargeNumber], [t0].[OptionalInteger], [t0].[OptionalStatus], [t0].[renamed_Column], [t0].[WithDefault], [t0].[OptionalWithDefault] FROM [EveryType] [t0] WHERE [t0].[Id] = @p0 AND [t0].[Flag] = @p1 AND [t0].[Decimal] = @p2 AND [t0].[Date] = @p3 AND [t0].[DateWithOffset] = @p4 AND [t0].[Day] = @p5 AND [t0].[Time] = @p6 AND [t0].[Duration] = @p7 AND [t0].[Status] = @p8 AND [t0].[Permissions] = @p9 AND [t0].[Priority] = @p10
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = Boolean True
--   @p2 = Decimal 1.5
--   @p3 = DateTime 2027-01-02T03:04:05.0000000
--   @p4 = DateTimeOffset 2027-01-02T03:04:05.0000000+02:00
--   @p5 = DateTime 2027-01-02T00:00:00.0000000
--   @p6 = TimeSpan 13:30:00
--   @p7 = Int64 600000000
--   @p8 = String Paid
--   @p9 = Int64 3
--   @p10 = Int64 1

