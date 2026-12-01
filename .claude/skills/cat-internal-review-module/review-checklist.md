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

## Several instances and concurrency
- What happens when two instances of the service run the same background work?
- Is there a race between reading an item and marking it, so two workers take the same item?
- Does the module promise "exactly once", "at least once" or "in order"? Is that promise true under a crash, a retry and two instances?
- Can a developer's handler run twice for the same item, and does the readme say so?

## Time
- Does the code use `TimeProvider` or the database clock where it compares times across instances?
- Are times `DateTimeOffset` in UTC?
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

## Observability
- Does a log of a failure name the item, such as its id, so a developer can find it?
- Is the log level right? A repeated try is a warning, a final failure is an error.
- Is there a metric or a trace a developer can alert on? Does the readme name it?
- Is a secret, a token or the data of a user written to a log?

## Security
- Is a token or a key checked before the module trusts what it says? Can a call get through with no token, an expired one, or one for another audience?
- Does every endpoint or handler that needs a role or a permission check it, also the admin and support endpoints?
- Can one user read or change the data of another user, or of another tenant, such as through an id in the route or a cache key without the user?
- Does the module trust a claim, a user id or a tenant from a header or a message that a caller can set?
- Does a worker or a background job run with a user it should not have, or with no user where one is needed?
- Can input reach raw SQL, a file path or a URL without a check?

## Configuration
- Is an option validated at startup? Does a validation rule block a setup that works? Is a value that breaks the module, such as zero, let through?
- Are the defaults safe for a developer who sets nothing?
- What does a developer get after an upgrade, with the settings they had before?

## Public API and the toolkit rules
- Can a developer implement the abstraction with their own class? Does the XML doc of each member say what it must do, also for the failure cases?
- Does a change break a developer's own implementation, and does the readme say how to upgrade?
- Does an `Abstractions` project hold only abstractions, and does the core of a service only need those?
- Does the module force another module on the developer, or depend on Aspire or the demo `ServiceDefaults`?
- Does each project target `netstandard2.0` when it can, or `net10.0;net11.0` when it needs more?

## Database
- Does SQL Server code have a PostgreSQL counterpart with the same API? When not, does the readme say why?
- Does every store have an integration test on a real database in `integrationtests/`, for each database?
- Do the tables of the templates in `templates/`, code first and database first, match the model of the module?
- Does a PostgreSQL script in `templates/` upgrade an existing database by itself?
- Is raw SQL built from input without parameters?

## Tests
- Do the unit tests cover the failure paths, not only the happy path?
- Do the integration tests cover each database the module supports?
- Is there a test for the behavior the readme promises, such as the order or the retry?

## Documents and developer skills
- Does every code example in the module readme compile against the current API?
- Does the readme state the guarantees and the limits, such as the order, the retries and what happens on failure?
- Do the XML docs match what the code does?
- Do the developer skills in `claudeskills/skills/` use names and steps that exist today, and do they set up the cleanup and the alerts?
- Does the database first path, through a template, give the same result as the code first path?

## Lessons
Where a class came from, so the owner can see why it is here.
- Failure handling, one bad item blocks the rest: issue #3, the outbox stopped at the first message that failed.
- Several instances: issue #3, two instances of a service sent the same outbox rows.
- Failure handling, an item accepted but never saved: the first review of `Cat.Outbox` on 2026-12-01, a message sent after the last `SaveChanges` of its scope was dropped.
- Growth and resources, a fixed top speed: the first review of `Cat.Outbox` on 2026-12-01, the sender waited `PollInterval` after every batch, also a full one.
- Security: the owner asked for it on 2026-12-01, before the reviews of `Cat.Users` and `Cat.Api.Gateway`. The checklist only asked about secrets in logs.
- Configuration, a validation rule that blocks a working setup: the outbox options on 2026-12-01, a poll interval longer than the default retry delay stopped the service from starting.
