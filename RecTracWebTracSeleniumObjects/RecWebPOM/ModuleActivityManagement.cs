using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleActivityManagement : ModuleCommon, IModule
    {
        // finder By objects
        private static readonly By byActivityDataTable = By.XPath("//table[starts-with(@id, 'aractivitymain_datagrid')]");
        private static readonly By byActivityCodeFilter = By.XPath("//input[contains(@name,'filter_aractivity_activitycode')]");
        private static readonly By byShortDescription = By.XPath("//td[@data-property='aractivity_shortdescription']/div"); // get the div within the cell for the text
        private static readonly By byActivityCodeFilterType = By.XPath("//select[contains(@name, 'filterby_aractivity_activitycode')]");
        private static readonly By bySectionManagementButton = By.XPath("//button[@title='Section Management']");
        private static readonly By bySelectButton = By.XPath("//button[contains(@id,'aractivitymain_buttonselect')]");


        public Table DataGrid => new Table(byActivityDataTable);

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;


        public void ReserveFacilityMenuClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'aractivitymain_buttonreservefacility')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickEnrollmentRecalc()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            By by = By.XPath("//button[@title='Enrollment Recalc']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void ClickSelectButton()
        {
            Thread.Sleep(2000);
            Button btnSelect = new Button(bySelectButton);
            btnSelect.Click();
        }
        public void DoPrimaryFilter(string value)
        {
            SetActivityCodeFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription();
        }

        public static void SetActivityCodeFilter(string activityCode)
        {
            FilterType filterType = new FilterType(byActivityCodeFilterType);
            filterType.SelectOption("Equals");
            Textbox txtActivityCodeFilter = new Textbox(byActivityCodeFilter);
            txtActivityCodeFilter.SetText(activityCode, Textbox.KeyToPress.Enter);

        }

        public static string GetShortDescription()
        {
            Element lbl = new Element(byShortDescription);
            return lbl.Text;
        }

        public bool IsExists(string code)
        {
            SetActivityCodeFilter(code);


            Table table = new Table(byActivityDataTable);
            By byColumnsForSection = By.XPath("//td[@data-property='aractivity_activitycode']/div");
            return table.IsItemExists(byColumnsForSection, code);
        }

        public void SectionMgmtClick()
        {
            Button btnSectionMgmt = new Button(bySectionManagementButton);
            btnSectionMgmt.Click();

        }
    }
}

