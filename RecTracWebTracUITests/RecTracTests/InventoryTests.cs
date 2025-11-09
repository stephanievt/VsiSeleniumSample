using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracDataSetup;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using Resulter;

namespace RecTracWebTracUITests.RecTracTests
{
    [TestClass]
    public class InventoryTests
    {
        private int runId;
        private readonly TestConfig testConfig = TestConfigurator.GetConfig;
        private DBSetup dbs;

        
        public TestContext TestContext { get; set; }


        private Session currentSession;

        [TestInitialize]
        public void TestInit()
        {
            currentSession = new Session(testConfig);
            runId = currentSession.RunIdForReleaseRun;
            dbs = new DBSetup(testConfig.SolutionPath, testConfig.ProjectName, testConfig.ProgressPath, testConfig.DatabasePath);
        }

        [TestMethod]

        public void InventoryInquiry6281262()
        {
            int caseId = 1626;

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {

                dbs.RunLoadTestData("InventoryTests\\InventoryInquiry6281262");

                string inventoryItemCode = "Logo tee";


                currentSession.CurrentUI = Session.UI.Modern;

                currentSession.RecTracOpenStandard();
                PageHome.Instance.Navigate("Inventory Inquiry");
                InquiryModuleInventory.Instance.SetInventoryCodeFilter(inventoryItemCode);
                AssertionPoint assertItemPresent = new AssertionPoint();
                assertItemPresent.Short = "Item exists for expected code";
                assertItemPresent.Pass = InquiryModuleInventory.Instance.DataTable.RowCount > 0;
                assertsAll.Add(assertItemPresent);

                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                AssertionPoint assertItemCorrect = new AssertionPoint();
                assertItemCorrect.Message = "Code found in row.";
                assertItemCorrect.Pass =
                    InquiryModuleInventory.Instance.DataTable.Rows[0].Text.StartsWith(inventoryItemCode);
                assertsAll.Add(assertItemCorrect);

                // Update panel is DISabled as appropriae for inquiry
                InquiryModuleInventory.Instance.DataTable.SelectRow(0);
                InquiryModuleInventory.Instance.DetailButtonClick();
                AssertionPoint inventoryCodeDisabled = new AssertionPoint();
                inventoryCodeDisabled.Short = "Update panel inventory code is disabled.";
                UpdatePanelPosInventory panel = new UpdatePanelPosInventory();
                inventoryCodeDisabled.Pass = !panel.IsInventoryCodeEnabled;
                assertsAll.Add(inventoryCodeDisabled);
                panel.CloseButtonClick();


                // History panel
                InquiryModuleInventory.Instance.HistoryButtonClick();
                AssertionPoint assertDetailTableExists = new AssertionPoint();
                assertDetailTableExists.Short = "Detail table exists indicating page successfully loaded.";
                assertDetailTableExists.Pass = InquiryModuleInventoryDetail.Instance.DataGrid.Exists;
                assertsAll.Add(assertDetailTableExists);


                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();

                assertsAll.WriteRestultsContext();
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

        [TestMethod]

        public void InventoryPostingBasic()
        {

            int caseId = 83;
            string dataFolder = "InventoryTests\\InventoryPostingBasic";

            // instance data
            string inventoryCode = "Pride t-shirt";
            int newCountOnHand = 189;
            string newCountOnHandS = "189.00";
            string startingCount = "123.00";


            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData(dataFolder);

                currentSession.RecTracOpenStandard();

                // check starting value. I mean, we know what it is because we set it in DBSetup.
                // But it makes the assertion sequence more clear.
                PageHome.Instance.Navigate("Inventory Inquiry");
                InquiryModuleInventory.Instance.SetInventoryCodeFilter(inventoryCode);
                AssertionPoint assertStart = new AssertionPoint();
                assertStart.Message = "Starting quantity is " + startingCount;
                assertStart.Pass = InquiryModuleInventory.Instance.QtyOnHand(0) == startingCount;
                assertsAll.Add(assertStart);
                new ModuleCommon().CloseActiveTabEntire();

                // perform posting
                InventoryPostingUIActions invent = new InventoryPostingUIActions();
                invent.Navigate();
                invent.SelectOption(InventoryPostingMain.PostingOptions.PhysicalCount);
                InventoryPostingModulePhysicalCount.Instance.SetInventoryCodeFilter(inventoryCode);
                InventoryPostingModulePhysicalCount.Instance.DataGrid.SelectRow(0);
                InventoryPostingMain.Instance.SelectButtonClick();
                InventoryPostingPhysicalCountDetail.Instance.SetNewSellQtyOneHand(newCountOnHand);
                InventoryPostingPhysicalCountDetail.Instance.ProcessButtonClick();
                new ModuleCommon().CloseActiveTabEntire();

                // check qty in inq
                PageHome.Instance.Navigate("Inventory Inquiry");
                InquiryModuleInventory.Instance.SetInventoryCodeFilter(inventoryCode);
                AssertionPoint assertCorrect = new AssertionPoint();
                assertCorrect.Message = "New quantity on hand is correct at " + newCountOnHandS;
                assertCorrect.Pass = InquiryModuleInventory.Instance.QtyOnHand(0) == newCountOnHandS;
                assertsAll.Add(assertCorrect);

                // results and cleanup
                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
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

        [TestMethod]

        public void POSInventorySale6281256()
        {
            
            int caseId = 1627;
            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {

                dbs.RunLoadTestData("InventoryTests\\POSInventorySale6281256");

                const string inventoryItem = "POSInventorySale6281256";
                string itemDescriptionCart = "SHORT " + inventoryItem + " (" + inventoryItem + ")";
                const string onHand = "5.00";
                const int onHandNum = 5;
                const string refundAmount = "$ -20.00";


                HouseholdInfo householdOne = new HouseholdInfo();
                householdOne.PrimaryFirstName = "Jane";
                householdOne.PrimaryLastName = "Doe";

                HouseholdInfo householdTwo = new HouseholdInfo();
                householdTwo.PrimaryFirstName = "Paul";
                householdTwo.PrimaryLastName = "Smith";

                currentSession.RecTracOpenStandard();

                // Select posInventory item from Global Sales
                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(householdOne.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddPosInventoryItemToCart(inventoryItem);
                // Get quantity on hand
                AssertionPoint assertQuantityOnHand = new AssertionPoint();
                assertQuantityOnHand.Short = "Quantity on hand is correct.";
                assertQuantityOnHand.ExpectedValue = onHand;
                assertQuantityOnHand.Pass = (gsActions.InventoryOnHand == onHand);
                assertsAll.Add(assertQuantityOnHand);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // Household inventory inquiry to check.
                HouseholdUIActions hhActions = new HouseholdUIActions();
                hhActions.NavigateInquiry();
                hhActions.SelectHousehold(householdOne.PrimaryLastName);
                HouseholdInquiryUIActions inq = new HouseholdInquiryUIActions();
                inq.LoadInventoryHistory();
                AssertionPoint assertHouseholdInventoryInq = new AssertionPoint();
                assertHouseholdInventoryInq.Short = "Inventory item exists in Inquiry grid.";
                assertHouseholdInventoryInq.Pass = inq.IsExists(inventoryItem);
                assertsAll.Add(assertHouseholdInventoryInq);
                new ModuleCommon().CloseActiveTabEntire();

                // check inventory inquiry for reduction in quantity on hand
                PosInventoryUIActions inv = new PosInventoryUIActions();
                inv.Navigate();
                AssertionPoint assertDecrimentQty = new AssertionPoint();
                assertDecrimentQty.Short = "Quantity on hand decrimented after sale.";
                inv.IsExists(inventoryItem);
                string qty = inv.QuantityOnHand;
                int qtyNum = Convert.ToInt32(Math.Floor(Convert.ToDouble(qty)));
                assertQuantityOnHand.Pass = (qtyNum == onHandNum - 1);
                assertsAll.Add(assertQuantityOnHand);
                new ModuleCommon().CloseActiveTabEntire();

                // Add to cart by upc scan
                gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(householdTwo.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                GlobalSalesPageMain.Instance.PosInventoryTabClick();
                GlobalSalesPageMain.Instance.SetItemOrUpcScan(inventoryItem);

                // check cart
                AssertionPoint cartDescription = new AssertionPoint();
                GlobalSalesPageMain.Cart cartDataOnScreen = GlobalSalesPageMain.Instance.GetCartDataFirstRow();
                cartDescription.Short = "Inventory item description correct in cart.";
                cartDescription.Pass = (cartDataOnScreen.Description == itemDescriptionCart);
                assertsAll.Add(cartDescription);
                AssertionPoint cartName = new AssertionPoint();
                cartName.Short = "The name in the cart is correct.";
                cartName.Pass = (cartDataOnScreen.FirstName == householdTwo.PrimaryFirstName);
                assertsAll.Add(cartName);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();


                // check inventory inquiry for reduction in quantity on hand
                inv = new PosInventoryUIActions();
                inv.Navigate();
                AssertionPoint assertDecrimentQty2 = new AssertionPoint();
                assertDecrimentQty2.Short = "Quantity on hand decrimented after sale (second sale).";
                inv.IsExists(inventoryItem);
                qty = inv.QuantityOnHand;
                qtyNum = Convert.ToInt32(Math.Floor(Convert.ToDouble(qty)));
                assertQuantityOnHand.Pass = (qtyNum == onHandNum - 2);
                assertsAll.Add(assertQuantityOnHand);
                new ModuleCommon().CloseActiveTabEntire();

                gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                AssertionPoint assertRefund = new AssertionPoint();
                assertRefund.Short = "Refund successful.";
                gsActions.SelectHousehold(householdOne.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.InventoryQuantity = -1;
                gsActions.AddPosInventoryItemToCart(inventoryItem);
                // check cart for refund amount
                cartDataOnScreen = GlobalSalesPageMain.Instance.GetCartDataFirstRow();
                assertRefund.Pass = (cartDataOnScreen.TotalAmount == refundAmount);
                assertsAll.Add(assertRefund);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                // check inventory inquiry for reduction in quantity on hand
                inv = new PosInventoryUIActions();
                inv.Navigate();
                AssertionPoint assertIncremetQtyOnRefund = new AssertionPoint();
                assertIncremetQtyOnRefund.Short = "Quantity on hand incremented after refund.";
                inv.IsExists(inventoryItem);
                qty = inv.QuantityOnHand;
                qtyNum = Convert.ToInt32(Math.Floor(Convert.ToDouble(qty)));
                assertIncremetQtyOnRefund.Pass = (qtyNum == onHandNum - 1);
                assertsAll.Add(assertIncremetQtyOnRefund);
                new ModuleCommon().CloseActiveTabEntire();


                currentSession.RecTracCloseStandard();
                dbs.RunRemoveTestData();

                assertsAll.WriteRestultsContext();
                Assert.IsTrue(assertsAll.Pass, "All assertion points pass.");
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                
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

        
        [TestMethod]

        public void POSServicePurchase6281255()
        {


            int caseId = 1628;
            string dataFolder = "InventoryTests\\POSServicePurchase6281255";

            AssertionPoints assertsAll = new AssertionPoints(testConfig.IsDebug, TestContext);
            try
            {
                dbs.RunLoadTestData(dataFolder);
                

                string itemGift = "CleanTheStuff";
                string itemMisc = "MiscType";
                string itemGiftDescriptionCart = "ZZDefault Service Item (CleanTheStuff)";
                string itemMiscDescriptionCart = "ZZDefault Service Item(MiscType)";
                string totalAmount = "$ 20.00";

                currentSession.RecTracOpenStandard();

                GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
                HouseholdInfo householdInfo = new HouseholdInfo();
                householdInfo.PrimaryFirstName = "Will";
                householdInfo.PrimaryLastName = "Smith";

                // Gift certificate type

                #region gift certificate type

                gsActions.Navigate();
                gsActions.SelectHousehold(householdInfo.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddPosServiceItemToCart(itemGift);

                //Check cart
                AssertionPoint assertCartDescription = new AssertionPoint();
                GlobalSalesPageMain.Cart cartDataOnScreen = GlobalSalesPageMain.Instance.GetCartDataFirstRow();
                assertCartDescription.Short = "Item description correct in cart.";
                assertCartDescription.Pass = (cartDataOnScreen.Description == itemGiftDescriptionCart);
                assertsAll.Add(assertCartDescription);
                AssertionPoint assertCartName = new AssertionPoint();
                assertCartName.Short = "The name in the cart is correct.";
                assertCartName.Pass = (cartDataOnScreen.FirstName == householdInfo.PrimaryFirstName);
                assertsAll.Add(assertCartName);
                AssertionPoint assertCartFee = new AssertionPoint();
                assertCartFee.Short = "Fee is correct in cart.";
                assertCartFee.Pass = (cartDataOnScreen.TotalAmount == totalAmount);
                assertsAll.Add(assertCartFee);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                HouseholdInquiryUIActions householdInquiryUi = new HouseholdInquiryUIActions();
                householdInquiryUi.Navigate();
                householdInquiryUi.SelectHousehold(householdInfo.PrimaryLastName,
                    HouseholdInfo.LookupType.HouseholdLastName);
                householdInquiryUi.LoadPosServiceItemHistory();
                AssertionPoint assertHouseholdInq = new AssertionPoint();
                assertHouseholdInq.Short = "Item found in household inquiry";
                assertHouseholdInq.Pass = InquiryModulePosServiceItem.Instance.IsExists(itemGift);
                assertsAll.Add(assertHouseholdInq);
                new ModuleCommon().CloseActiveTabEntire();

                #endregion

                #region Misc type

                gsActions = new GlobalSalesUIActions();
                gsActions.Navigate();
                gsActions.SelectHousehold(householdInfo.PrimaryLastName, HouseholdInfo.LookupType.HouseholdLastName);
                gsActions.AddPosServiceItemToCart(itemMisc);

                //Check cart
                AssertionPoint assertMiscCartDescription = new AssertionPoint();
                cartDataOnScreen = GlobalSalesPageMain.Instance.GetCartDataFirstRow();
                assertMiscCartDescription.Short = "Misc Item description correct in cart.";
                assertMiscCartDescription.Pass = (cartDataOnScreen.Description == itemMiscDescriptionCart);
                assertsAll.Add(assertCartDescription);
                AssertionPoint assertMiscCartName = new AssertionPoint();
                assertMiscCartName.Short = "The name in the cart is correct.";
                assertMiscCartName.Pass = (cartDataOnScreen.FirstName == householdInfo.PrimaryFirstName);
                assertsAll.Add(assertCartName);
                AssertionPoint assertMiscCartFee = new AssertionPoint();
                assertMiscCartFee.Short = "Fee is correct in cart.";
                assertMiscCartFee.Pass = (cartDataOnScreen.TotalAmount == totalAmount);
                assertsAll.Add(assertCartFee);
                gsActions.PayCode = GlobalSalesPaymentPage.PayCodes.Cash;
                gsActions.CompleteSale();
                new ModuleCommon().CloseActiveTabEntire();

                householdInquiryUi = new HouseholdInquiryUIActions();
                householdInquiryUi.Navigate();
                householdInquiryUi.LoadPosServiceItemHistory();
                AssertionPoint assertMiscHouseholdInq = new AssertionPoint();
                assertMiscHouseholdInq.Short = "Item found in household inquiry";
                assertMiscHouseholdInq.Pass = InquiryModulePosServiceItem.Instance.IsExists(itemMisc);
                assertsAll.Add(assertHouseholdInq);

                #endregion


                currentSession.RecTracCloseStandard();

                dbs.RunRemoveTestData();
                assertsAll.WriteRestultsContext();
                
                assertsAll.AddResultsToTestRail(runId, caseId, TestContext.TestName);
                Assert.IsTrue(assertsAll.Pass, assertsAll.ToString());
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
