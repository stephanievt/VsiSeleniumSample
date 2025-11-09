using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    // This picklist is called from supergrid processing for courts and personal trainers.
    public class PlayersPicklist : Element
    {
        private readonly Element thisElement;


        public Table DataTable =>
            new Table(By.XPath(".//table[contains(@id, 'playerspicklist_sapersondatagrid')]/tbody"));

        public PlayersPicklist()
        {
            By by = By.XPath("//span[@class='ui-dialog-title' and contains(text(), 'Players Picklist')]");
            Element childSpan = new Element(by);
            thisElement = childSpan.GetParentElement("div").GetParentElement("div");
            
        }

        public void SetSearch(string searchText)
        {
            By by = By.XPath(".//input[contains(@name, 'playerspicklist_searchwords')]");
            Textbox txt = new Textbox(thisElement, by);
            txt.SetText(searchText);
        }

        public void SearchClick()
        {
            By by = By.XPath(".//button[contains(@id, 'playerspicklist_buttonsearch')]");
            Button btn = new Button(by);
            btn.Click();
        }

        public void SelectClick()
        {
            By by = By.XPath(".//button[contains(@id, 'playerspicklist_buttonselect')]");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
