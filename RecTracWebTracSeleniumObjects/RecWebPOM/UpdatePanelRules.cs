using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelRules : UpdatePanelsCommonButtons, IUpdatePanel
    {
        public enum RuleOptions
        {
            Allow,
            Disallow
        }
        
        public void SetChangeValue(string value)
        {
            // SetChanveValue is (and likely should only) be used by CrudClone
            // ignore the code to set the rule option since there is no changable text
            //SelectAggregate sele = new SelectAggregate("sarule_ruleoption");
            //sele.SelectItem(RuleOptions.Disallow.ToString());
            SelectAggregate sele = new SelectAggregate("sarule_ruleoption");
            sele.SelectItem(value);
        }

        public void SetRuleDescription(string value)
        {
            By by = By.Name("sarule_description");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetRuleOption(RuleOptions option)
        {
            SelectAggregate sele = new SelectAggregate("sarule_ruleoption");
            sele.SelectItem(option.ToString());

        }
    }
}
