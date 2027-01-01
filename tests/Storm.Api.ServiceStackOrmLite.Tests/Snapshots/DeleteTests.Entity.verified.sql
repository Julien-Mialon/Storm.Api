-- Sqlite
DELETE FROM "Order" WHERE "Id"=@Id AND "CollationId"=@CollationId AND "CreatorId"=@CreatorId AND "ApproverId" IS NULL AND "Total"=@Total AND "Comment" IS NULL AND "EntityCreatedDate"=@EntityCreatedDate AND "EntityUpdatedDate" IS NULL
--   @Id = 7 (Int64, DbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Total = 12.5 (Decimal, DbType.Decimal)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)

-- MySql
DELETE FROM `Order` WHERE `Id`=@Id AND `CollationId`=@CollationId AND `CreatorId`=@CreatorId AND `ApproverId` IS NULL AND `Total`=@Total AND `Comment` IS NULL AND `EntityCreatedDate`=@EntityCreatedDate AND `EntityUpdatedDate` IS NULL
--   @Id = 7 (Int64, MySqlDbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Total = 12.5 (Decimal, MySqlDbType.Decimal)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)

-- PostgreSql
DELETE FROM "order" WHERE "id"=:Id AND "collation_id"=:CollationId AND "creator_id"=:CreatorId AND "approver_id" IS NULL AND "total"=:Total AND "comment" IS NULL AND "entity_created_date"=:EntityCreatedDate AND "entity_updated_date" IS NULL
--   :Id = 7 (Int64, NpgsqlDbType.Bigint)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Total = 12.5 (Decimal, NpgsqlDbType.Numeric)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)

-- SqlServer
DELETE FROM "Order" WHERE "Id"=@Id AND "CollationId"=@CollationId AND "CreatorId"=@CreatorId AND "ApproverId" IS NULL AND "Total"=@Total AND "Comment" IS NULL AND "EntityCreatedDate"=@EntityCreatedDate AND "EntityUpdatedDate" IS NULL
--   @Id = 7 (Int64, SqlDbType.BigInt)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Total = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
