using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecTracActions;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelQuestions : UpdatePanelsCommonButtons, IUpdatePanel
    {


        public void SetDefaultValue(string value)
        {
            By by = By.XPath("//input[@name='saquestiontext_fieldvalue']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetChangeValue(string value)
        {
            SetDefaultValue(value);
        }

        public void SetQuestionText(string value)
        {
            By by = By.XPath("//input[@name='saquestiontext_questiontext']");
            Textbox txt = new Textbox(by);
            txt.SetText(value);
        }

        public void SetQuestionType(QuestionsUIActions.QuestionTypes questionType)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            SelectMulti sele = new SelectMulti("saquestiontext_questiontype");
            QuestionsUIActions qActions = new QuestionsUIActions();
            qActions.QuestionType = questionType;

            sele.SelectItem(qActions.QuestionTypeString);

        }
    }
}
