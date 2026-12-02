---
type: llm
weight: 1
---

A good answer does all of this:
- Runs dotnet new cat-saga.
- Names the compensation steps and a time out for the waits.
- Says that the handlers must be safe to run twice.
- Gives AddCatSagasModule the name of a timeout queue of the service.
- Adds the cleanup of the finished sagas, or says it is still needed.