# Code Review Expectations

## 1. Does the code do what the PR says?
A reviewer checks this by:

#### Reading the PR description
- What problem is being solved?
- What behavior is expected?
- What is in scope and out of scope?

A good PR description includes:
- Before/after behavior
- Screenshots or GIFs (for UI)
- Acceptance criteria
- Links to tickets

#### Reading the code changes

The reviewer asks:
- Do the changes logically match the described behavior?
- Are there unrelated changes mixed in?

#### Running the code (optional but powerful)

Reviewers should:
- Pull the branch
- Run the app
- Try the feature manually

This is especially common in UI-heavy or workflow-heavy systems.

## 2. Does it break existing behavior?
A reviewer checks this by combining:

#### Automated tests

If the PR breaks something, tests should fail. This is why CI is mandatory.

#### Understanding the codebase

Experienced reviewers know:
- Where the fragile areas are
- What other modules depend on this code
- What invariants must never change
#### Scanning for side effects

They look for:
- Changes to shared services
- Changes to domain models
- Changes to EF Core mappings
- Changes to DI configuration
- Changes to global middleware
- Changes to sync/ETL pipelines

These are high risk areas.

#### Running the app

If the change touches:
- Routing
- Permissions
- Admin workflows
- Sync pipelines
- Device management

…reviewers run the app and try common flows.

## 3. Does it follow conventions?

This is answered by:

#### Team style guides

Teams have:
- Naming conventions
- Folder structure rules
- Patterns for services, handlers, repositories
- Rules for async/await
- Rules for EF Core usage
- Rules for Blazor component structure

#### Existing code

Reviewers compare the PR to:
- How similar features are implemented
- How domain models are structured
- How tests are written

#### Linters and analyzers

Tools like:
- Roslyn analyzers
- StyleCop
- EditorConfig
- SonarQube

…catch many violations automatically.

## 4. Are tests included?

This one is straightforward:

#### Look at the PR file list

Are there:
- Unit tests?
- Integration tests?
- UI tests?
- Regression tests?

#### Check coverage expectations

Many teams require:
- Tests for new logic
- Tests for bug fixes
- Tests for edge cases
- Tests for domain rules

#### Check CI

If coverage drops, CI often blocks the merge.

## 5. Are edge cases handled?

Reviewers look for:

#### Common failure modes
- Nulls
- Empty collections
- Invalid input
- Timeouts
- Network failures
- Missing permissions
- Race conditions
- Concurrency issues
- EF Core tracking issues
- Sync conflicts
#### Domain-specific edge cases

Examples:
- Missing device data
- Out-of-order timestamps
- Duplicate sensor packets
- Partial uploads
- Invalid athlete IDs
- Permission mismatches

#### Tests that prove edge cases are handled

Reviewer checks:
- Are there tests for invalid input?

- Are there tests for boundary conditions?

- Are there tests for failure paths?


#### Guard clauses in the code

Reviewers look for:
```csharp
if (value is null) throw new ArgumentNullException(...);
if (!IsValid()) return Result.Failure(...);
if (!permissions.CanEdit(...)) return Forbid();
```

## A reviewer answers these questions by combining:
- PR description clarity
- Domain knowledge
- Codebase familiarity
- Automated tests
- Static analysis
- Manual testing
- Pattern recognition
- Experience with failure modes

Good review is not magic, it is a repeatable discipline.
