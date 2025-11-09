using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;

namespace RecTracWebTracSeleniumObjects.WebTracActions
{
    public class WebtracCheckoutUIActions
    {
        private readonly IWebtracShoppingCartAndCheckout shoppingCartPage;
        private readonly IWebTracProcessingPromptsandQuestions webTracProcessingPromptsPage;

        public string HomePhone { get; set; }
        public PaymentMethods.PaymentMethod PaymentMethod { get; set; }

        public PaymentMethods.CreditCardType CreditCardType { get; set; }

        public string NameOnCard { get; set; }

        public string CardNumber { get; set; }

        public string ExpDate { get; set; }
        public string CVV { get; set; }
        public string BillingAddress { get; set; }
        public string BillingZip { get; set; }

        public WebtracCheckoutUIActions(Session currentSession)
        {
            // default CC info
            PaymentMethod = PaymentMethods.PaymentMethod.Cash; // default to cash
            NameOnCard = "Anyone Person";
            CardNumber = "4111111111111111";
            ExpDate = DateTime.Today.AddYears(2).ToString("MM") + "/" + DateTime.Today.AddYears(2).ToString("yyyy");
            CVV = "789";
            BillingAddress = "One Main St";
            BillingZip = "05454";
            CreditCardType = PaymentMethods.CreditCardType.PayTrac; // paytrac is associated with the base URL interface param. Default card.

            if (currentSession.CurrentUI == Session.UI.Modern)
            {
                shoppingCartPage = new WebTracModernShoppingCartAndCheckout();
                webTracProcessingPromptsPage = new WebTracModernProcessingPromptsandQuestions();
            }
            else
            {
                shoppingCartPage = new WebtracShoppingCartAndCheckout();
                webTracProcessingPromptsPage = new WebTracProcessingPromptsandQuestions();
            }
            
        }

        // HAS the proceed to checkout click
        public void CheckOut(bool setPaymentMethod = true, bool fromCheckoutPage = false)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            if (!fromCheckoutPage)
            {
                shoppingCartPage.ClickProceedToCheckout();
            }


            if (!String.IsNullOrEmpty(HomePhone))
            {
                shoppingCartPage.SetBillPhone(HomePhone);
            }

            
            if (setPaymentMethod)
            {
                shoppingCartPage.SetPaymentMethod(PaymentMethod);
                if (PaymentMethod == PaymentMethods.PaymentMethod.CreditCard && CreditCardType == PaymentMethods.CreditCardType.PayTrac)
                {
                    shoppingCartPage.SetNameOnCard(NameOnCard);
                    shoppingCartPage.SetPayTracCCNum(CardNumber);
                    shoppingCartPage.SetPayTracExpirationDate(ExpDate);
                    shoppingCartPage.SetPayTracCVV(CVV);
                    shoppingCartPage.SetPayTracBillStreetAddress(BillingAddress);
                    shoppingCartPage.SetPayTracBillingZipCode(BillingZip);

                }

                if (PaymentMethod == PaymentMethods.PaymentMethod.CreditCard &&
                    CreditCardType == PaymentMethods.CreditCardType.CardConnect)
                {
                    var expDateComponents = ExpDate.Split('/');

                    shoppingCartPage.SetNameOnCard(NameOnCard);
                    shoppingCartPage.SetCardConnectCCNum(CardNumber);
                    shoppingCartPage.SetCardConnectExpDate(expDateComponents[0], expDateComponents[1]);
                    shoppingCartPage.SetCardConnectCVV(CVV);
                    shoppingCartPage.SetCardConnectBillingAddress(BillingAddress);
                    shoppingCartPage.SetCardConnectBillingZip(BillingZip);
                }

                if (PaymentMethod == PaymentMethods.PaymentMethod.CreditCard)
                {
                    // recapthca shit


                    By byFrame = By.XPath("//iframe[@title='reCAPTCHA']");
                    Element eleFrame = new Element(byFrame);

                    BrowserWindow.GetInstance().Driver.SwitchTo().Frame(eleFrame.GetWebElement());
                    By by = By.XPath("//div[starts-with(@class, 'recaptcha-checkbox')]");
                    Element ele = new Element(by);
                    ele.Click();
                    BrowserWindow.GetInstance().Driver.SwitchTo().ParentFrame();
                }
            }

            shoppingCartPage.ClickContinueCheckout();
        }

        public void WaiverSign(WaiverSigningMethod.WaiverSigngingMethod method, string signature)
        {
            webTracProcessingPromptsPage.SelectSigningMethod(WaiverSigningMethod.WaiverSigngingMethod.ParentGuardian);
            webTracProcessingPromptsPage.SetTypedNameOfAdultSignee(signature);
            webTracProcessingPromptsPage.Sign();
            webTracProcessingPromptsPage.ContinueButtonClick();
        }


    }
}
