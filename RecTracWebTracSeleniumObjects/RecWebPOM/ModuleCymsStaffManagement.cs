using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleCymsStaffManagement : ModuleCommon, IModule
    {
        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'cystaffmain_datagrid')]"));

        public void DoPrimaryFilter(string value)
        {
            SetRecordCodeFilter(value);            
        }

        public void SetRecordCodeFilter(string value)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            By by = By.XPath("//input[contains(@name, 'filter_cystaffprovider_recordcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            return GetFirstName();
        }

        public string GetFirstName()
        {
            By by = By.XPath("//td[@data-property='cystaffprovider_firstname']/div");
            Element ele = new Element(by);
            return ele.Text;
        }
        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);

            By byColumnsForSection = By.XPath("//td[@data-property='cystaffprovider_recordcode']/div");
            bool exists =  DataGrid.IsItemExists(byColumnsForSection, code);
            if (DataGrid.RowCount > 0)
            {
                DataGrid.SelectRow(1);
            }


            return exists;
        }
    }
}
