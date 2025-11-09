using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GlobalSalesFeeDialog
    {
        // The DIV that contains the entire dialog contents
        private readonly Element dialogContainer;
        private string headerText = "Fees";
        private bool found;

        public GlobalSalesFeeDialog()
        {
            By by = By.XPath("//div[@dataautoid='dialog-screen']");
            dialogContainer = new Element(by);

            // find the h4 and make sure the label is fees
            Element header = new Element(dialogContainer, By.TagName("h4"));
            if (header.Text == headerText)
            {
                found = true;
            }
        }

        public bool Found => found;

        public Table DataTable => new Table(dialogContainer,
            By.XPath(".//table[starts-with(@id, 'processingprompts_feestable')]"));

        public void SetFeeAmount(int feeRowToSet, string feeAmount)
        {
            Element row = GetRowByIndex(feeRowToSet);
            
            By byInput = By.XPath(".//input[starts-with(@name, 'processingprompts_feesfeeamount')]");
            Textbox txt = new Textbox(row, byInput);
            txt.SetText(feeAmount);
        }

        public void CountinueButtonClick()
        {
            By by = By.XPath(".//button[@title='Continue']");
            Button btn = new Button(dialogContainer, by);
            btn.Click();
        }

        private Element GetRowByIndex(int rowIndex)
        {
            // get desired row
            string rowIndexStr = rowIndex.ToString(); // row index is zero based
            By byRow = By.XPath(".//tbody/tr[" + rowIndexStr + "]");
            Element row = new Element(DataTable, byRow);
            return row;
        }
    }
}
