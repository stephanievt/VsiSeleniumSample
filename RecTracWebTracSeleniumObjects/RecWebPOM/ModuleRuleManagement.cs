using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleRuleManagement : ModuleCommon, IModule
    {
        
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'sarulemain_datagrid')]"));
        public void DoPrimaryFilter(string value)
        {
            SetRuleDescriptionFilter(value);
        }

        public string GetChangedText()
        {
            return GetRuleOption();
        }

        public string GetRuleOption()
        {
            By by = By.XPath("//td[@data-property='sarule_ruleoption']");
            Textbox txt = new Textbox(by);
            return txt.Text;
        }

        public bool IsExists(string code)
        {
            By byQuestionText = By.XPath("//td[@data-property='sarule_description']/div");
            DoPrimaryFilter(code);
            Table table = DataGrid;
            bool exists = table.IsItemExists(byQuestionText, code);
            if (exists)
            {
                // select the row
                table.SelectRow(1);
            }
            return exists;
        }

        public void SetRuleDescriptionFilter(string value)
        {
          
            By by = By.XPath("//input[contains(@name, 'filter_sarule_description')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);

        }


        public bool DefaultCheckChangeBehavior => false;

        public string DefaultChangedText => UpdatePanelRules.RuleOptions.Disallow.ToString();
    }
}
