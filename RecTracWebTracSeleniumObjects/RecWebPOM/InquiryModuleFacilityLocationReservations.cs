using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    
    public class InquiryModuleFacilityLocationReservations
    {

        private readonly By byFeeandGlButton = By.XPath("//button[@title='Fee And GL']");

        private InquiryModuleFacilityLocationReservations() { }

        private static InquiryModuleFacilityLocationReservations instance;

        public static InquiryModuleFacilityLocationReservations Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleFacilityLocationReservations();
                }

                return instance;
            }
        }

        public void FeeAndGLButtonClick()
        {
            Button btn = new Button(byFeeandGlButton);
            btn.Click();            
        }

        public bool FeeandGlButtonEnabled
        {
            get
            {
                Button btn = new Button(byFeeandGlButton);
                return btn.Enabled;
            }
        }

        public void QuestionsAnswersButtonClick()
        {
            By by = By.XPath("//button[@title='Questions/Answers']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void BackButtonClick()
        {
            By by = By.XPath("//button[@title='Back']");
            Button btn = new Button(by);
            btn.Click();
        }

        public void CloseMessage(string message)
        {            
            Dialog dialog = new Dialog(message);
            dialog.CloseDialogByCloseButton();
        }
    }
}
