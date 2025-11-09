// ***********************************************************************
// Assembly         : RecTracPom
// Author           : stephanieas
// Created          : 11-05-2019
//
// Last Modified By : stephanieas
// Last Modified On : 01-08-2020
// ***********************************************************************
// <copyright file="BrowserWindow.cs" company="Vermont Systems Inc.">
//     Copyright ©  2019
// </copyright>
// <summary>Browser Window is the class responsible for loading the web browser and holding the instance of the Selenium WebDriver that is used in
// the remainder of the solution.
//</summary>
// ***********************************************************************

using System;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using Point = System.Drawing.Point;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class BrowserWindow
    {
        private TestConfig testConfig;
        private static BrowserWindow instance;
        private static bool loaded;
        private static string outputPath; // we do NOT want the file name (generally the html for the report) in here as the screenshot file name needs to be appended.

        private BrowserWindow()
        {
            // default value
            Browser = Browsers.Chrome;
            
            
        }

        public static BrowserWindow GetInstance(string outputFolder = "")
        {
            if (instance == null)
            {
                outputPath = outputFolder;   
                instance = new BrowserWindow();
            }

            return instance;
        }

        public TestConfig TestConfig
        {
            get => testConfig;
            set => testConfig = value;
        }

        public bool Loaded => loaded;

        public bool BrowserForcedByTest { get; set; }
        public string Url { get; set; }

        public Browsers Browser { get; set; }

        public IWebDriver Driver { get; private set; }

        public void Load()
        {
            // Url and Browser are necessary. Browser defaults to IE and is never empty.
            if (string.IsNullOrEmpty(Url))
            {
                // throw invalid operation exception
                throw new InvalidOperationException("Url property must be set to use parameterless LoadHome.");
            }

            Load(Url, Browser);
            
        }

        public void Load(string Url, Browsers Browser)
        {

            this.Url = Url;
            this.Browser = Browser;

            // The browser can be forced for testing in the APP CONFIG
            // If a specific values is entered, override the already selected value.
            //TODO Take a look at the load logic and the various places the force browser lives.
            // This is old code. I would bet this could be tightened up.
            string browserForce = "";
            if (!BrowserForcedByTest)
            {
                browserForce = testConfig.ForceBrowser;
            }

            switch (browserForce)
            {
                case "Edge":
                    Browser = Browsers.Edge;
                    this.Browser = Browsers.Edge;
                    break;

                case "Firefox":
                    Browser = Browsers.Firefox;
                    this.Browser = Browsers.Firefox;
                    break;
                case "Chrome":
                    Browser = Browsers.Chrome;
                    this.Browser = Browsers.Chrome;
                    break;
            }

            Console.WriteLine("The browser is " + Browser.ToString());

            IWebDriver driver = null;
            switch (Browser)
            {
                case Browsers.Edge:
                    int retryCount = 0;

                    EdgeOptions edgeOptions = new EdgeOptions();

                    string msedgedriverDir = testConfig.DriverPath;
                    string msedgedriverExe = @"msedgedriver.exe";

                    // Construct EdgeDriverService with is_legacy = false  
                    EdgeDriverService service = EdgeDriverService.CreateDefaultService(msedgedriverDir, msedgedriverExe);

                    do
                    {
                        retryCount++;
                        try
                        {
                            try
                            {
                                driver = new EdgeDriver(service, edgeOptions);
                            }
                            catch (WebDriverException)
                            {
                                //throw new ApplicationException("There is a situation where EDGE will not load. This is highly intermittent and is still being troubleshot. Run test again.", e);
                                driver = new EdgeDriver(service, edgeOptions);
                            }

                            driver.Manage().Window.Maximize();
                            break;
                        }
                        catch (NoSuchWindowException e)
                        {
                            Console.WriteLine(e.Message);
                        }

                        if (retryCount > 10)
                        {
                            break;
                        }
                    } while (true);


                    break;
                case Browsers.Chrome:
                    ChromeOptions options = new ChromeOptions();
                    // recaptcha options which hopefully don't dork other things
                    options.AddArgument("--start-maximized");
                    //options.AddArguments("disable-infobars");
                    //options.AddArguments("--disable-extensions");

                    driver = new ChromeDriver(testConfig.DriverPath, options);
                    break;
                case Browsers.Firefox:
                    if (!String.IsNullOrEmpty(testConfig.FireFoxBinaryLocation))
                    {
                        FirefoxOptions firefoxOptions = new FirefoxOptions();
                        firefoxOptions.BrowserExecutableLocation = testConfig.FireFoxBinaryLocation;
                        driver = new FirefoxDriver(testConfig.DriverPath, firefoxOptions);

                    }
                    else
                    {
                        driver = new FirefoxDriver(testConfig.DriverPath);
                    }
                    driver.Manage().Window.Maximize();
                    break;
                default:
                    driver = new ChromeDriver(testConfig.DriverPath);
                    break;

            }
            // ReSharper disable once PossibleNullReferenceException
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);

            // send to second monitor when debugging.
            if (testConfig.IsRepositionMonitor)
            {
                driver.Manage().Window.Position = new Point(2000, 0);
            }

            driver.Manage().Window.Maximize();
            

            Driver = driver;
            loaded = true;
            try
            {
                driver.Url = this.Url;
            }
            catch (NoSuchWindowException) // for whatever reason, Edge sometimes does not load properly so Url cannot load. Error generated here. Catch and try again.
            {
                Load(Url, Browser);
            }
        }

        /// <summary>
        /// Closes this instance.
        /// </summary>
        public void Close()
        {
            if (loaded)
            {
                loaded = false;
                Driver.Close();
                Driver.Quit();
                Driver.Dispose();
            }
        }

        
        public string ScreenShot()
        {
            try
            {
                string fileName;
                if (!String.IsNullOrEmpty(outputPath))
                {
                    fileName = outputPath + "\\" + GeneralHelpers.RandomString(20) + ".png";
                }
                else
                {
                    fileName = testConfig.ResultsPath + "\\" + GeneralHelpers.RandomString(20) + ".png";
                }
                Thread.Sleep(GenericConstantHelper.LongTimeout);
                Screenshot ss = ((ITakesScreenshot) Driver).GetScreenshot();
                //Use it as you want now
                ss.SaveAsFile(fileName, ScreenshotImageFormat.Png);
                return fileName;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
