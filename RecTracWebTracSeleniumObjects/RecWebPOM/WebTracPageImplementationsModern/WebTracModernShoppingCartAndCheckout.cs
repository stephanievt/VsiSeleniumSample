using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    //TODO not sure why cart and checkout are in the same class... weird. 
    public class WebTracModernShoppingCartAndCheckout : IWebtracShoppingCartAndCheckout
    {

        public string NewCharges
        {
            get
            {
                By by = By.XPath("//div[@id='webcheckout_summarynew']/p/strong");
                Element ele = new Element(by);
                return ele.Text;
            }
        }

        public string OldBalances
        {
            get
            {
                By by = By.XPath("//div[@id='webcheckout_summaryold']/p/strong");
                Element ele = new Element(by);
                return ele.Text;
            }
        }

        public string TotalHouseholdBalance
        {
            get
            {
                By by = By.XPath("//div[@id='webcheckout_summarytotal']/p/strong");
                Element ele = new Element(by);
                return ele.Text;
            }
        }

        public string AmountToday
        {
            get
            {
                By by = By.XPath("//div[@id='webcheckout_summaryrequiredamount']/p/strong");
                Element ele = new Element(by);
                return ele.Text;
            }
        }

        public void ClickProceedToCheckout()
        {
            By by = By.XPath("//a[@name='webcart_buttoncheckout']");
            Element ele = new Element(by);
            ele.Click();
        }

        public void ClickContinueCheckout()
        {
            //By by = By.XPath("//button[@id='webcheckout_buttoncontinue']");
            By by = By.Id("webcheckout_buttoncontinue");
            Button btn = new Button(by);
            btn.Click(); 

        }

        public void SetBillPhone(string phoneValue)
        {
            By by = By.XPath("//input[@id='webcheckout_billphone']");
            Textbox txt = new Textbox(by);
            txt.SetText(phoneValue);
        }

        public void SetPaymentMethod(PaymentMethods.PaymentMethod method)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By byButtonForExpand = By.XPath("//button[@id='webcheckout_requiredmethod_vm_1_button']");
            WebTracSelectAggregate selec = new WebTracSelectAggregate(byButtonForExpand);
            switch (method)
            {
                case PaymentMethods.PaymentMethod.CreditCard:
                    selec.SelectOption("Credit Card");
                    break;
                default:
                    selec.SelectOption(method.ToString());
                    break;
            }
        }

        public void SetNameOnCard(string nameOnCard)
        {
            By by = By.XPath("//input[@id='webcheckout_nameoncard']");
            Textbox txt = new Textbox(by);
            txt.SetText(nameOnCard);
        }

        public void SetPayTracCCNum(string ccNumber)
        {
            BrowserWindow.GetInstance().Driver.SwitchTo().ParentFrame();
            By byFrame = By.XPath("//div[@id='paytrac-wrapper-number']/iframe");
            Element eleFrame = new Element(byFrame);
            BrowserWindow.GetInstance().Driver.SwitchTo().Frame(eleFrame.GetWebElement());
            By by = By.XPath("//input[@name='number']");
            Textbox txt = new Textbox(by);
            txt.SetText(ccNumber);
            BrowserWindow.GetInstance().Driver.SwitchTo().ParentFrame();
        }

        public void SetPayTracExpirationDate(string expDate)
        {
            BrowserWindow.GetInstance().Driver.SwitchTo().ParentFrame();
            By byFrame = By.XPath("//div[@id='paytrac-wrapper-expiration_date']/iframe");
            Element eleFrame = new Element(byFrame);
            BrowserWindow.GetInstance().Driver.SwitchTo().Frame(eleFrame.GetWebElement());
            By by = By.XPath("//input[@name='expiration_date']");
            Textbox txt = new Textbox(by);
            txt.SetText(expDate);
            BrowserWindow.GetInstance().Driver.SwitchTo().ParentFrame();
        }

        public void SetPayTracCVV(string cvv)
        {
            By byFrame = By.XPath("//div[@id='paytrac-wrapper-security_code']/iframe");
            Element eleFrame = new Element(byFrame);
            BrowserWindow.GetInstance().Driver.SwitchTo().Frame(eleFrame.GetWebElement());
            By by = By.XPath("//input[@name='security_code']");
            Textbox txt = new Textbox(by);
            txt.SetText(cvv);
            BrowserWindow.GetInstance().Driver.SwitchTo().ParentFrame();
        }

        public void SetPayTracBillStreetAddress(string address)
        {
            By by = By.XPath("//input[@name='webcheckout_billingaddress']");
            Textbox txt = new Textbox(by);
            txt.SetText(address);

        }

        public void SetPayTracBillingZipCode(string zipCode)
        {
            By by = By.XPath("//input[@name='webcheckout_billingzipcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(zipCode);

        }

        public void SetCardConnectCCNum(string ccNumber)
        {
            BrowserWindow.GetInstance().Driver.SwitchTo().Frame("tokenFrame");
            By by = By.XPath("//input[@id='ccnumfield']");
            Textbox txt = new Textbox(by);
            txt.SetText(ccNumber);
            BrowserWindow.GetInstance().Driver.SwitchTo().ParentFrame();
        }

        public void SetCardConnectExpDate(string month, string year)
        {
            By byMonth = By.XPath("//button[starts-with(@ID, 'webcheckout_expirationmonth')]");
            WebTracSelectAggregate seleMonth = new WebTracSelectAggregate(byMonth);
            seleMonth.SelectOption(month);

            By byYear = By.XPath("//button[starts-with(@ID, 'webcheckout_expirationyear')]");
            WebTracSelectAggregate seleYear = new WebTracSelectAggregate(byYear);
            seleYear.SelectOption(year);
        }



        public void SetCardConnectCVV(string cvv)
        {
            By by = By.XPath("//input[@ID='webcheckout_cvv']");
            Textbox txt = new Textbox(by);
            txt.SetText(cvv);
        }

        public void SetCardConnectBillingAddress(string billingAddress)
        {
            By by = By.XPath("//input[@ID='webcheckout_billingaddress']");
            Textbox txt = new Textbox(by);
            txt.SetText(billingAddress);
        }

        public void SetCardConnectBillingZip(string zip)
        {
            By by = By.XPath("//input[@ID='webcheckout_billingzipcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(zip);
        }


        public CartItems ItemsOnPage()
        {

            const string skipLine1 = "Grand Total Fees Due";
            const string skipLine2 = "Total Old Balances Not in Shopping Cart";
            
            CartItems items = new CartItems();
            Table tblContainer = new Table(By.XPath("//table[@id='webcart_resultsoutput']/tbody"));
            Elements rows = new Elements(tblContainer, By.TagName("tr"));
            foreach (Element row in rows)
            {
                
                Element desc = new Element(row, By.XPath(".//td[@data-title='Description']"));
                Element name = new Element(row, By.XPath(".//td[@data-title='Name']"));
                Element fees = new Element(row, By.XPath(".//td[@data-title='Total Fees']"));
                if (desc.Text != skipLine1 && desc.Text != skipLine2)
                {
                    CartItem currentItem = new CartItem();
                    currentItem.Description = desc.Text;
                    currentItem.Name = name.Text;
                    currentItem.TotalFees = fees.Text;
                    items.Add(currentItem);
                }
            }

            return items;
            
        }

        public bool ItemOnPage(CartItem item)
        {
            CartItems items = ItemsOnPage();
            foreach (CartItem checkItem in items)
            {
                if (checkItem.Description.StartsWith(item.Description) && checkItem.Name == item.Name && checkItem.TotalFees == item.TotalFees)
                {
                    return true;
                }
            }
            return false;
        }

    }
}
