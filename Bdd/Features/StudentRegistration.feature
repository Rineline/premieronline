@bdd @ui @student_registration
Feature: Student registration form
  Background:
    Given the student registration form is open

  Scenario: Select Sports as the only hobby
    When I select "Sports" as the student hobby
    Then only "Sports" is selected as the student hobby

  Scenario: Upload a registration picture
    When I upload student picture "photo.jpg"
    Then student picture "photo.jpg" is selected

  Scenario: Enter a single-line current address
    When I enter the student current address
      """
      Ukraine, Dnipro, Street, 15
      """
    Then the student current address is
      """
      Ukraine, Dnipro, Street, 15
      """

  Scenario: Enter a multiline current address
    When I enter the student current address
      """
      Ukraine
      Dnipro
      Street, 15
      Apartment 25
      """
    Then the student current address is
      """
      Ukraine
      Dnipro
      Street, 15
      Apartment 25
      """
