using System;
using System.Collections.Generic;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using Button = RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements.Button;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public partial class GlobalSalesPageMain
    {
        private static GlobalSalesPageMain instance;

        private static readonly By byLookupText = By.XPath("//input[@name ='globalsaleslookup_lookupfillin']");
        private static readonly By byLookupTypeButton = By.XPath("//button[@title='Lookup']");

        private static readonly By byFilterFirstNameText =
            By.XPath("//input[contains(@name, 'filter_sahousehold_firstname')]");

        private static readonly By byFilterRentalItemText =
            By.XPath("//input[contains(@name, 'filter_rnrentalitem_rentalitemcode')]");

        private static readonly By bySelectButton =
            By.XPath("//button[starts-with(@id, 'globalsaleslookup_buttonselect')]");

        private static readonly By byPaymentButton =
            By.XPath("//button[starts-with(@id, 'globalsalesarea_buttonpayment')]/span");

        private static readonly By byStandardPassTab = By.XPath("//a[text()='Standard Pass']");
        private static readonly By byPosInventoryTab = By.XPath("//a[text()='POS Inventory']");

        private static readonly By byPassDataTable =
            By.XPath("//table[starts-with(@id, 'globalsalesarea_pmdatagrid')]");

        private static readonly By byInventoryDataTable =
            By.XPath("//table[starts-with(@id, 'globalsalesarea_psidatagrid')]");

        private static readonly  By byRentalItemDataTable = By.XPath("//table[starts-with(@id, 'globalsalesarea_rndatagrid')]");

        private static readonly By byPassCodeFilterText =
            By.XPath("//input[contains(@name, 'filter_pmpass_passcode')]");

        private static readonly By byInventoryCodeFilterText =
            By.XPath("//input[contains(@name, 'filter_psinventory_inventorycode')]");

        private static readonly By byAddtoCartButton =
            By.XPath("//button[starts-with(@id, 'globalsalesarea_buttonaddtocart')]");

        private static readonly By byHouseholdLookupResultsTable =
            By.XPath("//table[starts-with(@id, 'globalsaleslookup_hhdatagridby')]");

        private static readonly By byItemEnterorScan = By.XPath("//input[@name='globalsalesarea_psiscandata']");
        private static readonly By byInventoryQuantity = By.XPath("//input[@name='globalsalesarea_psiitemquantity']");

        private static readonly By bySkipButton =
            By.XPath("//button[starts-with(@id, 'globalsaleslookup_buttongroupskip')]");

        private static readonly By byInternalHouseholdMenu = By.XPath("//button[@title='Internal Household']");
        private static readonly By bySkipHouseholddMenu = By.XPath("//button[@title='Skip Household Lookup']");

        private GlobalSalesPageMain()
        {

        }

        public void SetInternalHousehold()
        {
            Button btnSkip = new Button(bySkipButton);
            btnSkip.Click();
            Button btnInt = new Button(byInternalHouseholdMenu);
            btnInt.Click();
        }

        public void SkipHouseholdSelect()
        {
            Button btnSkip = new Button(bySkipButton);
            btnSkip.Click();
            Button btnSkipHouse = new Button(bySkipHouseholddMenu);
            btnSkipHouse.Click();

        }

        public static GlobalSalesPageMain Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesPageMain();
                }

                return instance;
            }
        }

        public void SetLookupText(string value)
        {
            Textbox txt = new Textbox(byLookupText);
            txt.SetText(value);
        }

        public void SetLookupType(HouseholdInfo.LookupType lookupType)
        {
            Elements btnLookups = new Elements(byLookupTypeButton);
            foreach (var currentButton in btnLookups)
            {
                if (currentButton.Visible)
                {
                    currentButton.Click();
                    break;
                }
            }
            
            By byToSelect = null;
            switch (lookupType)
            {
                case HouseholdInfo.LookupType.HouseholdLastName:
                    byToSelect = By.XPath("//button[@title='Household Last Name']");
                    break;

                case HouseholdInfo.LookupType.HouseholdNumber:
                    byToSelect = By.XPath("//button[@title='Household Number']");
                    break;
            }

            Button btn = new Button(byToSelect);
            btn.Click();
        }

        public void SetFirstNameFilterText(string value)
        {
            Textbox txt = new Textbox(byFilterFirstNameText);
            txt.SetText(value, Textbox.KeyToPress.Enter);

        }

        public void SelectHousehold()
        {
            if (BrowserWindow.GetInstance().Browser == Browsers.Edge)
            {
                Table tableResults = new Table(byHouseholdLookupResultsTable);
                Element row = tableResults.Row(1);
                tableResults.SelectRow(1);

                row.Highlight();
                row.Lowlight();

                row.DoubleClick();
                Thread.Sleep(GenericConstantHelper.LongTimeout);

            }
            else
            {
                Button btn = new Button(bySelectButton);
                btn.Refresh();
                btn.Click();
            }
        }

        public void TripTabClick()
        {
            By by = By.XPath("//a[text()='Trip']");
            Element ele = new Element(by);
            ele.Click();

        }
        public void FacilityTabClick()
        {
            By by = By.XPath("//a[text()='Facility']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void ContractsTabClick()
        {
            By by = By.XPath("//a[text()='Contracts']");
            Element ele = new Element(by);
            ele.Click();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);

        }
        public void StandardPassTabClick()
        {
            Element ele = new Element(byStandardPassTab);
            ele.Click();
        }

        public void PunchPassTabClick()
        {
            By by = By.XPath("//a[text()='Punch Pass']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void PosTicketTabClick()
        {
            By by = By.XPath("//a[text()='POS Ticket']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void BackButtonClick()
        {
            By by = By.XPath("//button[@title='<< Back']");
            Button btn = new Button(by);
            btn.Click();
            Thread.Sleep(GenericConstantHelper.MediumTimeout); // make sure the page has a chance to refresh
        }

        public void RentalItemTabClick()
        {
            By by = By.XPath("//a[text()='Rental Item']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void PurchaseHistoryTabClick()
        {
            // I don't see any value in declaring these BY objects at the class level anymore. Testing out 
            // before deciding to move them to the method that they are used in.
            By by = By.XPath("//a[text()='Purchase History']");
            Element ele = new Element(by);
            ele.ScrollIntoView();
            ele.Click();
        }

        public void PosServiceTabClick()
        {
            By by = By.XPath("//a[text()='POS Service']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void PosInventoryTabClick()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Element ele = new Element(byPosInventoryTab);
            ele.Click();
        }

        public void SelectTrip(string tripCode)
        {
            TripTabClick();
            By by = By.XPath("//input[contains(@name, 'filter_tptrip_tripcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(tripCode, Textbox.KeyToPress.Tab);


            By byTable = By.XPath("//table[starts-with(@id, 'globalsalesarea_tpdatagrid')]");
            Table tableFacility = new Table(byTable);
            tableFacility.SelectRow(1);

        }
        public void SelectFacility(FacilityInfo facility)
        {

            Textbox txtFacilityClassFilter = new Textbox(By.XPath("//input[contains(@name, 'filter_frfacility_facilityclass')]"));
            txtFacilityClassFilter.SetText(facility.FacilityClassification, Textbox.KeyToPress.Enter);

            Textbox txtFacilityLocationFilter = new Textbox(By.XPath("//input[contains(@name, 'filter_frfacility_facilitylocation')]"));
            txtFacilityLocationFilter.SetText(facility.FacilityLocation, Textbox.KeyToPress.Enter);

            Textbox txtFacilityCodeFilter = new Textbox(By.XPath("//input[contains(@name, 'filter_frfacility_facilitycode')]"));
            txtFacilityCodeFilter.SetText(facility.FacilityCode, Textbox.KeyToPress.Enter);

            By byTable = By.XPath("//table[starts-with(@id, 'globalsalesarea_frdatagrid')]");
            Table tableFacility = new Table(byTable);
            tableFacility.SelectRow(1);

        }

        public void SelectStandardPass(string passCode)
        {
            Textbox txtPassCodeFilter = new Textbox(byPassCodeFilterText);
            txtPassCodeFilter.SetText(passCode, Textbox.KeyToPress.Enter);
            Table tablePass = new Table(byPassDataTable);
            tablePass.SelectRow(1);

        }

        public void SelectPunchPass(string passCode)
        {
            By by = By.XPath("//input[contains(@name, 'filter_pmpass_passcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(passCode, Textbox.KeyToPress.Enter);
            by = By.XPath("//table[starts-with(@id, 'globalsalesarea_pmpunchdatagrid')]");
            Table tablePass = new Table(by);
            tablePass.SelectRow(1);
        }

        public void SelectRentalItem(string itemCode)
        {
            Textbox txt = new Textbox(byFilterRentalItemText);
            txt.SetText(itemCode, Textbox.KeyToPress.Enter);
            Table tbl = new Table(byRentalItemDataTable);
            tbl.SelectRow(1);
        }


        public void SelectPosInventoryItem(string item)
        {
            Textbox txt = new Textbox(byInventoryCodeFilterText);
            txt.SetText(item, Textbox.KeyToPress.Enter);
            Table tblInventory = new Table(byInventoryDataTable);
            tblInventory.SelectRow(1);
        }

        public void AddToCartButtonClick()
        {
            Button btn = new Button(byAddtoCartButton);
            btn.ScrollIntoView();
            btn.Click();
        }
        public void ContinueButtonClick()
        {
            By byContinueButton = By.XPath("//button[@title='Continue']");
            Button btn = new Button(byContinueButton);
            btn.Click();
        }

        public void PaymentButtonClick()
        {
            Button btn = new Button(byPaymentButton);
            btn.Click();
        }

        public string GetInventoryQuantityOnHand(string item)
        {
            SelectPosInventoryItem(item);
            By byQuantity = By.XPath("//td[@data-property='psinventory_quantityonhand']/div/span");
            Element eleQuantity = new Element(byQuantity);
            return eleQuantity.Text;
        }

        public void SetItemOrUpcScan(string value)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Textbox txt = new Textbox(byItemEnterorScan);
            txt.SetText(value, Textbox.KeyToPress.Enter); // enter key performs add to cart
        }

        public Cart GetCartDataFirstRow()
        {
            By byCartTable = By.XPath("//table[starts-with(@id, 'globalsalesarea_detaildatagrid')]");
            By byDescriptionCellData = By.XPath(".//td[@data-property='sadetail_description']/div");
            By byFirstNameCellData = By.XPath("//td[@data-property='sadetail_firstname']/div");
            By byTotalAmountCellData = By.XPath("//td[@data-property='sadetail_totalamount']/div");
            By byTotalDue = By.XPath("//td[@data-property='sadetail_totaldue2']/div");

            Table tblCart = new Table(byCartTable);

            Cart currentCart = new Cart();
            Element desc = new Element(tblCart, byDescriptionCellData);
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            currentCart.Description = desc.Text;

            Element name = new Element(byFirstNameCellData);
            currentCart.FirstName = name.Text;

            Element total = new Element(byTotalAmountCellData);
            currentCart.TotalAmount = total.Text;

            Element totalDue = new Element(byTotalDue);
            currentCart.TotalDue = totalDue.Text;

            return currentCart;
        }

        public List<Cart> GetAllCartData()
        {
            List<Cart>allCartData = new List<Cart>();
            By byCartTableBody = By.XPath("//table[starts-with(@id, 'globalsalesarea_detaildatagrid')]/tbody");
            By byDescriptionCellData = By.XPath(".//td[@data-property='sadetail_description']/div");
            By byFirstNameCellData = By.XPath("//td[@data-property='sadetail_firstname']/div");
            By byTotalAmountCellData = By.XPath("//td[@data-property='sadetail_totalamount']/div");

            Table cartTable = new Table(byCartTableBody);
            Elements rows = new Elements(cartTable, By.TagName("tr"));
            
            foreach (Element row in rows)
            {
                Cart newCart = new Cart();
                Element wip = new Element(row, byDescriptionCellData);
                newCart.Description = wip.Text;
                wip = new Element(row, byFirstNameCellData);
                newCart.FirstName = wip.Text;
                wip = new Element(row, byTotalAmountCellData);
                newCart.TotalAmount = wip.Text;
                allCartData.Add(newCart);
            }
            return allCartData;
        }
    


        public void SetInventoryQuantity(int quantity)
        {

            Textbox txt = new Textbox(byInventoryQuantity);
            txt.SetText(quantity.ToString());
        }

        private string GetHeaderText()
        {
            By by = By.TagName("h1");
            Element ele = new Element(by);
            return ele.Text;
        }
        public string LeftHandPageHeaderHousehold
        {
            get
            {
                string wip = GetHeaderText();
                string[] wips = wip.Split(new[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                return wips[0];
            }
        }

        public string RightHandPageHeaderContract
        {
            get
            {
                string wip = GetHeaderText();
                string[] wips = wip.Split(new[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                
                if (wips.Length == 1)
                {
                    return string.Empty;
                }
                return wips[1];

            }
        }


    }
}
