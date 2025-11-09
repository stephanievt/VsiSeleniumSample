// ***********************************************************************
// Assembly         : RecTracWebTracUITests
// Author           : Stephanie Stowe
// Created          : 02-19-2020
//
// Last Modified By : Stephanie Stowe
// Last Modified On : 02-19-2020
// ***********************************************************************
// <copyright file="WebTracPageCommon.cs" company="VSI">
//     Copyright ©  2020
// </copyright>
// <summary>This is for those elements which are common across pages like Login</summary>
// ***********************************************************************

using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracPageCommon : IWebTracPageCommon
    {

        private readonly By byLoginLink = By.XPath("//a[text()='Login']");
        private readonly By bySearchTab = By.XPath("//a[text()='Search']");
        private readonly By byActivitySearchMenu = By.XPath("//a[text()='Activity Search']");
        private readonly By byTripSearchMenu = By.XPath("//a[text()='Trip Search']");
        private readonly By byVenueTicketSearchMenu = By.XPath("//a[text()='Venue Tickets']");
        private readonly By byFacilitySearchMenu = By.XPath("//a[text()='Facility Search']");
        private readonly By byRentalSearchMenu = By.XPath("//a[text()='Rental Search']");
        private readonly By byMembershipSearchMenu = By.XPath("//a[text()='Membership Search']");

        public void PersonalTrainerSearchMenuClick()
        {
            By by = By.XPath("//a[text()='Trainer Search']");
            Element mnu = new Element(by);
            mnu.Click();
        }

        public void LoginClick()
        {
            Element lnkLogin = new Element(byLoginLink);
            lnkLogin.Click();
        }

        public void SearchTabClick()
        {
            Element lnkSearch = new Element(bySearchTab);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            lnkSearch.Click();
        }

        public void ActivitySearchMenuClick()
        {
            Element lnkSearch = new Element(byActivitySearchMenu);
            lnkSearch.Click();
        }

        public void TripSearchMenuClick()
        {
            Element lnk = new Element(byTripSearchMenu);
            lnk.Click();
        }

        public void VenueTicketSearchMenuClick()
        {
            Element lnk = new Element(byVenueTicketSearchMenu);
            lnk.Click();
        }

        public void FacilitySearchMenuClick()
        {
            Element  lnk = new Element(byFacilitySearchMenu);
            lnk.Click();
        }

        public void CourtSearchMenuClick()
        {
            By by = By.XPath("//a[text()='Court Search']");
            Element lnk = new Element(by);
            lnk.Click();
        }

        public void ClickAddtoCartIfPresent()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By byAddtoCart = By.XPath("//a[starts-with(@class, 'websearch_multiselect_buttonaddtocart')]");
            Element addToCart = new Element(byAddtoCart);
            addToCart.Click();
        }

        public void TicketSearchMenuClick()
        {
            By by = By.XPath("//a[text()='Ticket Search']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void ClickContinueButtonOnAnywhere()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//input[@value='Continue']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void TeeTimeSearchMenuClick()
        {
            By by = By.XPath("//a[text()='Tee Time Search']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void LockerSearchMenuClick()
        {
            By by = By.XPath("//a[text()='Locker Search']");
            Element ele = new Element(by);
            ele.Click();
        }


        public void MembershipSearchMenuClick()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Element ele = new Element(byMembershipSearchMenu);
            ele.Click();
        }

        public void RentalItemSearchMenuClick()
        {
            Element ele = new Element(byRentalSearchMenu);
            ele.Click();
        }

        public void InventorySearchMenuClick()
        {
            By by = By.XPath("//a[text()='Merchandise Search']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void LeagueSearchMenuClick()
        {
            By by = By.XPath("//a[text()='League Search']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void ClickAddToCartIfPresent()
        {
            try
            {
                By byAddtoCart = By.XPath("//a[starts-with(@class, 'websearch_multiselect_buttonaddtocart')]");
                Element addToCart = new Element(byAddtoCart);
                addToCart.Click();
            }
            catch(NoSuchElementException)
            {
                // eat it
            }
        }
    }
}
