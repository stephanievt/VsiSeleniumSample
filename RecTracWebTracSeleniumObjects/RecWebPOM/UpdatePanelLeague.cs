using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelLeague : UpdatePanelsCommonButtons, IUpdatePanel
    {
        public void SetChangeValue(string value)
        {
            SetName(value);
        }

        public void SetName(string name)
        {
            By by = By.XPath("//input[@name='lsleague_longdescription']");
            Textbox txt = new Textbox(by);
            txt.SetText(name);
        }

        public void SetCode(string code)
        {
            By by = By.XPath("//input[@name='lsleague_leaguecode']");
            Textbox txt = new Textbox(by);
            txt.SetText(code);
        }

        public void SetTieBreakAll()
        {
            By bySelectSibling = By.XPath("//select[starts-with(@id, 'lsleague_tiebreak')]");
            Element selectSibling = new Element(bySelectSibling);
            Element divButtonContainer = selectSibling.GetFollowingSibling("div");
            By byAddAllButton = By.XPath("..//button[text()='Add All']");
            Button btnAddAll = new Button(divButtonContainer, byAddAllButton);
            
            if (btnAddAll.Exists && !btnAddAll.Visible)
            {
                Group grp = new Group(btnAddAll);
                if (grp.Exists && grp.Collapsed)
                {
                    grp.Collapsed = false;
                }
            }

            btnAddAll.Click();
        }

    }
}
