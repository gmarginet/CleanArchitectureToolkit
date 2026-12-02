-- The waits of the sagas (Cat.Sagas.EFCore). One row is one wait, with the instance that opened it. An answer carries the id of its wait,
-- so the store finds the instance through this table. A row stays until its instance is deleted, and the foreign key deletes it with the instance.
-- Run it after CatSagas.sql, because the foreign key points at that table.
-- It must match the model of AddCatSagas(). Neither EF Core nor a build compares the two, so follow it by hand.
CREATE TABLE IF NOT EXISTS "CatSagaWaits"
(
    "WaitId"     uuid NOT NULL CONSTRAINT "PK_CatSagaWaits" PRIMARY KEY,
    "InstanceId" uuid NOT NULL CONSTRAINT "FK_CatSagaWaits_CatSagas_InstanceId" REFERENCES "CatSagas" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_CatSagaWaits_InstanceId" ON "CatSagaWaits" ("InstanceId");
