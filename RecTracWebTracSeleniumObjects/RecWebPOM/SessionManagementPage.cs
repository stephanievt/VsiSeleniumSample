using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class SessionManagementPage
    {
        private static SessionManagementPage instance;

        private SessionManagementPage()
        {

        }

        public static SessionManagementPage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SessionManagementPage();
                }

                return instance;
            }
        }

        public void SetInterfaceTypeFilter(string interfaceType)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sasessioninfo_interfacetype')]");
            Textbox txt = new Textbox(by);
            txt.SetText(interfaceType, Textbox.KeyToPress.Enter);
        }

        public void SetHouseholdNumNotEqual(string householdNum)
        {
            By byHouseholdNumFilterType = By.XPath("//select[contains(@name, 'filterby_sasessioninfo_householdnumber')]");
            FilterType filterTypeEquals = new FilterType(byHouseholdNumFilterType);
            filterTypeEquals.SelectOption(RectracDomStringConstants.FilterNotEquals);
            By byTextEntry = By.XPath("//input[contains(@name, 'filter_sasessioninfo_householdnumber')]");
            Textbox txt = new Textbox(byTextEntry);
            txt.SetText(householdNum, Textbox.KeyToPress.Enter);

        }

        public Table DataTable =>
            new Table(By.XPath("//table[starts-with(@id, 'sasessioninfomain_sessionsdatagrid')]"));

        public void SelectFirstRow()
        {
            DataTable.SelectRow(1); // th is the "first" row
        }

        public void CloseSessionButtonClick()
        {
            By by = By.XPath("//button[@title='Close Session']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void DeleteAllPresentSessions()
        {
            while (true)
            {
                DataTable.Refresh();
                if (DataTable.RowCount > 0)  // RowCount looks at specifically tr tags
                {
                    SelectFirstRow();
                    CloseSessionButtonClick();
                    DialogInformation dlg = new DialogInformation();
                    dlg.YesButtonClick();
                }
                else
                {
                    break;
                }
            }
        }
    }
}
