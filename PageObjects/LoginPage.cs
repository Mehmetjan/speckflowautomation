using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Treasury_4TestAutomation.Utilities;

namespace Treasury_4TestAutomation.PageObjects
{
    internal class LoginPage

    {
        public LoginPage()
        {
            driver = Hooks1.driver;
        }
         IWebDriver driver;
        public IWebElement username => driver.FindElement(By.Id("username"));
        public  IWebElement password => driver.FindElement(By.Id("password"));
        public IWebElement submitButton => driver.FindElement(By.XPath("//button[@type='submit']"));
        public IWebElement entity4Button => driver.FindElement(By.XPath("//*[@id='root']/div/div/div/div[3]/button"));
        

        public void NavigateToHomePage()
        {
            driver.Navigate().GoToUrl("https://omnicogent.test-treasury4.com");
           // driver.Navigate().GoToUrl("https://omnicogent.dev-treasury4.com");
        }
        public void login(String userName, String Password)
        {
            username.SendKeys(userName);
            password.SendKeys(Password);
            
        }

        public void clickonSubmit()
        {
            submitButton.Click();
        }

        public void getTitle()
        {
            String title = driver.Title;
            Assert.AreEqual("Treasury 4", title);
        }
        public void open_Entity4_homePage()
        {
            Thread.Sleep(1000);
            entity4Button.Click();

        }
       
       public EntityListPage entityList()
        {
            driver.FindElement(By.XPath("//*[@id=\"root\"]/main/div[1]/div/div[2]/a[1]/div/div/h6")).Click();
            
            return new  EntityListPage();
        }
    }
}