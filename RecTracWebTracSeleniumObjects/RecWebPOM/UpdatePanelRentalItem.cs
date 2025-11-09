using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelRentalItem : UpdatePanelsCommonButtons, IUpdatePanel
    {

        // finders
        private readonly By byShortDescription = By.XPath("//input[starts-with(@id,'rnrentalitem_shortdescription')]");
        private readonly By byRentalItem = By.XPath("//input[starts-with(@id,'rnrentalitem_rentalitemcode')]");
        private readonly By byRentalClass = By.XPath("//input[@name='rnrentalitem_rentalclass']");
        private readonly By byQuantity = By.XPath("//input[starts-with(@id, 'rnrentalitem_quantity')]");
        private readonly By byLongDesc = By.XPath("//input[starts-with(@id, 'rnrentalitem_longdescription')]");


        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetShortDescription(string value)
        {
            Textbox txt = new Textbox(byShortDescription);
            txt.SetText(value);
        }

        public void SetLongDescription(string value)
        {
            Textbox txt = new Textbox(byLongDesc);
            txt.SetText(value);
        }

        public void SetRentalItem(string value)
        {
            Textbox txt = new Textbox(byRentalItem);
            txt.SetText(value);
        }

        public void SetRentalClassByText(string value)
        {
            Textbox txt = new Textbox(byRentalClass);
            txt.SetText(value);
        }


        public void SetQuantity(int quantity)
        {
            string quant = quantity.ToString();
            Textbox txt = new Textbox(byQuantity);
            txt.SetText(quant, Textbox.MaskType.Numeric);

        }
    }
}
