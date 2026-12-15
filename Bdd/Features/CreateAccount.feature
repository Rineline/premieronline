@bdd @ui @create_account
Feature: Account registration
  Background:
    Given the home page is open with the expected title
    And I open account registration from the header

  Scenario: Registration fields have the expected placeholders
    Then the account registration fields have the expected placeholders

  Scenario: Registration form accepts valid reference data
    When I fill account registration with "reference" user data
    Then the account registration contains the entered user data
    And the account registration form is visible

  Scenario: Registration form accepts generated user data
    When I fill account registration with "generated" user data
    Then the account registration contains the entered user data
    And the account registration Continue button is enabled

  Scenario: Registration form accepts Faker user data
    When I fill account registration with "faker" user data
    Then the account registration contains the entered user data
    And the account registration Continue button is enabled

  # Creates a real account and may be blocked by reCAPTCHA; temporarily disabled.
  @ignore @account_creation
  Scenario: Submitting valid registration data changes the page URL
    When I fill account registration with "reference" user data
    And I submit account registration
    Then the account registration URL has changed
