using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelCommentCode : UpdatePanelsCommonButtons, IUpdatePanel
    {
        public void SetChangeValue(string value)
        {
            SetDescription(value);
        }

        public void SetDescription(string value)
        {
            By by = By.XPath("//input[@name='sacommentcode_description']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetCommentCode(string value)
        {
            By by = By.XPath("//input[@name='sacommentcode_commentcode']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetRecordType(string value)
        {
         SelectAggregate sele = new SelectAggregate("sacommentcode_recordtype");
            sele.SelectItem(value);
        }
    }
}
