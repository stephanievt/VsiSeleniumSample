using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleQuestionManagement : ModuleCommon, IModule
    {
        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'saquestiontextmain_datagrid')]"));

        public void DoPrimaryFilter(string value)
        {
            QuestionsUIActions qActions = new QuestionsUIActions();
            SetQuestionTypeFilter(qActions.QuestionType);
            SetQuestionTextFilter(value);

        }

        public void SetQuestionTypeFilter(QuestionsUIActions.QuestionTypes questionType)
        {
            SelectMulti sele = new SelectMulti("filter_saquestiontext_questiontype");
            QuestionsUIActions qActions = new QuestionsUIActions();
            qActions.QuestionType = questionType;
            sele.SelectItem(qActions.QuestionTypeString);

        }

        public void SetQuestionTextFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_saquestiontext_questiontext')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
        }

        public string GetChangedText()
        {
            // get default value
            By by = By.XPath("//td[@data-property='saquestiontext_fieldvalue']/div");
            Element ele = new Element(by);
            return ele.Text;
        }

        public bool IsExists(string code)
        {
            By byQuestionText = By.XPath("//td[@data-property='saquestiontext_questiontext']/div");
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


        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
    }
}
