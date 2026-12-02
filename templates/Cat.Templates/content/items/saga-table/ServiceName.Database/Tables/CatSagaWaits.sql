-- The waits of the sagas (Cat.Sagas.EFCore). One row is one wait, with the instance that opened it. An answer carries the id of its wait,
-- so the store finds the instance through this table. A row stays until its instance is deleted, and the foreign key deletes it with the instance.
-- It must match the model of AddCatSagas(). Neither this build nor EF Core compares the two, so follow it by hand.
CREATE TABLE dbo.CatSagaWaits
(
    WaitId     uniqueidentifier NOT NULL CONSTRAINT PK_CatSagaWaits PRIMARY KEY,
    InstanceId uniqueidentifier NOT NULL CONSTRAINT FK_CatSagaWaits_CatSagas_InstanceId REFERENCES dbo.CatSagas (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_CatSagaWaits_InstanceId ON dbo.CatSagaWaits (InstanceId);
