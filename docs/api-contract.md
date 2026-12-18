# Campus Library API contract (Labs 2-6)

| Method   | Path                     | Success          | Errors        |
|----------|--------------------------|------------------|---------------|
| GET      | `/api/books`             | 200 list         |               |
| GET      | `/api/books/{id}`        | 200              | 404           |
| POST     | `/api/books`             | 201 + `Location` | 400           |
| PUT      | `/api/books/{id}`        | 200              | 400, 404      |
| DELETE   | `/api/books/{id}`        | 204              | 404           |
| GET/POST | `/api/members`           | 200 / 201        | 400           |
| POST     | `/api/loans`             | 201              | 400, 404, 409 |
| POST     | `/api/loans/{id}/return` | 200              | 404, 409      |

## JSON shapes

- Book: `{ "id", "title", "author", "isbn", "available" }`
- Member: `{ "id", "name", "email" }`
- Loan: `{ "id", "bookId", "memberId", "loanedAt", "returnedAt" }`

Property names are camelCase. `loanedAt` / `returnedAt` are ISO-8601 UTC timestamps
(e.g. `2026-12-18T10:15:30.123Z`), `returnedAt` is `null` while the loan is active.

## Rules

- Book: `title` not blank and at most 200 chars, `author` not blank, `isbn` exactly 13 digits.
- Member: `name` not blank, `email` a valid e-mail.
- A book can have at most one active loan (409 otherwise).
- A member may have at most 3 active loans (409 otherwise).
- Returning a loan that was already returned is a 409.

## Errors

Every 4xx body is `application/problem+json` (RFC 9457) with `type`, `title`, `status`,
plus `errors` (field -> messages) for validation failures.
The `Location` header of a 201 points to the new resource, e.g. `/api/books/1`.
