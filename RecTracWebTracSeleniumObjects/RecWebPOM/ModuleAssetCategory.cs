using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleAssetCategory : ModuleCommon, IModule
    {

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'mtassetcategorymain_datagrid')]"));

        public void SetAssetCategoryCode(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_mtassetcategory_assetcategorycode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void DoPrimaryFilter(string value)
        {
            SetAssetCategoryCode(value);
        }

        public string GetDescription()
        {
            By by = By.XPath("//td[@data-property='mtassetcategory_description']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public string GetChangedText()
        {
            return GetDescription();
        }

        public bool IsExists(string code)
        {
            SelectMulti sele = new SelectMulti("_filter_mtassetcategory_type");
            sele.CheckAll();
            DoPrimaryFilter(code);
            By byCellToSearch = By.XPath("//td[@data-property='mtassetcategory_assetcategorycode']");
            return DataGrid.IsItemExists(byCellToSearch, code);
        }
    }
}
