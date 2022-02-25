using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Treasury_4TestAutomation.Utilities;

namespace Treasury_4TestAutomation.PageObjects
{
    internal class EntityListPage
    {
        public EntityListPage()
          {
             // driver = Hooks1.driver;
         
          }  
           IWebDriver driver;
        public IWebElement EntitiesMenu => driver.FindElement(By.XPath("//h6[text()='Entities']"));
          public IWebElement createEntityButton => driver.FindElement(By.XPath("//*[@id='root']/main/div[2]/div[2]/div/div[1]/div/div/div/div[1]/div/div/div/div[2]/button"));
          public IWebElement EntityCodeInput => driver.FindElement(By.Id("mui-75"));
          public IWebElement createButton => driver.FindElement(By.XPath("//*[@id='root']/div/div/div/div[3]/button"));

          public void openEntityList()
        {
            EntitiesMenu.Click();
        }
          public void createEntity()
        {
            createEntityButton.Click();

        }
        public void enterEntityCode()
        {
            Random r = new Random();
           // string entityCode = String.Format($"entityCode{r.Next(1000)}");
            EntityCodeInput.SendKeys("234");
        }

        public void clickOnCreateButton()
        {
            createButton.Click();
        }
    }

}
