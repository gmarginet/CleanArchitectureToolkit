-- The position table of the change data capture reader (Cat.Sql.Cdc). It holds one row per capture instance:
-- the last change that was sent, and which instance owns the table. All times are UTC.
-- The reader creates it when it is missing, so this file only lets the deploy know it and lets the service run without the right to create a schema.
-- It must match the table that Cat.Sql.Cdc creates. Nothing compares the two, so follow it by hand.
-- With another CatSqlCdc:Schema, change the name catcdc in both statements.
CREATE SCHEMA catcdc;
GO

CREATE TABLE catcdc.[Position]
(
    CaptureInstance   nvarchar(128) NOT NULL CONSTRAINT PK_Position PRIMARY KEY,
    LastLsn           binary(10)    NULL,
    LastSequenceValue binary(10)    NULL,
    ClaimedBy         nvarchar(200) NULL,
    ClaimedUntil      datetime2     NULL,
    UpdatedAt         datetime2     NOT NULL
);
