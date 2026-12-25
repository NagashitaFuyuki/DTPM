/* Fuyuki order fulfillment extension - safe to run after DTPM_SQLServer final.sql */
USE DTPM;
GO
IF COL_LENGTH('dbo.DON', 'DiaChiGiaoHang') IS NULL
BEGIN
    ALTER TABLE dbo.DON ADD DiaChiGiaoHang nvarchar(500) NULL;
END;
GO
IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DON_TT' AND parent_object_id = OBJECT_ID('dbo.DON'))
BEGIN
    ALTER TABLE dbo.DON DROP CONSTRAINT CK_DON_TT;
END;
GO
ALTER TABLE dbo.DON ADD CONSTRAINT CK_DON_TT
CHECK (LEN(LTRIM(RTRIM(Trang_thai))) > 0);
GO
