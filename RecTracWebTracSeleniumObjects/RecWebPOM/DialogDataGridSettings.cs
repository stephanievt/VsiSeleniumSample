using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogDataGridSettings : Element
    {
        static readonly By byThis = By.XPath("//div[starts-with(@class, 'ui-dialog ui-widget ui-widget-content')]");
        public DialogDataGridSettings() : base(byThis)
        {
            
        }

        public Table TemplateTable
        {
            get
            {
                By byContainer = By.XPath("//div[@class='datagrid-tools-profiles-list ui-widget-content']");
                Element eleContainer = new Element(byContainer);
                By byTable = By.XPath(".//table/tbody");
                Table wip = new Table(eleContainer, byTable);
                return wip;
            }
        }

        // performs a CLICK on the setting, basically toggling from one value to another.
        public void ClickColumnSettingVisible(string setting)
        {
            // get th with this setting text
            By byThRelative = By.XPath(".//th[text()='" + setting + "']");
            Element thRelative = new Element(this, byThRelative);
            thRelative.Highlight();

            Element nextSibling = thRelative.GetFollowingSibling("td");
            Element theSibling = nextSibling.GetFollowingSibling("td");
            By by = By.TagName("input");
            Element theBox = theSibling.GetChildElement(by);
            
            theBox.Click();
            
        }

        public void CloseButtonClick()
        {
            By by = By.XPath(".//button[@title='Close']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SaveNewTemplate(string templateName)
        {
            By by = By.XPath(".//input[@data-placeholder='New Template Name']");
            Textbox txt = new Textbox(by);
            txt.SetText(templateName);
            CreateNewTemplateClick();
            SaveTemplateInList(templateName);
        }

        public void SaveTemplateInList(string templateName)
        {
            // get th with desired text
            By byChild = By.XPath(".//th[text()= '" +templateName +"']");
            Element eleChild = new Element(TemplateTable, byChild);
            // get row parent to click
            Element rowToClick = eleChild.GetParentElement("tr");
            rowToClick.Click();
            SaveTemplateButtonClick();
        }

        public void SaveTemplateButtonClick()
        {
            Element btn = GetProfileButtonByText("Save Template");
            btn.Click();
        }

        public void CreateNewTemplateClick()
        {
            Element btn = GetProfileButtonByText("Create New Template");
            btn.Click();

        }

        private Element GetProfileButtonByText(string buttonText)
        {
            By byContainingDiv = By.XPath(".//div[@class='datagrid-tools-profiles-buttons']");
            Element containerDiv = new Element(byContainingDiv);
            By bySpanChild = By.XPath(".//span[text()='" +  buttonText + "']");
            Element elementSpanChild = new Element(containerDiv, bySpanChild);
            Element btn = elementSpanChild.GetParentElement("button");
            return btn;
        }
    }
}
