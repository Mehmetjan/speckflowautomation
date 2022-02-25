#Author: Mehmet.abudugayiti@treasury4.com
#Keywords Summary : automated test _ Entity4
Feature: test login functionality

  Scenario: check login is successful with valid credentials
    Given user is on login page
    When user login with valid <username> and <password>
    And user is on Treasury_4 home page
    Then User is navigated to the Entity_4 home page
     

    Examples:
    |username|password|
    |Test- m| erte|
    
    
   
  