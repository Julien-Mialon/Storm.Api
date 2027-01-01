-- Sqlite
UPDATE "Order" SET "CollationId"=@CollationId, "CreatorId"=@CreatorId, "ApproverId"=@ApproverId, "Total"=@Total, "Comment"=@Comment, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, DbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @ApproverId = NULL (DBNull, DbType.Guid)
--   @Total = 12.5 (Decimal, DbType.Decimal)
--   @Comment = NULL (DBNull, DbType.String, size 4000)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)

-- MySql
UPDATE `Order` SET `CollationId`=@CollationId, `CreatorId`=@CreatorId, `ApproverId`=@ApproverId, `Total`=@Total, `Comment`=@Comment, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate WHERE `Id`=@Id
--   @Id = 7 (Int64, MySqlDbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @ApproverId = NULL (DBNull, MySqlDbType.Guid)
--   @Total = 12.5 (Decimal, MySqlDbType.Decimal)
--   @Comment = NULL (DBNull, MySqlDbType.VarChar, size 255)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)

-- PostgreSql
UPDATE "order" SET "collation_id"=:CollationId, "creator_id"=:CreatorId, "approver_id"=:ApproverId, "total"=:Total, "comment"=:Comment, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate WHERE "id"=:Id
--   :Id = 7 (Int64, NpgsqlDbType.Bigint)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :ApproverId = NULL (DBNull, NpgsqlDbType.Uuid)
--   :Total = 12.5 (Decimal, NpgsqlDbType.Numeric)
--   :Comment = NULL (DBNull, NpgsqlDbType.Text, size 4000)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)

-- SqlServer
UPDATE "Order" SET "CollationId"=@CollationId, "CreatorId"=@CreatorId, "ApproverId"=@ApproverId, "Total"=@Total, "Comment"=@Comment, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, SqlDbType.BigInt)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @ApproverId = NULL (DBNull, SqlDbType.UniqueIdentifier)
--   @Total = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
--   @Comment = NULL (DBNull, SqlDbType.NVarChar, size 4000)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
