using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;
using Resulter;
using RecTracAutoHelpers;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;
using RecTracWebTracSeleniumObjects.WebTracActions;


namespace RecTracWebTracUITests.WebTracTests
{
    [TestClass]
    public class WebTracMembershipTests
    {

        public TestContext TestContext { get; set; }

        private int runId;

        TestConfig testConfig = TestConfigurator.GetConfig;

        private Session currentSession;
        private IWebTracMembershipSearch webTracMembershipSearch;
        private IWebTracTransactionComplete webTracTransactionCompletePage;
        private IWebtracShoppingCartAndCheckout webtracCartandCheck;

        [TestInitialize]
        public void ClassInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
        }

        /// <summary>  Membership purchase test for legacy WebTrac UI. <see cref="WebTracBasicMembershipPurchaseDoTest"/></summary>
        [TestMethod]

        public void WebTracLegacyBasicMembershipPurchase()
        {
            int caseId = 1648; 
            currentSession.CurrentUI = Session.UI.Legacy;
            webTracMembershipSearch = new WebTracMembershipSearch();
            webtracCartandCheck = new WebtracShoppingCartAndCheckout();
            webTracTransactionCompletePage = new WebTracModernTransactionComplete();
            WebTracBasicMembershipPurchaseDoTest(caseId);
        }

        /// <summary>  Membership purchase test for modern WebTrac UI. <see cref="WebTracBasicMembershipPurchaseDoTest"/></summary>
        [TestMethod]

        public void WebTracModernBasicMembershipPurchase()
        {
            int caseId = 1649;
            currentSession.CurrentUI = Session.UI.Modern;
            webTracMembershipSearch = new WebTracModernMembershipSearch();
            webtracCartandCheck = new WebtracShoppingCartAndCheckout();
            webTracTransactionCompletePage = new WebTracModernTransactionComplete();
            WebTracBasicMembershipPurchaseDoTest(caseId);
        }


        /// <summary>
        ///   <para>
        ///     <strong>Data Configured:</strong>
        ///   </para>
        ///   <para>Household and Pass with fee.</para>
        ///   <para>
        ///     <strong>Test Steps:</strong>
        ///   </para>
        ///   <list type="number">
        ///     <item>
        ///       <font color="#2a2a2a">LoadWebTrac</font>
        ///     </item>
        ///     <item>Login with household.</item>
        ///     <item>Load membership search.</item>
        ///     <item>Confirm membership search page is displayed.</item>
        ///     <item>Confirm expected membership is displayed in search results.</item>
        ///     <item>Add expected item to cart.</item>
        ///     <item>Confirm correct item is in the cart. (Checks that description, name and total fees matches expected values.)</item>
        ///     <item>Complete transaction.</item>
        ///     <item>Confirm transaction complete page displayed.</item>
        ///     <item>Close WebTrac.</item>
        ///     <item>Open RecTrac and login with standard credentials.</item>
        ///     <item>Navigate to household inquiry and load pass inquiry for this household.</item>
        ///     <item>Confirm membership is present in the household/pass inquiry for this household. (Checks for pass code and total amount column.)</item>
        ///     <item>Close RecTrac in standard fashion.</item>
        ///   </list>
        /// </summary>
        private void WebTracBasicMembershipPurchaseDoTest(int caseId)
        {
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            DBSetup dbs =  new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
            WebTracAuthActions webAuthActions = new WebTracAuthActions(currentSession);

            try
            {
                // Load data needed for test
                dbs.RunLoadTestData("WebTracTests\\WebTracMembershipSearchTests\\WebTracBasicMembershipPurchase");

                HouseholdInfo household = new HouseholdInfo();
                household.PrimaryFirstName = "John";
                household.PrimaryLastName = "Smith";
                household.WebTracUserName = "jsmith";
                household.WebTracPassword = "abc123";

                MembershipInfo expectedMembership = new MembershipInfo();
                expectedMembership.PassCode = "TestPassCode";
                expectedMembership.ShortDesc = "TestPassCode - Short Desc";
                expectedMembership.LongDesc = "TestPassCode - Long Desc";
                expectedMembership.Fee = "$ 50.00";

                CartItem expectedCartMembership = new CartItem();
                expectedCartMembership.Description = "TestPassCode - Short Desc";
                expectedCartMembership.Name = household.PrimaryFirstName;
                expectedCartMembership.TotalFees = "$ 50.00";

                // Go to WebTrac
                currentSession.WebtracOpenStandard();
                webAuthActions.Login(household.WebTracUserName, household.WebTracPassword);

                // Open WebTrac Membership Search
                WebtracSearchActions webSearch = new WebtracSearchActions(currentSession);
                webSearch.LoadMembershipSearch();

                // Assert the Membership Search page is displayed
                AssertionPoint assertItemSearchPage = new AssertionPoint();
                assertItemSearchPage.Short = "Membership search results page displayed";
                assertItemSearchPage.Pass = webTracMembershipSearch.Displayed;
                assertsAll.Add(assertItemSearchPage);

                // Asset correct Membership Item is displayed
                MembershipsInfo memberships = webTracMembershipSearch.GetMembershipsFromList();
                AssertionPoint assertItemSearchResult = new AssertionPoint();
                assertItemSearchResult.Short = "Membership item exists";
                assertItemSearchResult.Pass = memberships.ItemExists(expectedMembership);
                assertsAll.Add(assertItemSearchResult);

                // Add the expected item to the cart
                Console.WriteLine("Before add to cart click");
                memberships.GetItem(expectedMembership).AddToCartElement.Click();
                Console.WriteLine("After add to cart click");
                Thread.Sleep(GenericConstantHelper.MediumTimeout);

                // Asset on Shopping Cart Screen and item in cart
                AssertionPoint assertCart = new AssertionPoint();
                assertCart.Short = "Membership in cart with correct fee";
                assertCart.Pass = webtracCartandCheck.ItemOnPage(expectedCartMembership);
                assertsAll.Add(assertCart);

                // Checkout Screen
                WebtracCheckoutUIActions checkout = new WebtracCheckoutUIActions(currentSession);
                checkout.CheckOut();

                // Assert transaction complete
                AssertionPoint assertComplete = new AssertionPoint();
                assertComplete.Short = "Transaction complete";
                assertComplete.Pass = webTracTransactionCompletePage.Visible;
                assertsAll.Add(assertComplete);

                // End WebTrac Session
                currentSession.CloseBrowser();

                // Open RecTrac
                currentSession.RecTracOpenStandard();

                // Open Household Inquiry and load Pass Inquiry
                HouseholdInquiryUIActions householdInquiryAction = new HouseholdInquiryUIActions();
                householdInquiryAction.Navigate();
                householdInquiryAction.SelectHousehold(household.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                householdInquiryAction.LoadPassHistory();

                // Asset Membership is in the HH Pass Inquiry
                InquiryModuleMembershipItem.Instance.PassCodeFilter = expectedMembership.PassCode;
                AssertionPoint assertPresent = new AssertionPoint();
                assertPresent.Short = "Item present in inquiry";
                assertPresent.Pass = InquiryModuleMembershipItem.Instance.PassPresent(expectedMembership);
                assertsAll.Add(assertPresent);

                // Close RecTrac Session
                currentSession.RecTracCloseStandard();

                // Cleanup
                assertsAll.WriteRestultsContext();
                dbs.RunRemoveTestData();
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass);
                
            }


            catch (AssertFailedException) // when assertsAll.AddResultsToRestRail is immediately before Assert, the fail will already be written.
            {
                TestContext.WriteLine("Assertion fail catch block");
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                Assert.Fail(assertsAll.ToString());
            }

            catch (Exception e)
            {
                TestContext.WriteLine("Other exception catch block");
                // mark test Retest for test exception
                assertsAll.IsBlockedByException = true;
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                dbs.RunRemoveTestData();
                currentSession.CloseBrowser();
                assertsAll.WriteRestultsContext();
                TestContext.WriteLine(e.Message);
                TestContext.Write(e.StackTrace);
                Assert.Fail(e.Message, e.StackTrace);

            }
            
        }

    }
}
