using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class GlobalSalesCartChangeDialog
    {
        public DateTime BeginDate
        {
            get
            {
                By by = By.XPath("//input[@name='globalsaleschange_fritembegindate']");
                Textbox txt = new Textbox(by);
                string dateString = txt.Value;

                return Convert.ToDateTime(dateString);
            }
        }

        public void CancelClick()
        {
            By by = By.XPath("//button[@title='Cancel']");
            Elements buttons = new Elements(by);
            foreach (var button in buttons)
            {
                if (button.Enabled)
                {
                    button.Click();
                }
            }
        }
    }
}
