@bdd @ui @web_tables
Feature: Web table records
  Background:
    Given the web table is open

  Scenario: Display the default records
    Then the web table contains 3 records
    And the web table contains the record
      | FirstName | LastName | Email              | Age | Salary | Department |
      | Cierra    | Vega     | cierra@example.com | 39  | 10000  | Insurance  |

  Scenario: Add a valid record
    When I add the web table record
      | FirstName | LastName | Email          | Age | Salary | Department |
      | John      | Smith    | john1@test.com | 30  | 5000   | QA         |
    Then the web table contains 4 records
    And the web table contains the record
      | FirstName | LastName | Email          | Age | Salary | Department |
      | John      | Smith    | john1@test.com | 30  | 5000   | QA         |

  Scenario: Reject an empty record form
    When I open the web table add form
    And I submit the web table form
    Then the web table form remains open
    And the web table contains 3 records

  Scenario: Reject a record with an invalid email
    When I open the web table add form
    And I fill the web table form with
      | FirstName | LastName | Email        | Age | Salary | Department |
      | John      | Smith    | not-an-email | 30  | 5000   | QA         |
    And I submit the web table form
    Then the web table form remains open
    And the web table contains 3 records

  Scenario: Prefill and update an existing record
    When I edit web table record "Cierra"
    Then the web table form contains
      | FirstName | LastName | Email              | Age | Salary | Department |
      | Cierra    | Vega     | cierra@example.com | 39  | 10000  | Insurance  |
    When I change the web table salary to "99999"
    And I submit the web table form
    Then the web table contains the record
      | FirstName | LastName | Email              | Age | Salary | Department |
      | Cierra    | Vega     | cierra@example.com | 39  | 99999  | Insurance  |
    And the web table contains 3 records

  Scenario: Delete an existing record
    When I delete web table record "Alden"
    Then the web table contains 2 records
    And the web table does not contain record "Alden"

  Scenario: Filter records by department
    When I search the web table for "Legal"
    Then the web table contains 1 records
    And the web table contains the record
      | FirstName | LastName | Email              | Age | Salary | Department |
      | Kierra    | Gentry   | kierra@example.com | 29  | 2000   | Legal      |

  Scenario: Show no records for an unmatched search
    When I search the web table for "zzz-not-found"
    Then the web table contains 0 records

  Scenario: Restore records after clearing search
    When I search the web table for "Legal"
    And I search the web table for ""
    Then the web table contains 3 records

  Scenario: Sort records by first name ascending
    When I sort the web table by "First Name"
    Then the web table first names are in ascending ordinal order
