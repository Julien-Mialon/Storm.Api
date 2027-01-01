-- SqlServer
-- SqlServerHasForeignKey

				SELECT con.name
				FROM sys.foreign_keys con
				where con.name = 'FK_Order_Users_CreatorId'
-- SqlServerDropDefaultConstraint

				SELECT con.name
				FROM sys.default_constraints con
				LEFT OUTER JOIN sys.objects t ON con.parent_object_id = t.object_id
				LEFT OUTER JOIN sys.all_columns col ON con.parent_column_id = col.column_id AND con.parent_object_id = col.object_id
				WHERE t.name = 'Users' AND col.name = 'LoginCount'
ALTER TABLE "Users" DROP CONSTRAINT constraint_or_index_name;
-- SqlServerDropIndexOnColumn

			SELECT indexes.Name as Name
				FROM sys.indexes indexes
		        LEFT JOIN sys.tables tables ON indexes.object_id = tables.object_id
		        LEFT JOIN sys.index_columns indexColumns ON indexes.index_id = indexColumns.index_id AND indexes.object_id = indexColumns.object_id
		        LEFT JOIN sys.columns columns ON indexColumns.column_id = columns.column_id AND columns.object_id = indexes.object_id
		    WHERE tables.name = @tableName AND columns.name = @columnName
--   tableName = 'Users' (String, SqlDbType.NVarChar, size 4000)
--   columnName = 'Email' (String, SqlDbType.NVarChar, size 4000)
DROP INDEX IF EXISTS constraint_or_index_name ON Users
