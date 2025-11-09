using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelAssetCategory : UpdatePanelsCommonButtons, IUpdatePanel
    {

        public enum AssetType
        {
            Facility,
            Equipment,
            Tree,
            Street,
            Utility
        }

        public void SetChangeValue(string value)
        {
            SetDescription(value);
        }

        public void SetCode(string value)
        {
            By by = By.XPath("//input[@name='mtassetcategory_assetcategorycode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetAssetType(AssetType type)
        {
            SelectAggregate sele = new SelectAggregate("mtassetcategory_type");
            sele.SelectItem(type.ToString());
        }

        public void SetDescription(string value)
        {
            By by = By.XPath("//input[@name='mtassetcategory_description']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }
    }
}
