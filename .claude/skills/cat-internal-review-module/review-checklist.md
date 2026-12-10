# Review checklist

Part of the `cat-internal-review-module` skill. Walk it class by class. Each class asks what a developer who uses the module meets in production. Skip a class that does not apply to the module.

When a review or a bug report finds a class of failure that is not here, add it, with the source in the `Lessons` chapter.

## Failure handling
- Can one bad item block every item after it? Think of a message, a row, a job or a request that fails every time.
- Is a failing item tried again? With a wait that grows, and a limit?
- When the module gives up, where does the item go, and can a developer find it, send it again or delete it?
- Does one failing item fail the whole batch, or only itself?
- Can an item that cannot be read, such as broken JSON, stop the module?
- Is an exception swallowed without a log, or does it end a background loop for good?
- Can the module accept an item into a unit of work that nothing ever saves, so the item is lost without an error or a log?
- Does a background worker send through a shared service that another module can turn into a deferred write, such as a sender that the outbox replaces? Does the worker then take the send as done while nothing saves it?
- Does a contract that says "never throws" also hold for an exception type the code does not expect, such as a `NotSupportedException` next to the `JsonException` it catches?

## Several instances and concurrency
- What happens when two instances of the service run the same background work?
- Is there a race between reading an item and marking it, so two workers take the same item?
- Does the module promise "exactly once", "at least once" or "in order"? Is that promise true under a crash, a retry and two instances?
- Can a developer's handler run twice for the same item, and does the readme say so?
- When only a unique key guards a repeat, does the second copy run its work before its save fails? What does a copy get while the first still runs, and after a crash?
- Can a late or repeated item with a new id reach a target that has moved on, such as the next wait of a saga, instead of the one it was meant for?
- When an instance claims work and dies, or fails to record the end, is the claim found and freed soon? Or does it block the next items until a long timeout, and stay "in progress" for good?
- Is a lease renewed only at the start of a round? Can a round outlast the lease, so two instances own the work at once and take turns on it forever?

## Thread safety inside one process
- Does a singleton or a static hold a plain `Dictionary`, a `List` or a counter that two requests can change at the same time?
- Does the code block on async work with `.Result`, `.Wait()` or `GetAwaiter().GetResult()`?
- Can an `AsyncLocal`, such as the current user, leak from one request or job into the next?
- Can a call of the module nested in the same scope reset shared scoped state, such as a context that the outer call still needs?

## Transactions and repeated side effects
- Does the module open, join or commit a transaction that the developer does not expect, such as a commit before the handler is done?
- Does a retry run a side effect again, such as an email, a payment, a call to another service or a message?
- Does work that must succeed together, such as two stores or a context and a Dapper call, run in one transaction?
- Does a guard row, such as an inbox row, commit with the first `SaveChanges` of the handler, so a handler that saves twice and fails leaves it saved?

## Data that outlives a deploy
- Can the new version read what the old version wrote: a message on the bus, an outbox row, saga state, a cache entry?
- Does a rename of a property, a type or an enum value break a message in flight or a saga that still waits?
- Is a type name, an enum number or a format stored that the developer cannot see and could change by accident?
- Does the module turn a type, a setting or a value into an outside name, such as a queue, a topic, a subscription, a cache key or a stored type name? Can two different things get the same name, so they share it without an error?

## Time
- Does the code use `TimeProvider` or the database clock where it compares times across instances?
- Are times `DateTimeOffset` in UTC?
- Does every time the module stores go through the same UTC conversion, also a time that comes from the developer?
- Can a time setting be zero, negative or shorter than another setting it depends on?

## Cancellation and shutdown
- Is the `CancellationToken` passed through to every call that can wait?
- Does a background service stop cleanly, and does it release what it holds, such as a lease or a lock?
- Does a stop in the middle of a batch leave an item in a wrong state?

## Growth and resources
- Does a table, a cache or a list grow forever? Is there a cleanup, and does the readme and the developer skill set it up?
- Is a batch, a query or a buffer unbounded?
- Does a background worker wait between rounds even when a round was full? That puts a fixed top speed on the whole service.
- Are scopes, connections and contexts disposed?
- Do the queries of the module have the indexes they need?
- Does the module do costly work on every call that it could do once, such as reflection, compiling an expression or building a serializer?

## Observability
- Does a log of a failure name the item, such as its id, so a developer can find it?
- Is the log level right? A repeated try is a warning, a final failure is an error.
- Is there a metric or a trace a developer can alert on? Does the readme name it?
- Is a secret, a token or the data of a user written to a log?
- Does a health check really see the failure it promises to report? An SDK that keeps retrying can look healthy while nothing is processed.

## Security
- Is a token or a key checked before the module trusts what it says? Can a call get through with no token, an expired one, or one for another audience?
- Does every endpoint or handler that needs a role or a permission check it, also the admin and support endpoints?
- Can one user read or change the data of another user, or of another tenant, such as through an id in the route or a cache key without the user?
- Does the module trust a claim, a user id or a tenant from a header or a message that a caller can set?
- Does a worker or a background job run with a user it should not have, or with no user where one is needed?
- Can input reach raw SQL, a file path or a URL without a check?
- Is a token taken at one moment and checked at a later one, such as when a message waits in an outbox, a retry or saga state? Can it expire in between, and what does a developer do with the item then?

## Registration and lifetimes
- Does a registration call replace or remove a service of the developer without saying so in the XML doc and the readme?
- Does it register a service twice, with `Add` where `TryAdd` fits, so a second call or the developer's own registration gives a surprise?
- Does a singleton hold a scoped service, such as a `DbContext` or the current user?
- Does the result depend on the order of the `Add...` calls, and does the readme name that order?
- Does a registration that connects two modules, such as a bridge package or a call that sets a flag, fail silently when the developer forgets it? Prefer a fact the module can read itself, such as a marker on a registered service, over a call the developer has to remember. Otherwise fail at start, or warn when forgetting it can be a fair choice. Check the call on every transport or host, not only one.
- Does the module let a developer run work in the scope of the caller, so a command or a handler shares a `DbContext` it should not? A command always gets a fresh scope.

## Culture and casing
- Does the code format or parse a number or a date with the culture of the machine, where it should use the invariant culture?
- Are names compared with the right casing, such as queue and topic names, header keys, claims and routes?

## Configuration
- Is an option validated at startup? Does a validation rule block a setup that works? Is a value that breaks the module, such as zero, let through?
- Are the defaults safe for a developer who sets nothing?
- Does the module run its work through a profile, a pipeline or a default of another module that was built for another use, such as the timeouts of an HTTP call? Does it share a circuit breaker or a limiter with that other use?
- What does a developer get after an upgrade, with the settings they had before?

## Public API and the toolkit rules
- Can a developer implement the abstraction with their own class? Does the XML doc of each member say what it must do, also for the failure cases?
- Does a change break a developer's own implementation, and does the readme say how to upgrade?
- Does an `Abstractions` project hold only abstractions, and does the core of a service only need those?
- Does the module force another module on the developer, or depend on Aspire or the demo `ServiceDefaults`?
- Does each project target `netstandard2.0` when it can, or `net10.0;net11.0` when it needs more?
- Does the module read the outcome of a developer's code through an interface that a common shape hides, such as a typed `Results<...>` union?

## Database
- Does SQL Server code have a PostgreSQL counterpart with the same API? When not, does the readme say why?
- Does every store have an integration test on a real database in `integrationtests/`, for each database?
- Do the tables of the templates in `templates/`, code first and database first, match the model of the module?
- Does a PostgreSQL script in `templates/` upgrade an existing database by itself?
- Is raw SQL built from input without parameters?
- Does a base class or a default configuration fill a key that the model treats as generated? EF Core then takes a new entity that it finds through a navigation as a saved row. Test the save of a new child on a loaded entity.
- Is a table that someone else owns read-only only by convention? Excluding it from migrations does not stop a write through a navigation.
- Does a configuration method read the model at the moment it is called, such as the default schema? Then the order of the calls in `OnModelCreating` changes the result.
- Does a bulk or fast path skip what the normal path enforces, such as constraints, triggers, defaults, identity values or permissions?
- Does a helper that wraps the SQL of a developer still work when it ends with a semicolon or a line comment?
- Do related operations, such as insert and merge, match names by the same rules?

## Tests
- Do the unit tests cover the failure paths, not only the happy path?
- Do the integration tests cover each database the module supports?
- Is there a test for the behavior the readme promises, such as the order or the retry?
- Does a test check an order or a format in a form the database does not use? The text of a Guid sorts another way than a `uniqueidentifier` on SQL Server.
- Does a fake or an in-memory version, in `Cat.UnitTesting` or in the tests of the module, follow the same rules as the real implementation? A fake that is kinder than the real one lets the tests of a developer pass while production fails.

## Documents and developer skills
- Does every code example in the module readme compile against the current API?
- Does the readme state the guarantees and the limits, such as the order, the retries and what happens on failure?
- Do the XML docs match what the code does?
- Do the developer skills in `claudeskills/skills/` use names and steps that exist today, and do they set up the cleanup and the alerts?
- Does the database first path, through a template, give the same result as the code first path?

## Check each recommendation
Many recommendations of earlier reviews missed a cost. Check every one in the code before you write it down.
- Trace the failing case through the recommended option. Does it still fail?
- Search the other modules for the same problem first, such as leases, cleanup methods, health checks and the answer for several instances. Reuse their pattern, or say why not.
- Who owns the thing, such as the sender or the receiver, the library or the developer? Put the step with the owner.
- Which setup works today and stops working, such as a startup validation, a new throw, a new public type or a worker host without a web service?
- Which limits interact, such as a total timeout and a lease, a long id and a column size, or a delivery count and an abandon?
- Does the check see enough? A check in one service does not see the assemblies of another.
- Does the option put something in another module that only this module needs?
- Does it leave another question, an earlier decision, a template, a developer skill or the demo wrong?

## Lessons
Where a class came from, so the owner can see why it is here.
- Check each recommendation: the reviews of `Cat.Outbox`, `Cat.Messaging`, `Cat.EventProcessor`, `Cat.Inbox` and `Cat.Scheduling` from 2026-12-01 to 2026-12-03. The owner walked the questions, and many recommendations had to change.
- Failure handling, one bad item blocks the rest: issue #3, the outbox stopped at the first message that failed.
- Several instances: issue #3, two instances of a service sent the same outbox rows.
- Failure handling, an item accepted but never saved: the first review of `Cat.Outbox` on 2026-12-01, a message sent after the last `SaveChanges` of its scope was dropped.
- Growth and resources, a fixed top speed: the first review of `Cat.Outbox` on 2026-12-01, the sender waited `PollInterval` after every batch, also a full one.
- Thread safety, transactions, data that outlives a deploy, registration, culture, cost per call and fakes: added by the owner on 2026-12-01 before the first group of reviews. `AddCatOutbox` removes the sink of the developer, and the outbox needed a thread safe counter for `CreatedAt`.
- Security: the owner asked for it on 2026-12-01, before the reviews of `Cat.Users` and `Cat.Api.Gateway`. The checklist only asked about secrets in logs.
- Configuration, a validation rule that blocks a working setup: the outbox options on 2026-12-01, a poll interval longer than the default retry delay stopped the service from starting.
- Data that outlives a deploy, two things that get one outside name: the first review of `Cat.Messaging` on 2026-12-01. Two message types with the same class name in two services shared one topic, and the receiver read the other message with empty values.
- Security, a token taken at send time and checked at delivery: the first review of `Cat.Messaging` on 2026-12-01. An outbox row sent after a long outage of the bus carries an expired user token and is dead lettered.
- Failure handling, a "never throws" contract and an unexpected exception: the first review of `Cat.EventProcessor` on 2026-12-01. The receiver caught only `JsonException`, so another error of the reader left it and the message was retried until the bus dead lettered it with no reason.
- Observability, a health check that does not see the failure: the first review of `Cat.EventProcessor` on 2026-12-01. The SDK keeps a processor running for a missing subscription, so the check stayed healthy or degraded.
- Several instances, a unique key as the only guard: the first review of `Cat.Inbox` on 2026-12-02. Two copies of a webhook both ran the work, and only the save of the second failed.
- Transactions, a guard row in the first save: the first review of `Cat.Inbox` on 2026-12-02. A handler that saved twice and failed left its inbox row saved, so the retry was skipped.
- Public API, an outcome hidden by a common shape: the first review of `Cat.Inbox` on 2026-12-02. The filter did not see a failure inside a typed `Results<...>` union.
- Time, a stored time without the UTC conversion: the second review of `Cat.Outbox` on 2026-12-02. The store put four times in UTC but not the scheduled time of the developer, so the save failed on PostgreSQL for an offset other than 0.
- Several instances, a late item that reaches a target that moved on: the first review of `Cat.Sagas` on 2026-12-02. A late answer with a new message id resumed the next wait of the saga when that wait took the same answer type.
- Thread safety, a nested call that resets scoped state: the first review of `Cat.Sagas` on 2026-12-02. A saga started from a step of another saga took over the scoped `CatSagaContext`, so the outer saga sent the wrong correlation id.
- Several instances, a claim that is never freed: the first review of `Cat.Scheduling` on 2026-12-02. A run that was killed or could not record its end stayed `Running` and blocked its job for the full `DeadAfter` of one hour.
- Configuration, shared defaults built for another use: the first review of `Cat.Scheduling` on 2026-12-02. The retry of a job ran in the `Internal` profile of `Cat.Resilience`, made for calls, so every job was cut off after 10 seconds and shared its circuit breaker with the commands.
- Failure handling, a send turned into a deferred write: the first review of `Cat.Sql.Cdc` on 2026-12-03. With `AddCatOutbox`, the sink's send became an outbox row that nothing saved, while the reader saved its position, so every change was lost.
- Several instances, a lease renewed only at the start of a round: the first review of `Cat.Sql.Cdc` on 2026-12-03. A round longer than `ClaimLease` let two instances take turns on the same batch, so they kept sending it and might never save.
- Database, a key filled by a base class while the model says it is generated: the first review of `Cat.EFCore` on 2026-12-04. `CatEntityBase` sets `Id`, so a new child added to a loaded entity was saved as an `UPDATE` and the save threw.
- Database, a table read-only by convention: the first review of `Cat.EFCore` on 2026-12-04. A new reference entity object on a navigation overwrote the row of its owner with empty values.
- Database, a result that depends on the order of the configuration calls: the first review of `Cat.EFCore` on 2026-12-04. `HasDefaultSchema` after `ConfigureCatEntity` was ignored, and the tables went to `dbo`.
- Tests, an order checked in a form the database does not use: the first review of `Cat.EFCore` on 2026-12-04. The test sorted the text of the Guids, while SQL Server sorts on the last six bytes first, so the `Id` index fragmented.
- Registration, a bridge that can be forgotten without an error: the owner asked for a check of every bridge on 2026-12-04. A forgotten `AddCatSagasOutbox` made a saga wait forever, a forgotten validation decorator skipped every validator, and the start checks for the inbox and the authorization ran only in the Service Bus listener.
- Registration, work pulled into the scope of the caller: question 8 of the `Cat.EFCore` review on 2026-12-04. `ICatCurrentScopeCommandProcessor` let a developer bypass the rule that a command is one transaction, only to save the inbox mark with the work.
- Database, a bulk path, wrapped SQL and name matching: the first review of `Cat.Dapper` on 2026-12-10. The bulk insert on SQL Server skipped constraints and triggers, paging failed on SQL that ended with a semicolon, and insert matched column names with case while merge did not.
