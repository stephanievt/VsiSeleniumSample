using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleStaffManagement : ModuleCommon, IModule
    {
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'sastaffmain_datagrid')]"));

        public void DoPrimaryFilter(string value)
        {
            SetStaffCodeFilter(value);            
        }

        public void SetStaffCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sastaff_recordcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            return GetLastName();
        }

        public string GetLastName()
        {
            
            By by = By.XPath("//td[@data-property='sastaff_lastname']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            SetStaffCodeFilter(code);
            if (DataGrid.RowCount == 1)
            {
                DataGrid.SelectRow(1);
                return true;
            }

            return false;
        }


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
    }
}
