using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;
using RecTracWebTracSeleniumObjects.WebTracActions;
using Resulter;


namespace RecTracWebTracUITests.WebTracTests
{
    [TestClass]
    public class WebTracInventoryTests
    {

        public TestContext TestContext { get; set; }

        private int runId;
        TestConfig testConfig = TestConfigurator.GetConfig;

        private Session currentSession;
        private IWebTracInventorySearch webTracInventorySearch;
        private IWebTracTransactionComplete webTracTransactionCompletePage;
        private IWebTracPreAddToCart webTracPreAddToCartPage;
        private IWebtracShoppingCartAndCheckout webtracCartandCheck;

        [TestInitialize]
        public void ClassInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;

        }

        /// <summary>
        /// Basic inventory purchase for legacy WebTrac UI. <see cref="WebTracBasicInventoryPurchaseDoTest"/>
        /// </summary>
        [TestMethod]

        public void WebTracLegacyBasicInventoryPurchase()
        {
            int caseId = 1645;
            currentSession.CurrentUI = Session.UI.Legacy;
            webTracInventorySearch = new WebTracInventorySearchPage();
            webTracPreAddToCartPage = new WebTracPreAddToCart();
            webtracCartandCheck = new WebtracShoppingCartAndCheckout();
            webTracTransactionCompletePage = new WebTracTransactionComplete();
            WebTracBasicInventoryPurchaseDoTest(caseId);
        }

        /// <summary>
        /// Basic inventory purchase for modern WebTrac UI. <see cref="WebTracBasicInventoryPurchaseDoTest"/>
        /// </summary>
        [TestMethod]

        public void WebTracModernBasicInventoryPurchase()
        {
            int caseId = 1644;
            currentSession.CurrentUI = Session.UI.Modern;
            webTracInventorySearch = new WebTracModernInventorySearch();
            webTracPreAddToCartPage = new WebTracModernPreAddToCart();
            webtracCartandCheck = new WebtracShoppingCartAndCheckout();
            webTracTransactionCompletePage = new WebTracModernTransactionComplete();
            WebTracBasicInventoryPurchaseDoTest(caseId);
        }

        /// <summary>
        ///   <para>
        ///     <strong>Data:</strong>
        ///   </para>
        ///   <para>A household and an inventory item. See top of code for variables with exact data values.</para>
        ///   <para>
        ///     <strong>Test Steps:</strong>
        ///   </para>
        ///   <list type="number">
        ///<item>Open WebTrac and login with household.</item>
        ///<item>Load inventory search.</item>
        ///<item>Confirm inventory search result page is displayed.</item>
        ///<item>Confirm expected item is shown in search results. (Match by short description and long description.)</item>
        ///<item>Add item to card.</item>
        ///<item>Confirm item correct in card, including fee.</item>
        ///<item>Checkout and complete sale.</item>
        ///<item>Confirm transaction complete page displayed.</item>
        ///<item>Open RecTrac and navigate to household inquiry.Load inventory history for household.</item>
        ///<item>Confirm item is present in inventory history.</item>
        ///   </list>
        /// </summary>
        private void WebTracBasicInventoryPurchaseDoTest(int caseId)
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);

            try
            {

                // Load data needed for test
                dbs.RunLoadTestData("WebTracTests\\WebTracInventoryTests\\WebTracBasicInventoryPurchase");

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "John";
                household.PrimaryLastName = "Doe";
                household.WebTracUserName = "jdoe";
                household.WebTracPassword = "abc";

                InventoryInfo expectedInventory = new InventoryInfo();
                expectedInventory.InventoryCode = "testitem";
                expectedInventory.ShortDesc = "test item short desc";
                expectedInventory.LongDesc = "test item long desc";
                expectedInventory.Fee = "$ 5.00";

                // Go to WebTrac
                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadInventorySearch();

                // assert that the search page is displayed
                AssertionPoint assertItemSearchPage = new AssertionPoint();
                assertItemSearchPage.Short = "Inventory search results page displayed";
                assertItemSearchPage.Pass = webTracInventorySearch.Displayed;
                assertsAll.Add(assertItemSearchPage);

                // assert that correct item is shown
                InventoryItemsInfo actualInventoryItems = webTracInventorySearch.GetInventoryItemsFromList();
                AssertionPoint assertInventory = new AssertionPoint();
                assertInventory.Short = "Inventory item exists";
                assertInventory.Pass = actualInventoryItems.InventoryExists(expectedInventory);
                assertsAll.Add(assertInventory);

                // Add to cart and pre add to cart
                actualInventoryItems[0].ClickableOnPage.Click();
                webTracPreAddToCartPage.ContinueButtonClick();

                // assert shopping cart details
                CartItems items = webtracCartandCheck.ItemsOnPage();
                AssertionPoint assertCart = new AssertionPoint();
                assertCart.Short = "Item in cart with correct fee";
                assertCart.Pass = items[0].Description.StartsWith(expectedInventory.ShortDesc) && items[0].Name == household.PrimaryFirstName && items[0].TotalFees == expectedInventory.Fee;
                assertsAll.Add(assertCart);

                // Checkout
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);
                checkout.HomePhone = "8025551212";
                checkout.CheckOut();

                // assert transaction complete
                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Short = "Transaction complete";
                assertComplete.Pass = webTracTransactionCompletePage.Visible;
                assertsAll.Add(assertComplete);

                currentSession.CloseBrowser();

                // Go to RecTrac
                currentSession.RecTracOpenStandard();

                // Household inquiry to demonstrate
                HouseholdInquiryUIActions houseInqAct = new HouseholdInquiryUIActions();
                houseInqAct.Navigate();
                houseInqAct.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                houseInqAct.LoadInventoryHistory();

                // assert presence of item
                InquiryModuleHouseholdInventoryItem.Instance.InventoryItemFilter.SetText(expectedInventory.InventoryCode);
                By byCellToSearch = By.XPath("//td[@data-property='sadetail_filelinkcode1']");
                AssertionPoint assertPresent = new AssertionPoint();
                assertPresent.Short = "Item present in inquiry";
                assertPresent.Pass = InquiryModuleHouseholdInventoryItem.Instance.DataTable.IsItemExists(byCellToSearch, expectedInventory.InventoryCode);
                assertsAll.Add(assertPresent);

                currentSession.RecTracCloseStandard();
                
                assertsAll.WriteRestultsContext();

                dbs.RunRemoveTestData();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
            }

            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                // mark test Retest for test exception
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail();

            }
            
        }

    }
}
