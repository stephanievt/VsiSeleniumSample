using System;
using System.Globalization;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    //This page is not CURRENTLY in use. I (Stephanie) deleted a really bloated and not functional test which referred
    // to this page. The page code still works great.
    public class InventoryPostingPostReceivingsPOMatchPage
    {
        private static InventoryPostingPostReceivingsPOMatchPage instance;

        private InventoryPostingPostReceivingsPOMatchPage()
        {

        }

        public static InventoryPostingPostReceivingsPOMatchPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InventoryPostingPostReceivingsPOMatchPage();
                }

                return instance;
            }
        }
        public Table PostingItemsDataGrid
        {
            get
            {
                By by = By.XPath("//table[contains(@aria-describedby,'inventoryposting_datagridposting')]");
                return new Table(by);
            }
        }

        public void SetPostongOptionFilter(string text)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//select[@name='inventoryposting_postingoption']/following-sibling::input");
            Textbox txt = new Textbox(by);
            txt.SetText(text, Textbox.KeyToPress.Enter);

        }

        public bool DefaultDateFilterExist
        {
            get
            {
                By by = By.XPath("//input[contains(@id,'inventoryposting_defaultdate')]");
                Textbox txt = new Textbox(by);
                return txt.Exists && txt.Visible;
            }
        }

        public bool PONumberFilterExist
        {
            get
            {
                By by = By.XPath("//input[contains(@id,'inventoryposting_pomatch')]");
                Textbox txt = new Textbox(by);
                return txt.Exists && txt.Visible;
            }
        }

        public bool InvoiceNumberFilterExist
        {
            get
            {
                By by = By.XPath("//input[contains(@id,'inventoryposting_invoicenumber')]");
                Textbox txt = new Textbox(by);
                return txt.Exists && txt.Visible;
            }
        }

        public bool ShippingCostFilterExist
        {
            get
            {
                By by = By.XPath("//input[contains(@id,'inventoryposting_shippingcost')]");
                Textbox txt = new Textbox(by);
                return txt.Exists && txt.Visible;
            }
        }

        public bool DiscountFilterExist
        {
            get
            {
                By by = By.XPath("//input[contains(@id,'inventoryposting_discount')]");
                Textbox txt = new Textbox(by);
                return txt.Exists && txt.Visible;
            }
        }

        public bool ReceivePayFilterExist
        {
            get
            {
                By by = By.XPath("//input[contains(@id,'inventoryposting_receivepay')]");
                Textbox txt = new Textbox(by);
                return txt.Exists && txt.Visible;
            }
        }

        public bool VendorCodeFilterExist
        {
            get
            {
                By by = By.XPath("//input[contains(@id,'inventoryposting_vendorcode')]");
                Textbox txt = new Textbox(by);
                return txt.Exists && txt.Visible;
            }
        }

        public void DefaultDateFilterSet(DateTime date)
        {
            By by = By.XPath("//input[contains(@id,'inventoryposting_defaultdate')]");
            Textbox txt = new Textbox(by);
            txt.SetText(date.ToString(CultureInfo.InvariantCulture), Textbox.KeyToPress.Enter);
        }
        
        public void PONumberFilterSet(string text)
        {
            // sleep briefly to make sure lement is interactable
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By by = By.XPath("//input[contains(@id,'inventoryposting_pomatch')]");
            Textbox txt = new Textbox(by);
            txt.SetText(text, Textbox.KeyToPress.Enter);
        }

        public void ProcessPOButtonClick()
        {
            By by = By.XPath("//button[@title='Process PO']");
            Element btn = new Element(by);
            btn.Click();
        }

        public void SetPurchaseQtyReceivedFilter(string text)
        {
            By by = By.XPath("//input[contains(@id,'inventorypostingpomatch_purchaseqty') and not(contains(@id,'onorder'))]");
            Textbox txt = new Textbox(by);
            txt.SetText(text, Textbox.KeyToPress.Enter);
        }

        

        public void ProcessButtonClick()
        {
            By by = By.XPath("//button[contains(@id,'inventorypostingpomatch_buttonprocess')]");
            Element btn = new Element(by);
            btn.Click();
        }

        public void SelectButtonClick()
        {
            By by = By.XPath("//button[contains(@id,'buttonselectpomatch')]");
            Element btn = new Element(by);
            btn.Click();
        }

        public void PostPONumberButtonCick()
        {
            By by = By.XPath("//button[@title='Post PO Number']");
            Element btn = new Element(by);
            btn.Click();
        }

        public void ReportButtonCick()
        {            
            By by = By.XPath("//button[contains(@id,'buttonreport')]");
            Elements el = new Elements(by);
            foreach (Element e in el)
            {
                if (e.Visible)
                {
                    e.Click();
                    break;
                }
            }
        }

        public void CloseSuccesPanel()
        {
            By by = By.XPath("//div[contains(@class,'ui-dialog')]//div[contains(@class,'ui-dialog-buttonset')]//button[.='Close']");
            Element btn = new Element(by);
            btn.Click();
        }
    }
}
