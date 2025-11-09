using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class HouseholdTransferMergePages
    {
        public void SetFromHouseholdNum(string value)
        {
            By byFrom = By.XPath("//input[@name='householdmerge_fromhousehold']");
            Textbox txt = new Textbox(byFrom);
            txt.SetText(value, Textbox.KeyToPress.Tab);

        }

        public void SetToHouseholdNum(string value)
        {
            By by = By.XPath("//input[@name='householdmerge_tohousehold']");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Tab);

        }

        public void BeginTransferMergeButtonClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'householdmerge_buttonbeginmerge')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public Table HouseholdFromDataGrid
        {
            get
            {
                By by = By.XPath("//table[starts-with(@id, 'familymembermerge_familyfromgrid')]");
                Table table = new Table(by);
                return table;
            }
        }

        public string LastNameFirstRow
        {
            get
            {
                By by = By.XPath(".//tbody/tr/td[@data-property='lastname']");
                Element ele = new Element(HouseholdFromDataGrid, by);
                return ele.Text;
            }
        }
    }
}
