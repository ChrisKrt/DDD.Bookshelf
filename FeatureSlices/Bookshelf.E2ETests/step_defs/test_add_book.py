"""
BDD E2E Tests for User Story 1.1.1: Add a Book to the Bookshelf
Uses pytest-bdd with Gherkin feature files.
"""
import pytest
import requests

from pytest_bdd import given, when, then, parsers, scenarios

# Load all scenarios from the feature file
scenarios("../features/add_book.feature")


# ---------------------------------------------------------------------------
# Fixtures
# ---------------------------------------------------------------------------


@pytest.fixture
def context():
    """Shared test context for storing state between steps."""
    return {}


# ---------------------------------------------------------------------------
# Background step
# ---------------------------------------------------------------------------


@given(parsers.parse('a bookshelf named "{name}" exists'))
def create_bookshelf(context, api_base_url, name):
    """Create a bookshelf and store its ID in context."""
    response = requests.post(
        f"{api_base_url}/bookshelves",
        json={"name": name},
        timeout=10,
    )
    assert response.status_code == 201, (
        f"Failed to create bookshelf: {response.status_code} {response.text}"
    )
    data = response.json()
    context["bookshelf_id"] = data["id"]
    context["response"] = response


# ---------------------------------------------------------------------------
# When steps
# ---------------------------------------------------------------------------


@when(parsers.parse('I add a book with title "{title}" by "{author}" with ISBN "{isbn}"'))
def add_book_with_isbn(context, api_base_url, title, author, isbn):
    """Add a book with full details to the bookshelf in context."""
    bookshelf_id = context["bookshelf_id"]
    response = requests.post(
        f"{api_base_url}/bookshelves/{bookshelf_id}/add-book",
        json={"title": title, "author": author, "isbn": isbn},
        timeout=10,
    )
    context["response"] = response


@when(parsers.parse('I add a book with title "{title}" by "{author}"'))
def add_book_without_isbn(context, api_base_url, title, author):
    """Add a book without ISBN to the bookshelf in context."""
    bookshelf_id = context["bookshelf_id"]
    response = requests.post(
        f"{api_base_url}/bookshelves/{bookshelf_id}/add-book",
        json={"title": title, "author": author},
        timeout=10,
    )
    context["response"] = response
    context["last_book_title"] = title


@when(
    parsers.parse(
        'I add a book with title "{title}" by "{author}" to bookshelf with ID "{bookshelf_id}"'
    )
)
def add_book_to_specific_bookshelf(context, api_base_url, title, author, bookshelf_id):
    """Add a book to a specific bookshelf (possibly non-existent)."""
    response = requests.post(
        f"{api_base_url}/bookshelves/{bookshelf_id}/add-book",
        json={"title": title, "author": author},
        timeout=10,
    )
    context["response"] = response


@when(parsers.parse('I add a book with a title of {length:d} characters by "{author}"'))
def add_book_with_long_title(context, api_base_url, length, author):
    """Add a book with a title of specified length."""
    bookshelf_id = context["bookshelf_id"]
    title = "A" * length
    response = requests.post(
        f"{api_base_url}/bookshelves/{bookshelf_id}/add-book",
        json={"title": title, "author": author},
        timeout=10,
    )
    context["response"] = response


# ---------------------------------------------------------------------------
# Given steps for pre-existing state
# ---------------------------------------------------------------------------


@given(
    parsers.parse(
        'a book with title "{title}" by "{author}" with ISBN "{isbn}" is already in the bookshelf'
    )
)
def book_already_in_bookshelf(context, api_base_url, title, author, isbn):
    """Pre-populate the bookshelf with an existing book."""
    bookshelf_id = context["bookshelf_id"]
    response = requests.post(
        f"{api_base_url}/bookshelves/{bookshelf_id}/add-book",
        json={"title": title, "author": author, "isbn": isbn},
        timeout=10,
    )
    assert response.status_code == 201, (
        f"Failed to pre-populate bookshelf: {response.status_code} {response.text}"
    )


# ---------------------------------------------------------------------------
# Then steps
# ---------------------------------------------------------------------------


@then(parsers.parse("the response status should be {status_code:d}"))
def check_status_code(context, status_code):
    """Assert the HTTP response status code."""
    response = context["response"]
    assert response.status_code == status_code, (
        f"Expected {status_code}, got {response.status_code}. Body: {response.text}"
    )


@then(parsers.parse('the response should contain a book with title "{title}"'))
def check_book_title(context, title):
    """Assert the response contains a book with the given title."""
    data = context["response"].json()
    assert data.get("title") == title, f"Expected title '{title}', got '{data.get('title')}'"


@then(parsers.parse('the response should contain the author "{author}"'))
def check_book_author(context, author):
    """Assert the response contains the given author."""
    data = context["response"].json()
    assert data.get("author") == author, (
        f"Expected author '{author}', got '{data.get('author')}'"
    )


@then(parsers.parse('the response should contain the ISBN "{isbn}"'))
def check_book_isbn(context, isbn):
    """Assert the response contains the given ISBN."""
    data = context["response"].json()
    assert data.get("isbn") == isbn, f"Expected ISBN '{isbn}', got '{data.get('isbn')}'"


@then("the response should not contain an ISBN")
def check_no_isbn(context):
    """Assert the response does not contain an ISBN."""
    data = context["response"].json()
    assert data.get("isbn") is None, f"Expected no ISBN, but got '{data.get('isbn')}'"


@then("the response should contain the bookshelf ID")
def check_bookshelf_id(context):
    """Assert the response contains the correct bookshelf ID."""
    data = context["response"].json()
    assert "bookshelfId" in data, "Response does not contain bookshelfId"
    assert data["bookshelfId"] == context["bookshelf_id"], (
        f"Expected bookshelfId '{context['bookshelf_id']}', got '{data.get('bookshelfId')}'"
    )


@then("both books should be in the bookshelf")
def check_multiple_books(context):
    """Assert the last add-book call was successful."""
    assert context["response"].status_code == 201


@then("the response should contain an error message about bookshelf not found")
def check_not_found_message(context):
    """Assert the response contains an appropriate error message."""
    data = context["response"].json()
    message = data.get("message", "")
    assert message, "Response should contain an error message"


@then("the response should contain a validation error for the title")
def check_title_validation_error(context):
    """Assert the response contains a validation error for the title field."""
    data = context["response"].json()
    errors = data.get("errors", {})
    has_title_error = any(
        k.lower() == "title" for k in errors.keys()
    ) or any(
        "title" in str(v).lower() for v in errors.values()
    )
    assert has_title_error or data.get("type") == "https://tools.ietf.org/html/rfc9110#section-15.5.1", (
        f"Expected validation error for title, got: {data}"
    )


@then("the response should contain a validation error for the author")
def check_author_validation_error(context):
    """Assert the response contains a validation error for the author field."""
    data = context["response"].json()
    errors = data.get("errors", {})
    has_author_error = any(
        k.lower() == "author" for k in errors.keys()
    ) or any(
        "author" in str(v).lower() for v in errors.values()
    )
    assert has_author_error or data.get("type") == "https://tools.ietf.org/html/rfc9110#section-15.5.1", (
        f"Expected validation error for author, got: {data}"
    )


@then("the response should contain an error message about duplicate ISBN")
def check_duplicate_isbn_message(context):
    """Assert the response contains an appropriate duplicate ISBN error message."""
    data = context["response"].json()
    message = data.get("message", "")
    assert message, "Response should contain an error message"
    assert "isbn" in message.lower() or "already exists" in message.lower(), (
        f"Expected duplicate ISBN error message, got: {message}"
    )


@then("the response should contain a validation error for the ISBN")
def check_isbn_validation_error(context):
    """Assert the response contains a validation error for the ISBN."""
    assert context["response"].status_code == 400, (
        f"Expected 400, got {context['response'].status_code}"
    )

