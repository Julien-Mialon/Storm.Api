-- Sqlite
-- x => x.NullableInt == null
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is null)
-- x => x.NullableInt != null
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is not null)
-- x => x.NullableInt == missingNumber
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is null)
-- x => x.NullableInt != missingNumber
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is not null)
-- x => x.NullableText == missingText
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableText" is null)
-- x => x.NullableText != missingText
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableText" is not null)
-- x => x.NullableInt.HasValue
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is not null)
-- x => !x.NullableInt.HasValue
SELECT "Id" 
FROM "EveryType"
WHERE NOT (("NullableInt" is not null))
-- x => string.IsNullOrEmpty(x.NullableText)
-- NotSupportedException: Specified method is not supported.

-- MySql
-- x => x.NullableInt == null
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableInt` is null)
-- x => x.NullableInt != null
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableInt` is not null)
-- x => x.NullableInt == missingNumber
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableInt` is null)
-- x => x.NullableInt != missingNumber
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableInt` is not null)
-- x => x.NullableText == missingText
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableText` is null)
-- x => x.NullableText != missingText
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableText` is not null)
-- x => x.NullableInt.HasValue
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableInt` is not null)
-- x => !x.NullableInt.HasValue
SELECT `Id` 
FROM `EveryType`
WHERE NOT ((`NullableInt` is not null))
-- x => string.IsNullOrEmpty(x.NullableText)
-- NotSupportedException: Specified method is not supported.

-- PostgreSql
-- x => x.NullableInt == null
SELECT "id" 
FROM "every_type"
WHERE ("nullable_int" is null)
-- x => x.NullableInt != null
SELECT "id" 
FROM "every_type"
WHERE ("nullable_int" is not null)
-- x => x.NullableInt == missingNumber
SELECT "id" 
FROM "every_type"
WHERE ("nullable_int" is null)
-- x => x.NullableInt != missingNumber
SELECT "id" 
FROM "every_type"
WHERE ("nullable_int" is not null)
-- x => x.NullableText == missingText
SELECT "id" 
FROM "every_type"
WHERE ("nullable_text" is null)
-- x => x.NullableText != missingText
SELECT "id" 
FROM "every_type"
WHERE ("nullable_text" is not null)
-- x => x.NullableInt.HasValue
SELECT "id" 
FROM "every_type"
WHERE ("nullable_int" is not null)
-- x => !x.NullableInt.HasValue
SELECT "id" 
FROM "every_type"
WHERE NOT (("nullable_int" is not null))
-- x => string.IsNullOrEmpty(x.NullableText)
-- NotSupportedException: Specified method is not supported.

-- SqlServer
-- x => x.NullableInt == null
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is null)
-- x => x.NullableInt != null
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is not null)
-- x => x.NullableInt == missingNumber
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is null)
-- x => x.NullableInt != missingNumber
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is not null)
-- x => x.NullableText == missingText
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableText" is null)
-- x => x.NullableText != missingText
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableText" is not null)
-- x => x.NullableInt.HasValue
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" is not null)
-- x => !x.NullableInt.HasValue
SELECT "Id" 
FROM "EveryType"
WHERE NOT (("NullableInt" is not null))
-- x => string.IsNullOrEmpty(x.NullableText)
-- NotSupportedException: Specified method is not supported.
