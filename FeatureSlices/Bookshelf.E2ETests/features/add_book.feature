# User Story 1.1.1: Add a Book to the Bookshelf
# As a user, I want to add a book to my bookshelf
# So that I can keep track of books I want to read or have read

Feature: Add a Book to the Bookshelf
  As a book reader
  I want to add a book to my bookshelf
  So that I can keep track of my reading list

  Background:
    Given a bookshelf named "My Reading List" exists

  # Sunny path: Add a book with full details
  Scenario: Successfully add a book with all details
    When I add a book with title "Clean Code" by "Robert C. Martin" with ISBN "9780132350884"
    Then the response status should be 201
    And the response should contain a book with title "Clean Code"
    And the response should contain the author "Robert C. Martin"
    And the response should contain the ISBN "9780132350884"
    And the response should contain the bookshelf ID

  # Sunny path: Add a book without ISBN (optional field)
  Scenario: Successfully add a book without ISBN
    When I add a book with title "The Pragmatic Programmer" by "Andrew Hunt"
    Then the response status should be 201
    And the response should contain a book with title "The Pragmatic Programmer"
    And the response should contain the author "Andrew Hunt"
    And the response should not contain an ISBN

  # Sunny path: Add multiple books to the same bookshelf
  Scenario: Add multiple distinct books to the same bookshelf
    When I add a book with title "Design Patterns" by "Gang of Four"
    And I add a book with title "Refactoring" by "Martin Fowler"
    Then both books should be in the bookshelf

  # Edge case: Bookshelf does not exist
  Scenario: Add a book to a non-existing bookshelf
    When I add a book with title "Clean Code" by "Robert C. Martin" to bookshelf with ID "00000000-0000-0000-0000-000000000001"
    Then the response status should be 404
    And the response should contain an error message about bookshelf not found

  # Edge case: Book title is missing
  Scenario: Add a book with missing title
    When I add a book with title "" by "Robert C. Martin"
    Then the response status should be 400
    And the response should contain a validation error for the title

  # Edge case: Book author is missing
  Scenario: Add a book with missing author
    When I add a book with title "Clean Code" by ""
    Then the response status should be 400
    And the response should contain a validation error for the author

  # Edge case: Duplicate ISBN within the same bookshelf
  Scenario: Add a book with duplicate ISBN to the same bookshelf
    Given a book with title "Clean Code" by "Robert C. Martin" with ISBN "9780132350884" is already in the bookshelf
    When I add a book with title "Clean Code 2nd Edition" by "Robert C. Martin" with ISBN "9780132350884"
    Then the response status should be 409
    And the response should contain an error message about duplicate ISBN

  # Edge case: Invalid ISBN format
  Scenario: Add a book with invalid ISBN format
    When I add a book with title "Clean Code" by "Robert C. Martin" with ISBN "INVALID-ISBN"
    Then the response status should be 400
    And the response should contain a validation error for the ISBN

  # Edge case: Title exceeds maximum length
  Scenario: Add a book with title that exceeds 500 characters
    When I add a book with a title of 501 characters by "Robert C. Martin"
    Then the response status should be 400
    And the response should contain a validation error for the title
