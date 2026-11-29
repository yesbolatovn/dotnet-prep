# .NET interview prep (10 days)

Theory questions, worked examples, and practice exercises with automatic checks.

| Folder | What | How you practise |
|---|---|---|
| [theory/](theory/) | Questions with hidden answers, examples and steps, plus deep dives on [DI](theory/10-dependency-injection.md), [multithreading](theory/11-multithreading-parallel.md), [patterns](theory/12-design-patterns.md), [technologies](theory/13-technologies.md); start with the [C# basics](theory/00-csharp-basics.md) | Answer aloud, then open (Markdown preview: `Cmd+Shift+V`) |
| [coding/](coding/PATTERNS.md) | 39 algorithm problems + 7 find-the-bug | `cd coding && dotnet run -- arrays` |
| [api/](api/TASKS.md) | 3 ASP.NET Core tasks | `cd api && dotnet run -- test stores` |
| [sql/](sql/README.md) | 28 queries | `cd sql && ./check.sh 01` |
| [mock-interviews.md](mock-interviews.md) | 3 timed mocks + behavioral | Days 5, 8, 10 |

Everything runs offline with what you already have (.NET 8 and SQLite). Checkers show **TODO** until you write code.

## Plan (about 4 hours a day)

With the deep dives, days 2, 3, 5 and 8 run closer to 5 hours.

Daily rhythm: **theory 90 min, coding 90 min, SQL 45 min, review 15 min.**

| Day | Theory | Coding | SQL / API |
|---|---|---|---|
| 1 | [C# basics](theory/00-csharp-basics.md) + [C# and types](theory/01-csharp.md) | `missing-integer two-sum contains-duplicate valid-anagram first-unique-char` + `square-sticks` | Q01-Q06 |
| 2 | [OOP, SOLID](theory/02-oop-solid-patterns.md) + [patterns](theory/12-design-patterns.md) | `group-anagrams top-k-frequent product-except-self max-subarray best-time-stock` + rest of `bugfix` | Q07-Q12 |
| 3 | [Async](theory/03-async-concurrency.md) + [multithreading](theory/11-multithreading-parallel.md) | `pointers` | API task 2 (`/values`) |
| 4 | [Collections, LINQ](theory/04-collections-linq.md) (type the LINQ tasks) | `valid-parentheses min-stack daily-temperatures reverse-list merge-lists has-cycle` | Q13-Q19 |
| 5 | [ASP.NET Core](theory/05-aspnet-core.md) + [DI](theory/10-dependency-injection.md) | `merge-intervals longest-consecutive kth-largest` | API task 1 (Stores), then **Mock 1** |
| 6 | [EF Core](theory/06-ef-core.md) | `trees` | Q20-Q24 |
| 7 | [SQL theory](theory/07-sql-databases.md) | `graphs recursion` + `lru-cache` | Q25-Q28, API task 3 |
| 8 | [Architecture, testing](theory/08-architecture-testing-devops.md) + [technologies](theory/13-technologies.md) | `dp` | **Mock 2** |
| 9 | [What does it print?](theory/09-what-does-it-print.md) + weak theory | Redo every problem you failed | Redo failed SQL; Stores from scratch |
| 10 | Light review of marked questions | Two easy problems only | **Mock 3** in the morning, then rest |

Run one problem at a time with its name, for example `dotnet run -- two-sum`.

**Short on time?** Do these first: theory 01, 03, 05, 10, 11; service lifetimes, `IEnumerable` vs `IQueryable`, N+1, indexes; `two-sum`, `valid-parentheses`, `longest-substring`, `merge-intervals`; SQL Q05, Q09, Q11, Q13, Q18; the Stores API.

## How to make it stick

- A problem you could not solve in **25 minutes**: read the solution, close it, rewrite it, and repeat it two days later.
- Mark weak questions in the tracker below and revisit them every second day.
- For some problems, write in a plain editor without completion, as many interview platforms offer little help.
- To reset an exercise to its empty version: `git restore <file>`.

## Before the interview

Ask the recruiter: format and length, platform (live coding, take-home, online test), database (SQL Server?), .NET version.

## Tracker

| Item to revisit | Day noted | Fixed? |
|---|---|---|
| | | |
