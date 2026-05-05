Feature: 1.1.1 - View My Books
    As User 
    I want to see a list of my books 
    so that I can quickly find the one I need.

  Scenario: View My Books
    Given I am logged in as a user
    When I navigate to the "My Books" page
    Then I should see a list of my books
    And each book should display its title and author
