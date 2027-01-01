-- Sqlite
SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name = 'HTMLPage2Entity' COLLATE NOCASE
CREATE TABLE "HTMLPage2Entity" 
(
  "Id" INTEGER PRIMARY KEY, 
  "UserID" INTEGER NOT NULL, 
  "HTMLUrl2" INTEGER NOT NULL, 
  "SHA256Hash" INTEGER NOT NULL UNIQUE, 
  "Address2Line1" INTEGER NOT NULL, 
  "URL" INTEGER NOT NULL, 
  "ABTest" INTEGER NOT NULL, 
  "Is3DModel" INTEGER NOT NULL, 
  "Under_Score" INTEGER NOT NULL, 
  "lowerStart" INTEGER NOT NULL, 
  "Order" INTEGER NOT NULL, 
  "ColumnNameLongEnoughToExceedTheIdentifierLimitOfPostgreSqlAndMySql" INTEGER NOT NULL, 
  "ExplicitAlias" INTEGER NOT NULL 
);
CREATE INDEX idx_htmlpage2entity_userid ON "HTMLPage2Entity" ("UserID");
CREATE UNIQUE INDEX uidx_htmlpage2entity_htmlurl2 ON "HTMLPage2Entity" ("HTMLUrl2");
CREATE INDEX idx_htmlpage2entity_columnnamelongenoughtoexceedtheidentifierlimitofpostgresqlandmysql ON "HTMLPage2Entity" ("ColumnNameLongEnoughToExceedTheIdentifierLimitOfPostgreSqlAndMySql");
CREATE INDEX idx_htmlpage2entity_explicitalias ON "HTMLPage2Entity" ("ExplicitAlias");

-- MySql
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'HTMLPage2Entity' AND TABLE_SCHEMA = 'storm'
CREATE TABLE `HTMLPage2Entity` 
(
  `Id` BIGINT PRIMARY KEY, 
  `UserID` INT(11) NOT NULL, 
  `HTMLUrl2` INT(11) NOT NULL, 
  `SHA256Hash` INT(11) NOT NULL UNIQUE, 
  `Address2Line1` INT(11) NOT NULL, 
  `URL` INT(11) NOT NULL, 
  `ABTest` INT(11) NOT NULL, 
  `Is3DModel` INT(11) NOT NULL, 
  `Under_Score` INT(11) NOT NULL, 
  `lowerStart` INT(11) NOT NULL, 
  `Order` INT(11) NOT NULL, 
  `ColumnNameLongEnoughToExceedTheIdentifierLimitOfPostgreSqlAndMySql` INT(11) NOT NULL, 
  `ExplicitAlias` INT(11) NOT NULL 
);
CREATE INDEX idx_htmlpage2entity_userid ON `HTMLPage2Entity` (`UserID`);
CREATE UNIQUE INDEX uidx_htmlpage2entity_htmlurl2 ON `HTMLPage2Entity` (`HTMLUrl2`);
CREATE INDEX idx_htmlpage2entity_columnnamelongenoughtoexceedtheidentifierlimitofpostgresqlandmysql ON `HTMLPage2Entity` (`ColumnNameLongEnoughToExceedTheIdentifierLimitOfPostgreSqlAndMySql`);
CREATE INDEX idx_htmlpage2entity_explicitalias ON `HTMLPage2Entity` (`ExplicitAlias`);

-- PostgreSql
SELECT COUNT(*) FROM pg_class JOIN pg_catalog.pg_namespace n ON n.oid = pg_class.relnamespace WHERE relname = 'html_page2_entity' AND relkind = 'r' AND nspname = 'public'
CREATE TABLE "html_page2_entity" 
(
  "id" BIGINT PRIMARY KEY, 
  "user_i_d" INTEGER NOT NULL, 
  "html_url2" INTEGER NOT NULL, 
  "sh_a256_hash" INTEGER NOT NULL UNIQUE, 
  "address2_line1" INTEGER NOT NULL, 
  "url" INTEGER NOT NULL, 
  "ab_test" INTEGER NOT NULL, 
  "is3_d_model" INTEGER NOT NULL, 
  "under__score" INTEGER NOT NULL, 
  "lower_start" INTEGER NOT NULL, 
  "order" INTEGER NOT NULL, 
  "column_name_long_enough_to_exceed_the_identifier_limit_of_postgre_sql_and_my_sql" INTEGER NOT NULL, 
  "ExplicitAlias" INTEGER NOT NULL 
);
CREATE INDEX idx_htmlpage2entity_userid ON "html_page2_entity" ("user_i_d");
CREATE UNIQUE INDEX uidx_htmlpage2entity_htmlurl2 ON "html_page2_entity" ("html_url2");
CREATE INDEX idx_htmlpage2entity_columnnamelongenoughtoexceedtheidentifierlimitofpostgresqlandmysql ON "html_page2_entity" ("column_name_long_enough_to_exceed_the_identifier_limit_of_postgre_sql_and_my_sql");
CREATE INDEX idx_htmlpage2entity_explicitalias ON "html_page2_entity" ("ExplicitAlias");

-- SqlServer
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'HTMLPage2Entity' AND TABLE_SCHEMA <> 'Security'
CREATE TABLE "HTMLPage2Entity" 
(
  "Id" BIGINT PRIMARY KEY, 
  "UserID" INTEGER NOT NULL, 
  "HTMLUrl2" INTEGER NOT NULL, 
  "SHA256Hash" INTEGER NOT NULL UNIQUE, 
  "Address2Line1" INTEGER NOT NULL, 
  "URL" INTEGER NOT NULL, 
  "ABTest" INTEGER NOT NULL, 
  "Is3DModel" INTEGER NOT NULL, 
  "Under_Score" INTEGER NOT NULL, 
  "lowerStart" INTEGER NOT NULL, 
  "Order" INTEGER NOT NULL, 
  "ColumnNameLongEnoughToExceedTheIdentifierLimitOfPostgreSqlAndMySql" INTEGER NOT NULL, 
  "ExplicitAlias" INTEGER NOT NULL 
);
CREATE INDEX idx_htmlpage2entity_userid ON "HTMLPage2Entity" ("UserID");
CREATE UNIQUE INDEX uidx_htmlpage2entity_htmlurl2 ON "HTMLPage2Entity" ("HTMLUrl2");
CREATE INDEX idx_htmlpage2entity_columnnamelongenoughtoexceedtheidentifierlimitofpostgresqlandmysql ON "HTMLPage2Entity" ("ColumnNameLongEnoughToExceedTheIdentifierLimitOfPostgreSqlAndMySql");
CREATE INDEX idx_htmlpage2entity_explicitalias ON "HTMLPage2Entity" ("ExplicitAlias");
