using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleCommentCode : ModuleCommon, IModule
    {
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'sacommentcodemain_datagrid')]"));


        public void DoPrimaryFilter(string value)
        {
            SetRecordType(DefaultDataValuesConstants.Instance.DefaultCommentCodeRecordType);
            SetCommentCode(value);

        }

        public void SetRecordType(string recordType)
        {
            SelectMulti sele = new SelectMulti("filter_sacommentcode_recordtype");
            sele.SelectItem(recordType);
        }

        public void SetCommentCode(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sacommentcode_commentcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            return GetDescription();
        }

        public string GetDescription()
        {
            By byShortDescription = By.XPath(".//td[@data-property='sacommentcode_description']/div"); // get the div within the cell for the text
            Element ele = new Element(byShortDescription);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            DoPrimaryFilter(code);

            By byColumnsForSection = By.XPath("//td[@data-property='sacommentcode_commentcode']/div");
            return DataGrid.IsItemExists(byColumnsForSection, code);

        }

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
    }
}
