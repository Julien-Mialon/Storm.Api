-- Sqlite
UPDATE "users" SET a = 1 WHERE b IN (@p0, @p1, @p2) AND c IN (@p3, @p4) AND d = @p5
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 3
--   @p3 = String Draft
--   @p4 = String Paid
--   @p5 = Byte[] 0x0102

-- MySql
UPDATE `users` SET a = 1 WHERE b IN (@p0, @p1, @p2) AND c IN (@p3, @p4) AND d = @p5
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 3
--   @p3 = String Draft
--   @p4 = String Paid
--   @p5 = Byte[] 0x0102

-- PostgreSql
UPDATE "users" SET a = 1 WHERE b IN (@p0, @p1, @p2) AND c IN (@p3, @p4) AND d = @p5
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 3
--   @p3 = String Draft
--   @p4 = String Paid
--   @p5 = Byte[] 0x0102

-- SqlServer
UPDATE [users] SET a = 1 WHERE b IN (@p0, @p1, @p2) AND c IN (@p3, @p4) AND d = @p5
--   @p0 = Int32 1
--   @p1 = Int32 2
--   @p2 = Int32 3
--   @p3 = String Draft
--   @p4 = String Paid
--   @p5 = Byte[] 0x0102

