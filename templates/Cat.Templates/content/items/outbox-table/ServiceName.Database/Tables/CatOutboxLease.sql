-- The lease of the outbox sender (Cat.Outbox.EFCore). Only the instance that holds the lease sends, so in normal work several instances do not send the same row.
-- After a crash a row can still go twice, so the receiver uses an inbox.
-- It must match the model of AddCatOutbox(). Neither this build nor EF Core compares the two, so follow it by hand.
CREATE TABLE dbo.CatOutboxLease
(
    Name      nvarchar(100)  NOT NULL CONSTRAINT PK_CatOutboxLease PRIMARY KEY,
    Holder    nvarchar(200)  NOT NULL,
    ExpiresAt datetimeoffset NOT NULL
);
