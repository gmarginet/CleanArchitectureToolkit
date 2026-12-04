# Test the running demo

Part of the `cat-internal-run-apphost` skill. Read it when you test the demo, not only start it. What the demo does is in the demo readme.

## Data
The owner does not care about the data in the demo databases. Change, create and cancel orders, prices, books and counters as a test needs. Nothing has to be restored.

## Without a UI
- After the start, wait until `GET localhost:5100/catalog/books` answers 200. It takes about 2 to 3 minutes.
- Get a token with the password grant of the client `cat-demo-cli` at `localhost:8180/realms/cat-demo/protocol/openid-connect/token`, such as alice with password alice. Then call `localhost:5100/...`.
- `GET /catalog/books` returns a plain array.
- `POST /orders` takes `{"lines":[{"bookId":"...","quantity":1}]}` and answers 202 Pending.
- The seed book "1984" has no stock (`DEM-INV-1000`), so use "A Brief History of Time".
- Orders listens on port 5102 and has the development endpoints.
- `Payment:Outage=true` in the AppHost configuration makes the payment fail, so redelivery and the payment timeout can be tested.

## Keycloak
A change in the realm file only loads on a fresh import. Check that a new client exists during a live test.

## Dashboard
`http://localhost:15101/consolelogs/resource/inventory` works in Playwright. Playwright may only write files inside the repository, so give snapshot files a path under `.playwright-mcp`. Delete that folder afterwards.

## Databases
- Read them with `docker exec` on the SQL container. `docker ps` shows it as `sql-...`.
- In Git Bash set `MSYS_NO_PATHCONV=1`.
- Use `/opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -d <db>`.
- Get the password with `docker exec <container> printenv MSSQL_SA_PASSWORD`. Pass it as `SQLCMDPASSWORD` and never print it.
- The same password and the mapped port work for `Scaffold-InventoryModel.ps1`.

## Modules
The demo uses the modules by project reference, so a module change needs no push or package.
