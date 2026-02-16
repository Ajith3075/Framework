Feature: Login

Scenario: Valid Login
    Given I navigate to login page
    When I login with valid credentials
    Then I should see dashboard
