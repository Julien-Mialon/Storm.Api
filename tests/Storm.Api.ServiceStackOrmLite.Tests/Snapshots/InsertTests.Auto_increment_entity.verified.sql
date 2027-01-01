-- Sqlite
-- without selectIdentity
INSERT INTO "Order" ("CollationId","CreatorId","ApproverId","Total","Comment","EntityCreatedDate","EntityUpdatedDate") VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @ApproverId = NULL (DBNull, DbType.Guid)
--   @Total = 12.5 (Decimal, DbType.Decimal)
--   @Comment = NULL (DBNull, DbType.String, size 4000)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
-- with selectIdentity
INSERT INTO "Order" ("CollationId","CreatorId","ApproverId","Total","Comment","EntityCreatedDate","EntityUpdatedDate") VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate); SELECT last_insert_rowid()
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @ApproverId = NULL (DBNull, DbType.Guid)
--   @Total = 12.5 (Decimal, DbType.Decimal)
--   @Comment = NULL (DBNull, DbType.String, size 4000)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)

-- MySql
-- without selectIdentity
INSERT INTO `Order` (`CollationId`,`CreatorId`,`ApproverId`,`Total`,`Comment`,`EntityCreatedDate`,`EntityUpdatedDate`) VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @ApproverId = NULL (DBNull, MySqlDbType.Guid)
--   @Total = 12.5 (Decimal, MySqlDbType.Decimal)
--   @Comment = NULL (DBNull, MySqlDbType.VarChar, size 255)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
-- with selectIdentity
INSERT INTO `Order` (`CollationId`,`CreatorId`,`ApproverId`,`Total`,`Comment`,`EntityCreatedDate`,`EntityUpdatedDate`) VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate); SELECT LAST_INSERT_ID()
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @ApproverId = NULL (DBNull, MySqlDbType.Guid)
--   @Total = 12.5 (Decimal, MySqlDbType.Decimal)
--   @Comment = NULL (DBNull, MySqlDbType.VarChar, size 255)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)

-- PostgreSql
-- without selectIdentity
INSERT INTO "order" ("collation_id","creator_id","approver_id","total","comment","entity_created_date","entity_updated_date") VALUES (:CollationId,:CreatorId,:ApproverId,:Total,:Comment,:EntityCreatedDate,:EntityUpdatedDate)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :ApproverId = NULL (DBNull, NpgsqlDbType.Uuid)
--   :Total = 12.5 (Decimal, NpgsqlDbType.Numeric)
--   :Comment = NULL (DBNull, NpgsqlDbType.Text, size 4000)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- with selectIdentity
INSERT INTO "order" ("collation_id","creator_id","approver_id","total","comment","entity_created_date","entity_updated_date") VALUES (:CollationId,:CreatorId,:ApproverId,:Total,:Comment,:EntityCreatedDate,:EntityUpdatedDate) RETURNING "id"
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :ApproverId = NULL (DBNull, NpgsqlDbType.Uuid)
--   :Total = 12.5 (Decimal, NpgsqlDbType.Numeric)
--   :Comment = NULL (DBNull, NpgsqlDbType.Text, size 4000)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)

-- SqlServer
-- without selectIdentity
INSERT INTO "Order" ("CollationId","CreatorId","ApproverId","Total","Comment","EntityCreatedDate","EntityUpdatedDate") VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @ApproverId = NULL (DBNull, SqlDbType.UniqueIdentifier)
--   @Total = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
--   @Comment = NULL (DBNull, SqlDbType.NVarChar, size 4000)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
-- with selectIdentity
INSERT INTO "Order" ("CollationId","CreatorId","ApproverId","Total","Comment","EntityCreatedDate","EntityUpdatedDate") VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate); SELECT SCOPE_IDENTITY()
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @ApproverId = NULL (DBNull, SqlDbType.UniqueIdentifier)
--   @Total = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
--   @Comment = NULL (DBNull, SqlDbType.NVarChar, size 4000)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
