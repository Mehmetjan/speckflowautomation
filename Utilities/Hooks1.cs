using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using System.IO;
using Treasury_4TestAutomation.StepDefinitions;

namespace Treasury_4TestAutomation.Utilities
{
    [Binding]
    public sealed class Hooks1 
    {
        // Hooks class for defining action before and after test run
        public static IWebDriver driver;
         
        [BeforeScenario]
        public static void BeforeScenario()
        {
/*
               ChromeOptions option = new ChromeOptions();
              option.AddArguments("start-maximized");
              option.AddArguments("--disable-gpu");
              option.AddArguments("--headless");
             new DriverManager().SetUpDriver(new ChromeConfig());
              Console.WriteLine("Setup");
              DriverHelper.driver = new ChromeDriver(option);
           */ 
           driver = new ChromeDriver();
           driver.Manage().Window.Maximize();
            LoginSteps loginsteps = new LoginSteps();
            EntityListFormSteps  entitysteps = new EntityListFormSteps();
        }


        [AfterScenario]
        public void AfterScenario()
        {
          
          /*  Screenshot ss = ((ITakesScreenshot)driver).GetScreenshot();
            string directory = Directory.GetCurrentDirectory + @"\screenshots";
            if (Directory.Exists(directory))
            {
                Directory.CreateDirectory(Directory.GetCurrentDirectory + @"\screenshots");
            }
            ss.SaveAsFile(Directory.GetCurrentDirectory() + @"schreenshots/testScreenshot1.png", ScreenshotImageFormat.Png);
          
            */


            Thread.Sleep(7000);
            driver.Quit();
        }
    }
}