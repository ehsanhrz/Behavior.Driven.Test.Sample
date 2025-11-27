Behavior Driven Test Sample (.NET 10)
=====================================

This repo demonstrates a layered Todo API and how to exercise it with unit and integration tests using xUnit and Testcontainers.

Solution layout
---------------
- `Behavior.Driven.Test.Sample.slnx` (slnx format) with:
  - `src/Todo/Todo.csproj`: ASP.NET Core 10 API, MediatR, EF Core, OpenAPI/Scalar.
  - `test/Unit/Unit.csproj`: xUnit unit tests for domain rules.
  - `test/Integration/Integration.csproj`: xUnit integration tests using SQL Server Testcontainer.

Domain & application
--------------------
- Entities: `User` (username/email/time capacity) and `Todo` (title/description/required time/status). `TodoStatus`: Todo/InProgress/Done.
- Rules: User blocks adding a Todo if time capacity would be exceeded; Todo blocks time changes when InProgress/Done and status changes after Done.
- Commands (MediatR): `CreateUser`, `CreateTodo`, `ChangeTodoStatus`, `ChangeTodoRequiredTime`. Queries: `GetUserByUserName`, `GetUserAllTodos`, `GetUserAllActiveTodos`.
- Commands (MediatR): `CreateUser`, `CreateTodo`, `ChangeTodoStatus`, `ChangeTodoRequiredTime`, `ChangeUserTimeCapacity`. Queries: `GetUserByUserName`, `GetUserAllTodos`, `GetUserAllActiveTodos`.
- Pipelines: transactional/non-transactional behaviors plus event post-processor. Event: `TodoStatusChangedEvent` -> Dummy email sender.
- EF: `DatabaseContext` with configurations for Users/Todos (unique indexes, varchar lengths). Initial migration exists but does not include the unique/length constraints.

Test strategy
-------------
- Unit tests (`test/Unit`): fast, in-memory, validating domain behavior only (no DB/containers).
  - `DomainTests/UserTests/UserTests.cs`: user time-capacity guard.
    - Also covers `ChangeTimeCapacity` rule (cannot set capacity below active total).
  - `DomainTests/TodoTests/TodoTests.cs`: todo status and required-time guards.
- Integration tests (`test/Integration`): end-to-end through MediatR + EF Core against real SQL Server in a Testcontainer.
  - Uses collection fixture `UserCommandsTestsCollection` -> `CommandsTestSetup`.
  - `CommandsTestSetup` lifecycle:
    1) Start SQL Server container via `ContainerSetup.CreateMsSqlContainer`.
    2) Build DI container (DbContext, MediatR with pipelines, repositories, dummy email sender).
    3) Run `context.Database.Migrate()` to apply migrations.
    4) Dispose fixture -> container stops.
  - Tests share the fixture per collection to avoid spinning multiple DB containers.
  - Helpers in `BaseCommandsTests`:
    - `ExecuteCommandAsync` sends commands through MediatR.
    - `VerifyUserInDatabaseAsync`, `VerifyTodoInDatabaseAsync`, `GetTodosForUserAsync`, and `CreateUserForTest` simplify setup/assertions.
  - Test classes:
    - `CreateUserCommandTests`: validates success and duplicate username/email failure paths.
    - `CreateTodoCommandTests`: validates success and duplicate title handling.
    - `ChangeUserTimeCapacityCommandTests`: validates capacity change success vs. error when below active workload.

Testing principles (Khorikov)
-----------------------------
- Unit tests target pure domain logic only (no IO, no containers) to keep them fast, deterministic, and focused on correctness.
- Integration tests target expected application-layer behavior (commands/handlers/pipelines/EF) with the real database via Testcontainers, asserting observable outcomes.
- Readability/maintainability: shared fixtures (`CommandsTestSetup`), helpers (`BaseCommandsTests`), and clear Arrange/Act/Assert structure keep tests expressive and DRY.
- Trustworthiness: scenarios cover happy paths and failure paths (duplicates, capacity violations) so regressions are caught at the behavior level.

Running tests
-------------
- Build: `dotnet build Behavior.Driven.Test.Sample.slnx -v minimal`
- Unit tests only (no Docker needed):
  - `dotnet test Behavior.Driven.Test.Sample.slnx --filter Unit`
- Integration tests (requires Docker):
  - Ensure Docker is running.
  - `dotnet test Behavior.Driven.Test.Sample.slnx --filter Integration`
  - Or run all tests: `dotnet test Behavior.Driven.Test.Sample.slnx`

Notes & warnings
----------------
- Migration class name `init` triggers CS8981 (lowercase identifier). Harmless but noisy.
- `SchemaTransformer` warns about possible null `schema.Properties`; add null check if desired.
- Initial migration lacks the unique/length constraints defined in the EF configurations; regenerate if schema fidelity matters for runtime duplicates.

Key files
---------
- Setup: `src/Todo/Program.cs`
- Domain: `src/Todo/Domain/**`
- Application (commands/queries/handlers): `src/Todo/ApplicationService/**`
- Pipelines/shared: `src/Todo/SharedKernel/ApplicationService/**`
- Infrastructure (EF/repositories/email): `src/Todo/SharedKernel/Infrastructure/DatabaseContext.cs`, `src/Todo/Infrastructure/**`
- Controllers: `src/Todo/Presentation/*.cs`
- OpenAPI schema transformer: `src/Todo/Utils/SchemaTransformer.cs`
- Tests: `test/Unit/**`, `test/Integration/**`
