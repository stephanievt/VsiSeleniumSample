using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelSystemCode : UpdatePanelsCommonButtons, IUpdatePanel
    {
        
        private static readonly By bySystemCode = By.XPath("//input[@name ='sasystemcode_recordcode']");
        private static readonly By byDescription = By.XPath("//input[@name ='sasystemcode_description']");
        
        public void SetDescription(string value)
        {
            Textbox txt = new Textbox(byDescription);
            txt.SetText(value);
        }

        public void SetCode(string value)
        {
            Textbox txt = new Textbox(bySystemCode);
            txt.SetText(value);
        }

        public void SetType(string value)
        {
            SelectAggregate sele = new SelectAggregate("sasystemcode_recordtype");
            sele.SelectItem(value);
        }

        public void SetChangeValue(string value)
        {
            SetDescription(value);
        }


    }
}
