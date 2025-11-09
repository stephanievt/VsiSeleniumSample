using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelFormWorkflow : UpdatePanelsCommonButtons, IUpdatePanel
    {
        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetShortDescription(string value)
        {
            By by = By.XPath("//input[@name='saformworkflow_shortdescription']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetWorkflowCode(string value)
        {
            By by = By.XPath("//input[@name='saformworkflow_workflowcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetInitialFormStatusByText(string value)
        {
            By by = By.XPath("//input[@name='saformworkflow_initialstatus']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);

        }
    }
}
