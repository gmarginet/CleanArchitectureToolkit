-- The table of the inbox (Cat.Inbox.EFCore). It remembers the messages that are handled, so a message that arrives twice runs once.
-- A copy claims its row before the work, so ClaimedBy and ClaimExpiresAt hold the claim while the work runs.
-- It must match the model of AddCatInbox(). Neither EF Core nor a build compares the two, so follow it by hand.
CREATE TABLE IF NOT EXISTS "CatInbox"
(
    "MessageId"      varchar(128)             NOT NULL CONSTRAINT "PK_CatInbox" PRIMARY KEY,
    "MessageType"    varchar(260)             NOT NULL,
    "HandledAt"      timestamp with time zone NOT NULL,
    "ClaimedBy"      varchar(64)              NULL,
    "ClaimExpiresAt" timestamp with time zone NULL
);

CREATE INDEX IF NOT EXISTS "IX_CatInbox_HandledAt" ON "CatInbox" ("HandledAt");
