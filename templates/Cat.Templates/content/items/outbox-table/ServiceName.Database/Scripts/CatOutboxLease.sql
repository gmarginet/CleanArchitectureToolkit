-- The lease of the outbox sender (Cat.Outbox.EFCore). Only the instance that holds the lease sends, so several instances never send the same row.
-- It must match the model of AddCatOutbox(). Neither EF Core nor a build compares the two, so follow it by hand.
CREATE TABLE IF NOT EXISTS "CatOutboxLease"
(
    "Name"      varchar(100)             NOT NULL CONSTRAINT "PK_CatOutboxLease" PRIMARY KEY,
    "Holder"    varchar(200)             NOT NULL,
    "ExpiresAt" timestamp with time zone NOT NULL
);
