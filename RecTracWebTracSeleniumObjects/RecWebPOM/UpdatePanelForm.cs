using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelForm : UpdatePanelsCommonButtons, IUpdatePanel
    {
        private readonly string defaultFormType = "MyFormTyoe";
        private readonly string defaultWorkflowCode = "DefaultFormWorkflowCode";

        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetShortDescription(string value)
        {
            By by = By.XPath("//input[@name='saform_shortdescription']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetRecordCode(string value)
        {
            By by = By.XPath("//input[@name='saform_recordcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetFormTypeByTextDefault()
        {
            SetFormType(null);
        }

        public void SetFormType(string value)
        {
            
            SelectAggregate sele = new SelectAggregate("saform_formtype");
            if (value == null)
            {
                sele.SelectItem(defaultFormType);
            }
            else
            {
                sele.SelectItem(value);
            }
        }


        public void SetWorkflowCodeDefault()
        {
            SetWorkflowCodeByText(null);
        }
        public void SetWorkflowCodeByText(string value)
        {
            By by = By.XPath("//input[@name='saform_workflowcode']");
            Textbox txt = new Textbox(by);

            if (value == null)
            {
                txt.SetText(defaultWorkflowCode);
            }
            else
            {
                txt.SetText(value);
            }

        }
    }
}
