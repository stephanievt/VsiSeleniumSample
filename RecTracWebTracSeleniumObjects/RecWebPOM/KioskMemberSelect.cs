using System;
using System.Collections.ObjectModel;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using Button = RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements.Button;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    //kiosk-member-select
    public class KioskMemberSelect
    {
        private static KioskMemberSelect instance;
        private readonly By byMemberSelectList = By.XPath("//div[@id='kiosk-member-select']/div[@class='kiosk-content']/div/div[1]/div/ul");
        private readonly By byCartHeader = By.XPath("//div[@id='kiosk-cart']/div[@class='kiosk-content-header']/h1");
        private readonly By byButtonGotIt = By.XPath("//button[contains(text(), 'Got It!')]");
        private readonly By byButtonBack = By.XPath("//button[contains(text(), 'Back')]");
        private readonly By byButtonCheckout = By.XPath("//button[contains(text(), 'Checkout')]");
        private readonly By byAllSet = By.XPath("//div[@id='kiosk-checkout-finish']/div/div/h1");

        private const string cartHeaderText = "Cart";
        private const string allSet = "You're all set!";

        private KioskMemberSelect()
        {

        }

        public static KioskMemberSelect Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new KioskMemberSelect();
                }

                return instance;
            }
        }

        
        public bool IsMemberExists(string value)
        {
            IWebElement li = GetLi(value);
            if (li == null)
            {
                return false;
            }

            return true;
        }

        public void CheckoutClick()
        {
            Button btn = new Button(byButtonCheckout);
            btn.Click();
        }

        public void SelectMemeber(string value)
        {
            if (!IsMemberExists(value))
            {
                throw new ApplicationException("No member of that name exists.");
            }
            IWebElement li = GetLi(value);
            Button btn = new Button(li, By.TagName("button"));
            btn.Click();

        }

        public bool IsCartDisplayed()
        {
            Element element = new Element(byCartHeader);

            if (element.Text == cartHeaderText && element.Visible)
            {
                return true;
            }

            return false;
        }

        public void BackClick()
        {
            Button btn = new Button(byButtonBack);
            btn.Click();
        }

        public void GotItClick()
        {
            Button btn = new Button(byButtonGotIt);
            btn.Click();
        }

        public bool GotItButtonDisplayed
        {
            get
            {
                Button btn = new Button(byButtonGotIt);
                return btn.Visible;
            }
        }

        public bool IsNoMemberFoundDialogDisplayed(bool checkInitial = false)
        {
            string headerText;
            if (checkInitial)
            {
                headerText = "Member ID Not Found";
            }
            else
            {
                headerText = "No Memberships Found";
            }

            By byDialog = By.XPath("//div[@id='kiosk-message']");
            By byHeader = By.TagName("h2");
            Element dialog = new Element(byDialog);
            Element header;
            try
            {
                header = new Element(dialog.GetWebElement(), byHeader);
                if (header.Visible && header.Text == headerText)
                {
                    return true;
                }
            }
            
            catch(NoSuchElementException)
            {
                return false;  
            }
            return false;

        }

        public bool IsAllSet()
        {
            try
            {
                Element element = new Element(byAllSet);
                if (element.Text == allSet)
                {
                    return true;
                }

                return false;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        private IWebElement GetLi(string value)
        {

            Element ul = new Element(byMemberSelectList);
            IWebElement ulElement = ul.GetWebElement();
            new Element(ulElement).Highlight();
            ReadOnlyCollection<IWebElement> lis = ulElement.FindElements(By.TagName("li"));
            foreach (var li in lis)
            {
                if (li.Text == value)
                {
                    return li;
                }
            }

            return null;
        }

        public bool ChooseAMemberDisplayed
        {
            get
            {
                try
                {
                    Element ele = new Element(By.TagName("h1"));
                    if (ele.Text == "Choose a Member")
                    {
                        return true;
                    }

                    return false;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
            }
        }

        public bool MemberIdNotFoundDisplayed
        {
            get
            {
                try
                {
                    Elements ele = new Elements(By.TagName("h2"));
                    foreach (Element element in ele)
                    {

                        if (element.Text == "Member ID Not Found")
                        {
                            return true;
                        }
                    }
                    return false;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
            }
        
        }
    }
}
