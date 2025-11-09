using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleFeeManagement : ModuleCommon, IModule
    {
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'safeemain')]"));
        public void DoPrimaryFilter(string value)
        {
            SetDescriptionFilter(value);
        }

        public void SetDescriptionFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_safee_description')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            By by = By.XPath("//td[@data-property='safee_feetype']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);
            if (DataGrid.RowCount == 1)
            {
                return true;
            }

            return false;
        }

        public bool DefaultCheckChangeBehavior => false;

        public string DefaultChangedText => "Fee Increase - Flat";

    }
}
