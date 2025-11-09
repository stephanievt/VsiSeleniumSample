using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleInventoryDetail
    {
        private static InquiryModuleInventoryDetail instance;

        private InquiryModuleInventoryDetail()
        {

        }


        public static InquiryModuleInventoryDetail Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleInventoryDetail();
                }

                return instance;
            }
        }

        public Table DataGrid => new Table(By.XPath("//table[starts-with(@id, 'psinventorysadetailinquiry_datagrid')]"));

        private Button FeeAndGl => new Button(By.XPath("//button[@title='Fee And GL']"));

        private Button QuestionsAnswers => new Button(By.XPath("//button[@title='Questions/Answers']"));

        private Button Back => new Button(By.XPath("//button[@title='Back']"));

        public bool IsFeeAndGlButtonEnabled => FeeAndGl.Enabled;

        public bool IsQuestionsAnswersButtonEnabled => QuestionsAnswers.Enabled;

        public bool IsBackButtonAEnabled => Back.Enabled;

        public void BackButtonClick()
        {
            Back.Click();
        }

    }
}
