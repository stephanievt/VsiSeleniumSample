using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernPageCommon : IWebTracPageCommon
    {
        
        public void LoginClick()
        {
            //login.html
            By by = By.XPath("//a[contains(@href, 'login.html')]");
            Element ele = new Element(by);
            ele.Click();
        }

        public void PersonalTrainerSearchMenuClick()
        {
            By by = By.XPath("//span[text()='Trainer Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }

        public void LockerSearchMenuClick()
        {
            By by = By.XPath("//span[text()='Locker Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();

        }

        public void SearchTabClick()
        {
            By by = By.XPath("//span[text()='Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();

        }

        public void TeeTimeSearchMenuClick()
        {
            By by = By.XPath("//span[text()='Tee Time Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }

        public void ActivitySearchMenuClick()
        {
            By by = By.XPath("//span[text()='Activity Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }

        public void TripSearchMenuClick()
        {
            By by = By.XPath("//span[text()='Trip Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }

        public void TicketSearchMenuClick()
        {
            By by = By.XPath("//span[text()='Ticket Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();

        }

        public void VenueTicketSearchMenuClick()
        {
            By by = By.XPath("//span[text()='Venue Tickets']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }


        public void CourtSearchMenuClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//span[text()='Court Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();

        }
        public void FacilitySearchMenuClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//span[text()='Facility Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }

        public void RentalItemSearchMenuClick()
        {
            By by = By.XPath("//span[text()='Rental Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }

        public void InventorySearchMenuClick()
        {
            By by = By.XPath("//span[text()='Merchandise Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }
		
        public void MembershipSearchMenuClick()
        {
            By by = By.XPath("//span[text()='Membership Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }

        public void ClickAddToCartIfPresent()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            try
            {
                By by = By.XPath("//span[text()='Add To Cart']//parent::button");
                Button btn = new Button(by);
                btn.Click();
            }
            catch(NoSuchElementException)
            {
                // eat it
            }
        }

        public void ClickAddtoCartIfPresent()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            try
            {
                By by = By.XPath("//span[text()='Add To Cart']//parent::button");
                Button btn = new Button(by);
                btn.Click();
            }
            catch(NoSuchElementException)
            {
                // eat it
            }
        }

        public void ClickContinueButtonOnAnywhere()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//button[contains(text(), 'Continue')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public void LeagueSearchMenuClick()
        {
            By by = By.XPath("//span[text()='League Search']//parent::span//parent::a");
            Element ele = new Element(by);
            ele.Click();
        }
    }
}
