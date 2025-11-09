using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelSet : UpdatePanelsCommonButtons, IUpdatePanel
    {


        public void SetChangeValue(string value)
        {
            
            // change value is going to be permissions which is TEXT so the code can be used in CrudClone pattern. A little more work than
            // other maintenance items
            new ModuleCommon().CloseActiveTabEntire();// close current set management tab
            DialogInformation dlgInfo = new DialogInformation();
            dlgInfo.ClickButtonByButtonTitle("Yes");

            PermissionCodeUIActions permAction = new PermissionCodeUIActions();
            permAction.Navigate();
            permAction.Add(value);
            new ModuleCommon().CloseActiveTabEntire();// close current set management tab
            // navigate back
            SetUIActions setActions = new SetUIActions();
            setActions.Navigate();
            setActions.IsExists(value);
            new ModuleCommon().ChangeButtonClick();
            SetPermissionByText(value);



        }

        public void SetPermissionByText(string value)
        {
            By by = By.XPath("//input[@name='sasets_permissions']");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Tab);
        }

        public void SetDescription(string value)
        {
            By by = By.XPath("//input[@name='sasets_description']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }
    }
}
