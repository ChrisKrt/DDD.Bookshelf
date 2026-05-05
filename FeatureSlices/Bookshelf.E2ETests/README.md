# Bookshelf E2E Tests

BDD end-to-end tests for the Bookshelf feature slice, implementing **User Story 1.1.1: Add a Book to the Bookshelf**.

## Technology

- **Python** with `pytest` and `pytest-bdd`
- Gherkin feature files in `features/`
- Step definitions in `step_defs/`

## User Story 1.1.1

> **As a book reader, I want to add a book to my bookshelf so that I can keep track of my reading list.**

### Acceptance Criteria (Gherkin)

| Scenario | Type |
|---|---|
| Add a book with all details (title, author, ISBN) | ✅ Sunny path |
| Add a book without ISBN (optional field) | ✅ Sunny path |
| Add multiple distinct books to the same bookshelf | ✅ Sunny path |
| Add a book to a non-existing bookshelf | ❌ Edge case → 404 |
| Add a book with missing title | ❌ Edge case → 400 |
| Add a book with missing author | ❌ Edge case → 400 |
| Duplicate ISBN in the same bookshelf | ❌ Edge case → 409 |
| Invalid ISBN format | ❌ Edge case → 400 |
| Title exceeds 500 characters | ❌ Edge case → 400 |

## Setup

```bash
pip install -r requirements.txt
```

## Running Tests

> **Note**: Tests require the Bookshelf API to be running.

```bash
# Run against default localhost
pytest

# Run against a custom API URL
pytest --api-url http://localhost:5000

# Run with verbose output
pytest -v

# Run a specific scenario
pytest -v -k "add a book with all details"
```

## Running the API

```bash
# Option 1: With .NET Aspire (recommended)
dotnet run --project ../../DDDArchitecture.AppHost

# Option 2: Direct
dotnet run --project ../../DDDArchitecture.Host
```

Apply database migrations before first run:
```bash
cd ..
dotnet ef database update --project Bookshelf/Bookshelf.csproj --startup-project ../DDDArchitecture.Host/DDDArchitecture.Host.csproj
```
