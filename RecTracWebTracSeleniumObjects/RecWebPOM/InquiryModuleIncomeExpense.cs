using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public static class InquiryModuleIncomeExpense
    {
        public static Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'samiscincomeinquiry_datagrid')]"));

        public static void BackButtonClick()
        {
            By byBackButton = By.XPath("//button[starts-with(@id, 'samiscincomeinquiry_buttonback')]");
            Button btn = new Button(byBackButton);
            btn.Click();
        }
    }
}
