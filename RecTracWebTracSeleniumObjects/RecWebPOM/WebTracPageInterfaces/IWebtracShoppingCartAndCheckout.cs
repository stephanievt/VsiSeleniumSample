using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebtracShoppingCartAndCheckout
    {
        //Summary of charges on checkout page New Charges In Shopping Cart
        string NewCharges { get; }

        string OldBalances { get; }

        string TotalHouseholdBalance { get; }

        string AmountToday { get; }


        void ClickProceedToCheckout();
        void ClickContinueCheckout();
        void SetBillPhone(string phoneValue);

        void SetPaymentMethod(PaymentMethods.PaymentMethod method);
        void SetNameOnCard(string nameOnCard);
        void SetPayTracCCNum(string ccNumber);
        void SetPayTracExpirationDate(string expDate);
        void SetPayTracCVV(string cvv);
        void SetPayTracBillStreetAddress(string address);
        void SetPayTracBillingZipCode(string zipCode);

        void SetCardConnectCCNum(string ccNumber);

        void SetCardConnectCVV(string cvv);

        void SetCardConnectBillingAddress(string billingAddress);
        void SetCardConnectBillingZip(string zip);

        CartItems ItemsOnPage();

        bool ItemOnPage(CartItem item);

        void SetCardConnectExpDate(string month, string year);



    }
}