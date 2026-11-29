# Mock interviews and behavioral questions

Set a timer, answer aloud, record yourself. Score each answer 0 (no), 1 (shaky), 2 (clear with an example). Revisit everything below 2.

## Mock 1 - fundamentals (45 min)

1. Tell me about yourself. (2 min)
2. Value vs reference types. What is boxing?
3. Abstract class vs interface.
4. Explain SOLID with one example from your work.
5. What happens at `await`?
6. Service lifetimes; what goes wrong if a singleton uses a DbContext?
7. IEnumerable vs IQueryable.
8. WHERE vs HAVING; clustered vs non-clustered index.
9. Code (15 min): `valid-parentheses`.
10. SQL (8 min): second highest salary, two ways.

## Mock 2 - backend (60 min)

1. Walk me through a request in ASP.NET Core.
2. Write a middleware that logs request duration.
3. 401 vs 403 vs 404 vs 409.
4. PUT vs PATCH vs POST; idempotency.
5. How does JWT authentication work?
6. N+1 problem.
7. Isolation levels.
8. How would you find why an endpoint is slow?
9. Code (25 min): redo the Stores API from an empty controller.
10. SQL (10 min): top earner per department.

## Mock 3 - mixed and harder (60 min)

1. How does the GC work? Can .NET leak memory?
2. Make a counter thread-safe. What if there are three server instances?
3. Why can you not await inside a lock?
4. How do you handle a duplicate message from a queue?
5. Design a URL shortener.
6. How do you unit test code that calls the current time and a database?
7. Code (15 min): `merge-intervals`.
8. Code (15 min): `lru-cache`.
9. Find the bug (5 min): pick a `bugfix` exercise.
10. What questions do you have for us?

## Behavioral: prepare 5 real stories

Use **STAR**: Situation, Task, Action (what **you** did), Result (with a number if you can). About 2 minutes each.

| Story | Your notes |
|---|---|
| Hardest technical problem or bug | |
| A project you are proud of | |
| Disagreement with a colleague or reviewer | |
| A mistake you made and what changed afterwards | |
| Learning something quickly under a deadline | |

Also prepare: why this company, why leaving, strengths and one real weakness, salary expectation.

## "Tell me about yourself" template

> I am a ___ developer with ___ years, mainly ___. Recently I ___ (one concrete achievement). I am looking for ___, and this role interests me because ___.

## Your project deep dive (very likely)

Draw the architecture of your last project. Be ready for: what was your part, how data flows, which database and why, how it is deployed, how errors are found, what you would change.

## Questions to ask them

- What does the team build, and what would my first three months look like?
- Which .NET version and database are you on?
- How do code review, testing and releases work?
- What is the hardest technical problem right now?

## When you do not know

Say so, then reason: "I have not used it. I would expect it to work like ___ because ___. I would check ___."
