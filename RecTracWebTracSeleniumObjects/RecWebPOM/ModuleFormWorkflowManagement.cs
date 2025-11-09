using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleFormWorkflowManagement : ModuleCommon, IModule
    {
        private readonly By byDataGrid = By.XPath("//table[starts-with(@id, 'saformworkflowmain_datagrid')]");

        public Table DataGrid => new Table(byDataGrid);

        public void DoPrimaryFilter(string value)
        {
            SetWorflowCodFilter(value);
        }

        public string GetChangedText()
        {
            return GetShortDescription();
        }

        public bool IsExists(string code)
        {
            SetWorflowCodFilter(code);
            int rowCount = DataGrid.RowCount;
            if (rowCount == 1)
            {
                DataGrid.SelectRow(1);
                return true;
            }
            return false;
        }

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;

        public void SetWorflowCodFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_saformworkflow_workflowcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetShortDescription()
        {
            By by = By.XPath("//td[@data-property='saformworkflow_shortdescription']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public void AddWorkflowButtonClick()
        {
            By by = By.XPath("//button[@title='Add Workflow']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void DeleteWorkFlowButtonClick()
        {
            By by = By.XPath("//button[@title='Delete Workflow']");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
