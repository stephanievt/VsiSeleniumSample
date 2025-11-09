using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleFormWorkflowTransitionManagement : ModuleCommon, IModule
    {
        private readonly By byDataGrid = By.XPath("//table[starts-with(@id, 'saformworkflowmain_saformtransitiondatagrid')]");
        public readonly string defaultStep = "1";

        public Table DataGrid => new Table(byDataGrid);

        public void DoPrimaryFilter(string value)
        {
            // DoPrimaryFilter is used mostly (exclusively?) by CrudClone. 
            // transitions don't have a traditional code.
            SetStepFilter(defaultStep);
        }

        public void SetStepFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_saformtransition_workflowstep')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            return GetTriggerAction();
        }

        public string GetTriggerAction()
        {
            By by = By.XPath("//td[@data-property='saformtransition_triggeraction']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            SetStepFilter(defaultStep);
            int rowCount = DataGrid.RowCount;
            if (rowCount == 1)
            {
                DataGrid.SelectRow(1);
                return true;
            }
            return false;
        }

        public bool DefaultCheckChangeBehavior => false;
        
        public string DefaultChangedText {
            get
            {
                UpdatePanelFormWorkflowTransition updt = new UpdatePanelFormWorkflowTransition();
                string defaultText = GeneralHelpers.GetEnumDescription(updt.defaultChangeAction);
                return defaultText;
            }
        }

        public new void AddButtonClick()
        {
            By byAddButton = By.XPath("//button[@title='Add Transition']");
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            Button btnAdd = new Button(byAddButton);
            btnAdd.Click();
        }

        public new void ChangeButtonClick()
        {
            By byChangeButton = By.XPath("//button[@title='Change Transition']");
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Button btnChange = new Button(byChangeButton);
            btnChange.Click();
        }

        public new void DeleteButtonClick()
        {
            By byDeleteButton = By.XPath("//button[@title='Delete Transition']");
            Button btnDelete = new Button(byDeleteButton);
            btnDelete.Click();
        }
    }
}
