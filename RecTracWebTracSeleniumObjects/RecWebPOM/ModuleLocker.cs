using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleLocker : ModuleCommon, IModule
    {

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'lklockermain_datagrid')]"));

        public void SetLockerCodeFilter(string value)
        { 
            By by = By.XPath("//input[contains(@name, 'filter_lklocker_lockercode')]");
            Textbox txt = new Textbox(by);
            txt.ScrollIntoView();
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public void DoPrimaryFilter(string value)
        {
            SetLockerCodeFilter(value);
        }

        public string GetCondition()
        {
            By by = By.XPath("//td[@data-property='lklocker_condition']/div");
            Element ele = new Element(by);
            return ele.Text;

        }

        public string GetCommentText()
        {
            By by = By.XPath("//td[@data-property='lklocker_comments']/div");
            Element ele = new Element(by);
            ele.ScrollIntoView();
            return ele.Text;
        }

        public string GetChangedText()
        {
            return GetCommentText();
        }

        public bool IsExists(string code)
        {
            By by = By.XPath("//td[@data-property='lklocker_lockercode']/div");
            DoPrimaryFilter(code);
            return DataGrid.IsItemExists(by, code);
        }
    }
}
