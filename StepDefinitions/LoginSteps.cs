using OpenQA.Selenium;
using System;
using TechTalk.SpecFlow;
using Treasury_4TestAutomation.PageObjects;
using Treasury_4TestAutomation.Utilities;

namespace Treasury_4TestAutomation.StepDefinitions
{
    [Binding]
    public class LoginSteps
    {

        
        LoginPage login;

        public LoginSteps()
        {
           
            login = new LoginPage();
        }


        [Given(@"user is on login page")]
        public void UserIsOnLoginPage()
        {
            login.NavigateToHomePage();
            Thread.Sleep(1000);
           
        }

        [When(@"user login with valid (.*) and (.*)")]
        public void UserLoginWithValidUserNameAndPassword(String username, String password)
        {

            login.login(username, password);
            login.clickonSubmit();
        }

        [When(@"user is on Treasury_4 home page")]
        public void UserIsOnTreasuryHomePage()
        {
           login.getTitle();
        }

        [Then(@"User is navigated to the Entity_4 home page")]
        public void UserIsNavigatedToTheEntityHomePage()
        {
           login.open_Entity4_homePage();
            // page navigation
            login.entityList();
        }
    }
}
