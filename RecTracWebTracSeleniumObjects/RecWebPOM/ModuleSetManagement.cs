using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleSetManagement : ModuleCommon, IModule
    {
        private const SetType defaultSetType = SetType.Fee;

        public enum SetType
        {
            Fee,
            Question,
            Rule
        }

        private string ConvertSetTypeToString(SetType value)
        {
            return value.ToString() + " Set";
        }

        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'sasetsmain_datagrid')]"));

        public void DoPrimaryFilter(string value)
        {
            SetRecordTypeFilter(defaultSetType);
            SetDescriptionFilter(value);
        }


        public void SetDescriptionFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sasets_description')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void SetRecordTypeFilter(SetType value)
        {
            SelectMulti sele = new SelectMulti("filter_sasets_recordtype"); 
            sele.SelectItem(ConvertSetTypeToString(value));
        }
        public string GetChangedText()
        {
            By by = By.XPath("//td[@data-property='sasets_permissions']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool IsExists(string description)
        {
            By byDescription = By.XPath("//td[@data-property='sasets_description']/div");
            DoPrimaryFilter(description);
            Table table = DataGrid;
            bool exists = table.IsItemExists(byDescription, description);
            if (exists)
            {
                // select the row
                table.SelectRow(1);
            }
            return exists;
        }

        public bool IsExists(SetType type, string description)
        {
            By byDescription = By.XPath("//td[@data-property='sasets_description']/div");
            SetRecordTypeFilter(type);
            SetDescriptionFilter(description);

            Table table = DataGrid;
            bool exists = table.IsItemExists(byDescription, description);
            if (exists)
            {
                // select the row
                table.SelectRow(1);
            }
            return exists;
        }


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
    }
}
