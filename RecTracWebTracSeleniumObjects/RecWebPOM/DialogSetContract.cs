using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    class DialogSetContract :Dialog
    {
        public static readonly string title = "Set Contract";

        public DialogSetContract() : base(title)
        {
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'contractselect_contractdatagrid')]"));

        public void SetContractCode(string contractCode)
        {
            By by = By.XPath(".//input[contains(@name, 'filter_sacontract_contractcode')]");
            Textbox txt = new Textbox(DialogElement, by);
            txt.SetText(contractCode, Textbox.KeyToPress.Enter);
            
        }

        public void SelectButtonClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'contractselect_buttonselect')]");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
