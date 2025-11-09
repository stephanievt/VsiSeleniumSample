using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class DialogPreviewQuestionsShippedQuestions : ModalPanel
    {
        public DialogPreviewQuestionsShippedQuestions() : base("dialog-screen-arsectionhhsadetailinquiry_buttonquestions")
        {

        }

        public bool ReservationMaintenanceCodeVisible
        {
            get
            {
                // Get label
                By byLabel = By.XPath(".//span[text()='Reservation Maintenance Code']");
                By byInput = By.XPath(".//input");

                Element eleLabel = new Element(this, byLabel);
                // root element for input field.
                Element eleInputRoot = eleLabel.GetParentElement("label");
                eleInputRoot = eleInputRoot.GetParentElement("div");
                Element eleQuestionInput = new Element(eleInputRoot, byInput);
                return eleQuestionInput.Visible;
            }
        }

        public string ReservationPurposeAnswer
        {
            get
            {
                
                // Get label
                By byLabel = By.XPath(".//span[text()='Reservation Purpose']");
                By byInput = By.XPath(".//input");

                Element eleLabel = new Element(this, byLabel);
                // root element for input field.
                Element eleInputRoot = eleLabel.GetParentElement("label");
                eleInputRoot = eleInputRoot.GetParentElement("div");
                Element eleQuestionInput = new Element(eleInputRoot, byInput);
                return eleQuestionInput.GetAttribute("value");
            }
        }

        public string ReservationMaintenanceCommentsAnswer
        {
            get
            {
                // Get label
                By byLabel = By.XPath(".//span[text()='Reservation Maintenance Comments']");
                By byInput = By.XPath(".//textarea");

                Element eleLabel = new Element(this, byLabel);
                // root element for input field.
                Element eleInputRoot = eleLabel.GetParentElement("label");
                eleInputRoot = eleInputRoot.GetParentElement("div");
                Element eleQuestionInput = new Element(eleInputRoot, byInput);
                return eleQuestionInput.GetAttribute("value");
            }
        }
    }
}
