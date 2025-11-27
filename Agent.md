Overview
- Solution: `Behavior.Driven.Test.Sample.slnx` (slnx format) with three projects:
  - `src/Todo/Todo.csproj` (ASP.NET Core 10 Web API, MediatR, EF Core, OpenAPI/Scalar).
  - `test/Unit/Unit.csproj` (xUnit domain unit tests).
  - `test/Integration/Integration.csproj` (xUnit + Testcontainers for SQL Server).

Domain & Layers
- Domain: `User` (username/email/time capacity) and `Todo` (title/description/required time/status). `TodoStatus` enum with Todo/InProgress/Done.
- Validation rules: User enforces time-capacity before adding a new Todo; Todo blocks time-change when InProgress/Done and blocks status changes after Done.
- Commands (MediatR): CreateUser (non-transactional), CreateTodo/ChangeTodoStatus/ChangeTodoRequiredTime (transactional). Queries: GetUserByUserName, GetUserAllTodos, GetUserAllActiveTodos.
- Pipelines: `CommandPipelineTransactionalBehavior` wraps transactional commands in EF transaction; `CommandPipelineNonTransactionalBehavior` saves without transaction; `EventPipelineBehavior` publishes domain events after commands.
- Events: `TodoStatusChangedEvent` -> handled by `TodoStatusChangedEventHandler` to send email via `IEmailSender` (dummy logger).
- Infrastructure: EF DbContext (`DatabaseContext`) with configurations for Users/Todos (unique indexes, varchar lengths). Repositories for User/Todo and DummyEmailSender. Migrations exist but initial migration lacks unique/length constraints.
- Presentation: Controllers `[controller]/[action]` mapping commands/queries; `/ping` health route. CORS allow-all. OpenAPI/Scalar only in Development; Schema transformer removes command metadata fields.

Testing
- Unit tests validate domain behaviors: User capacity enforcement; Todo status/time guards.
- Integration tests spin up SQL Server Testcontainer, run EF migrations, and exercise CreateUser/CreateTodo commands including duplicate checks. Requires Docker available.

Build/Run
- Targets `net10.0`. Packages updated to ASP.NET/EFCore 10.0, MediatR 13.1, Scalar 2.11.0 & AspNetCore.Scalar 1.2.0, Newtonsoft.Json 13.0.4, Microsoft.OpenApi 2.0.0 (required by AspNetCore.OpenApi 10.0.0), test packages (xUnit 2.9.3, Microsoft.NET.Test.Sdk 18.0.1, Testcontainers 4.9.0).
- Build: `dotnet build Behavior.Driven.Test.Sample.slnx -v minimal`.
- Unit tests: `dotnet test Behavior.Driven.Test.Sample.slnx --filter Unit`. Integration tests need Docker: `dotnet test Behavior.Driven.Test.Sample.slnx --filter Integration` (or run all tests).

Current Warnings
- Migration class name `init` emits CS8981 (lowercase identifier) – harmless but noisy.
- `SchemaTransformer` warns CS8602 (possible null `schema.Properties`) – add null check if desired.

Notable gaps/risks
- Initial migration (`20250115072838_init`) does not align with entity configurations (missing unique indexes and varchar length). Duplicate checks in integration tests depend on DB constraints or repository exceptions; consider regenerating migration if schema fidelity matters.
- Schema transformer relies on Microsoft.OpenApi 2.0.0; upgrading beyond may require code changes due to OpenAPI namespace differences.

Key Files
- Program/setup: `src/Todo/Program.cs`
- Domain: `src/Todo/Domain/**`
- Application commands/queries/handlers: `src/Todo/ApplicationService/**`
- Pipelines/shared: `src/Todo/SharedKernel/ApplicationService/**`
- Infrastructure (EF, repos, email): `src/Todo/SharedKernel/Infrastructure/DatabaseContext.cs`, `src/Todo/Infrastructure/**`
- Presentation controllers: `src/Todo/Presentation/*.cs`
- OpenAPI schema transformer: `src/Todo/Utils/SchemaTransformer.cs`
- Tests: `test/Unit/**`, `test/Integration/**`
