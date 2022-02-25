Feature: Test EntityList form page functionalities

A short summary of the feature

 Scenario: test create entity functionality
    Given user login as super user
    When user is on Entity List page
    And click on Create Entity link
    Then enter <EntityCode> and click on Create button
    When user fill all fields under Details tab
    And user add Registered Address under Address tab
    And  user filled all fields under Legal tab
    And user filled all fileds under External Codes tab
    Then user can see Entity information on Entity list page

