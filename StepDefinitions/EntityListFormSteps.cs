using NUnit.Framework;
using OpenQA.Selenium;
using System;
using TechTalk.SpecFlow;
using Treasury_4TestAutomation.PageObjects;

namespace Treasury_4TestAutomation.StepDefinitions
{ 
    [Binding]
    public class EntityListFormSteps
    {
        IWebDriver driver;
        EntityListPage entityList;
        LoginPage loginpage = new LoginPage();
                   
       public  EntityListFormSteps()
        {
             entityList = new EntityListPage();
        }
        [Given(@"user login as super user")]
        public void GivenUserLoginAsSuperUser()
        {
            loginpage.NavigateToHomePage();
           loginpage.login("Test-SuperUser@treasury4.com", "T4-Supe@");
            loginpage.clickonSubmit();
            loginpage.open_Entity4_homePage();
            Thread.Sleep(3000);
        }

        [When(@"user is on Entity List page")]
        public void WhenUserIsOnEntityListPage()
        {
            entityList.openEntityList();

            String EntityListPageTitle = driver.FindElement(By.XPath("//h1[text()='Entities']")).Text;
           Assert.That(EntityListPageTitle, Is.EqualTo("Entities"));
            Thread.Sleep(10000);
            
        }

        [When(@"click on Create Entity link")]
        public void WhenClickOnCreateEntityLink()
        {
            throw new PendingStepException();
        }

        [Then(@"enter <EntityCode> and click on Create button")]
        public void ThenEnterEntityCodeAndClickOnCreateButton()
        {
            throw new PendingStepException();
        }

        [When(@"user fill all fields under Details tab")]
        public void WhenUserFillAllFieldsUnderDetailsTab()
        {
            throw new PendingStepException();
        }

        [When(@"user add Registered Address under Address tab")]
        public void WhenUserAddRegisteredAddressUnderAddressTab()
        {
            throw new PendingStepException();
        }

        [When(@"user filled all fields under Legal tab")]
        public void WhenUserFilledAllFieldsUnderLegalTab()
        {
            throw new PendingStepException();
        }

        [When(@"user filled all fileds under External Codes tab")]
        public void WhenUserFilledAllFiledsUnderExternalCodesTab()
        {
            throw new PendingStepException();
        }

        [Then(@"user can see Entity information on Entity list page")]
        public void ThenUserCanSeeEntityInformationOnEntityListPage()
        {
            throw new PendingStepException();
        }



    }
}
    