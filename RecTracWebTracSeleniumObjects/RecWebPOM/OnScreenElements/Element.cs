using System;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using RecTracAutoHelpers;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    /// <summary>
    /// This is the base class that is inherited by many of the other onscreen object elements like textbox and button. It's Selenium WebElement getter has a wait for the element to become visible at acquisition improving stability.
    /// </summary>
    public class Element
    {
        protected By finder;
        protected readonly IWebElement root;
        protected IWebElement webElement;
        protected bool? ExistsOverride;
        protected int newWaitSeconds;
        private int loopCounter;
        private int singleLoopCounter;
        private bool isRefresh;

        private string formerStyle;

        public Element(By finder)
        {
            this.finder = finder;
        }

        public Element(By finder, int newWaitSeconds)
        {
            this.finder = finder;
            this.newWaitSeconds = newWaitSeconds;
        }

        public Element(IWebElement root, By finder)
        {
            this.root = root;
            this.finder = finder;
        }

        public Element(Element root, By finder)
        {
            this.root = root.GetWebElement();
            this.finder = finder;
        }

        

        public By Finder
        {
            set => finder = value;
        }


        public void Refresh()
        {
            isRefresh = true;
            GetWebElement();
        }

        public Element(IWebElement currentWebElement)
        {
            this.webElement = currentWebElement;
        }

        protected Element()
        {
            
        }

        public virtual IWebElement GetWebElement()
        {
            

            if (webElement != null && !isRefresh)
            {
                return webElement;
            }

            const int timeOut = 30;
            if (finder == null)
            {
                throw new ArgumentOutOfRangeException(@"Finder",
                    @"Must set Finder property either in constructor or with the property setter itself. Finder cannot be null.");
            }

            TimeSpan waitTime = new TimeSpan(0, 0, timeOut); 
            if (newWaitSeconds != 0) // if property for waittime is set, override
            {
                waitTime = TimeSpan.FromSeconds(newWaitSeconds);
            }

            WebDriverWait wait =
                new WebDriverWait(BrowserWindow.GetInstance().Driver, waitTime);
            int counter = 0;
            bool done = false;
            do
            {
                try
                {
                    if (root == null)
                    {
                        try
                        {
                            webElement = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(finder));
                        }

                        catch (WebDriverTimeoutException)
                        {
                            webElement = BrowserWindow.GetInstance().Driver.FindElement(finder);
                        }
                    }
                    else
                    {
                        webElement = root.FindElement(finder);
                    }

                    done = true;
                }
                catch (StaleElementReferenceException)
                {
                    loopCounter++;
                    if (loopCounter > 5)
                    {
                        throw; // rethrow exception.
                    }

                    Thread.Sleep(GenericConstantHelper.LongTimeout);
                    GetWebElement();

                }
                catch (Exception) // Do one retry on other error
                {
                    singleLoopCounter++;
                    if (singleLoopCounter > 1)
                    {
                        throw;
                    }

                    Thread.Sleep(GenericConstantHelper.MediumTimeout);
                    GetWebElement();
                }
                counter++;
                if (done | counter > 5)
                {
                    break;
                }
                
            } while (true);

            if (done)
                return webElement;
            else
            {
                throw new ApplicationException("Stale element error persists after retries.");
            }
        }

        public bool Enabled
        {
            get
            {
                if (!Visible)
                {
                    return false;
                }

                return GetWebElement().Enabled;
            }
        }

        public string Text => GetWebElement().Text;

        public void Hover()
        {
            Highlight();
            Actions action = new Actions(BrowserWindow.GetInstance().Driver);
            action.MoveToElement(GetWebElement()).Build().Perform();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Lowlight();

        }

        public bool Visible
        {
            get
            {
                try
                {
                    IWebElement getWebElement = GetWebElement();
                    return getWebElement.Displayed;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public void Click()
        {
            IWebElement element = GetWebElement();
            Highlight();
            ScrollIntoView();
            // According the Stack Overflow, firefox needs a wee second for click. We should certainly be open to 
            // different solutions.
            if (BrowserWindow.GetInstance().Browser == Browsers.Firefox)
            {
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
            }

            
            try
            {
                Lowlight();
                element.Click();
            }
            catch (StaleElementReferenceException)
            {
                GetWebElement();
                Click();
            }

            // There are some cases where there is an element blocking the clickable element. When this occurs, the following error is generated
            // but the underlying one will trigger the event. This traps the error and uses another click method.
            //catch (Exception ex) when (ex is ElementClickInterceptedException || ex is ElementNotInteractableException)
            catch(Exception)
            {
                try
                {
                    // I tried to handle these exceptions with the actions.
                    // This was yileding infinite point errors.
                    // This error is often a result of an element not painted all the way or moved
                    // to its final destination. 
                    // Trying the retrieve again before performing the click works.
                    GetWebElement();
                    Actions act = new Actions(BrowserWindow.GetInstance().Driver);
                    act.MoveToElement(GetWebElement()).Click().Build().Perform();
                    Thread.Sleep(GenericConstantHelper.MediumTimeout);
                }
                catch (StaleElementReferenceException)
                {
                    GetWebElement();
                    Click();
                }
            }


        }


        public bool Exists
        {
            get
            {
                if (ExistsOverride != null)
                {
                    return Convert.ToBoolean(ExistsOverride);
                }

                // Many sources indicate using try/catch to control program flow is not ideal. I am open to change.
                // I like this because it uses the standard find, including the wait to ensure that the page is loaded before returning
                // false.
                try
                {
                    GetWebElement();
                    return true;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
            }
        }

        public void ScrollIntoView()
        {
            IWebElement element = GetWebElement();
            IJavaScriptExecutor js = (IJavaScriptExecutor)BrowserWindow.GetInstance().Driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
            Thread.Sleep(500);
        }

        public ElementVisibility.Color BackgroundColor
        {
            get
            {
                IWebElement element = GetWebElement();
                var colorValue = element.GetCssValue("background-color");
                return ElementVisibility.GetColor(colorValue);
            }
        }

        /// <summary>  Bear in mind that changing the STYLE of an element can affect (sometimes negatively) the behavior of the element.</summary>
        public void Highlight()
        {
            IWebElement element = GetWebElement();
            formerStyle = element.GetAttribute("style");
            string js = "arguments[0].setAttribute('style', 'background: yellow; border: 2px solid red;');";
            IWebDriver driver = BrowserWindow.GetInstance().Driver;

            ((IJavaScriptExecutor)driver).ExecuteScript(js, element);
        }

        public void Lowlight()
        {
            IWebElement element = GetWebElement();
            string js = "arguments[0].setAttribute('style', '" + formerStyle + "');";
            IWebDriver driver = BrowserWindow.GetInstance().Driver;

            ((IJavaScriptExecutor)driver).ExecuteScript(js, element);
        }

        public string GetAttribute(string attribute)
        {
            IWebElement element = GetWebElement();
            return element.GetAttribute(attribute);

        }

        public Element GetChildElement(By finder)
        {
            Element newElement = new Element(this, finder);
            return newElement;
        }

        public Elements GetChildElements(By finder)
        {
            Elements wip = new Elements(this, finder);
            return wip;
        }

        public void DoubleClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Actions actions = new Actions(BrowserWindow.GetInstance().Driver);
            this.ScrollIntoView();
            this.Highlight();
            actions.DoubleClick(this.GetWebElement()).Perform();

        }

        public void RightClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Actions actions = new Actions(BrowserWindow.GetInstance().Driver);
            actions.ContextClick(this.GetWebElement()).Perform();

        }
        // Get direct parent of an element
        public Element GetParentElement()
        {
            By by = By.XPath("./..");
            IWebElement wip = this.GetWebElement().FindElement(by);
            return new Element(wip);
        }

        public Element GetParentByLevelCount(int levelUp)
        {
            Element start = this;
            Element current = new Element();
            for (int i = 0; i < levelUp; i++)
            {
                if (i == 0)
                {
                    current = start.GetParentElement();
                }
                else
                {
                    current = current.GetParentElement();
                }
            }

            return current;
        }

        public Element GetParentElement(string tag)
        {
            By by = By.XPath(".//parent::" + tag);
            IWebElement wip = this.GetWebElement().FindElement(by);
            return new Element(wip);
        }

        public Element GetAncestorElement(string tag)
        {
            By by = By.XPath("self::*/ancestor::" + tag);
            IWebElement wip = this.GetWebElement().FindElement(by);
            return new Element(wip);
        }

        public Element GetFollowingSibling(string tag)
        {
            By by = By.XPath(".//following-sibling::" + tag);
            IWebElement wip = this.GetWebElement().FindElement(by);
            return new Element(wip);

        }

        public bool HasClass(string cssClass)
        {
            string clsVal = GetAttribute("class");
            string[] splitCls = clsVal.Split(' ');

            foreach(var cls in splitCls)
            {
                if (cls == cssClass)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
