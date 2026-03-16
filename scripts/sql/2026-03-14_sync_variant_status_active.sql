/*
  One-time data sync for ProductVariant status.

  Goal:
  - Align existing data with backend enum mapping:
      VariantStatus.Active   = 0
      VariantStatus.Inactive = 1
  - Convert "used" variants currently marked as inactive (status = 1)
    to active (status = 0).

  "Used" criteria in this script:
  - Variant belongs to an active, non-deleted product.
  - Variant has at least one price row OR quantity > 0.

  Notes:
  - SQL Server syntax.
  - Creates a backup table for rollback.
  - Safe to run once. It stops if backup table already exists.
*/

SET XACT_ABORT ON;

BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.ProductVariantStatusBackup_20260314', N'U') IS NOT NULL
BEGIN
    RAISERROR('Backup table dbo.ProductVariantStatusBackup_20260314 already exists. Stop to avoid duplicate sync.', 16, 1);
    ROLLBACK TRANSACTION;
    RETURN;
END;

SELECT
    v.Id AS VariantId,
    v.ProductId,
    v.Status AS OldStatus,
    CAST(0 AS int) AS NewStatus,
    SYSUTCDATETIME() AS BackedUpAtUtc
INTO dbo.ProductVariantStatusBackup_20260314
FROM dbo.ProductVariant v
INNER JOIN dbo.Product p ON p.ProductID = v.ProductId
WHERE
    v.Status = 1
    AND p.Status = 1
    AND ISNULL(p.IsDeleted, 0) = 0
    AND (
        v.Quantity > 0
        OR EXISTS (SELECT 1 FROM dbo.VariantPrice vp WHERE vp.VariantId = v.Id)
    );

SELECT COUNT(*) AS CandidatesToUpdate
FROM dbo.ProductVariantStatusBackup_20260314;

UPDATE v
SET v.Status = b.NewStatus
FROM dbo.ProductVariant v
INNER JOIN dbo.ProductVariantStatusBackup_20260314 b ON b.VariantId = v.Id;

SELECT @@ROWCOUNT AS UpdatedRows;

SELECT
    v.Id AS VariantId,
    v.ProductId,
    v.Status AS CurrentStatus
FROM dbo.ProductVariant v
INNER JOIN dbo.ProductVariantStatusBackup_20260314 b ON b.VariantId = v.Id
ORDER BY v.ProductId, v.Id;

COMMIT TRANSACTION;

/*
  Rollback (run separately if needed):

  BEGIN TRANSACTION;

  UPDATE v
  SET v.Status = b.OldStatus
  FROM dbo.ProductVariant v
  INNER JOIN dbo.ProductVariantStatusBackup_20260314 b ON b.VariantId = v.Id;

  SELECT @@ROWCOUNT AS RestoredRows;
  COMMIT TRANSACTION;
*/
