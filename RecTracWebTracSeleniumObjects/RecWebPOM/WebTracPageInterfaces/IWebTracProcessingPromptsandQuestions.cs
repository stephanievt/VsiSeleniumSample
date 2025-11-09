using RecTracWebTracSeleniumObjects.InstanceDataModel;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces
{
    public interface IWebTracProcessingPromptsandQuestions
    {
        void ContinueInputClickByTitle();
        void IAgreeCheckboxClick(); 

        void SetValueWithCopy(Questions questions);

        void YesClick();

        void CopyQuestionsClick();

        string IssueMessageText
        {
            get;
        }

        void ContinueButtonClick();

        void SelectSigningMethod(WaiverSigningMethod.WaiverSigngingMethod method);

        void SetTypedNameOfAdultSignee(string name);

        void Sign();

        bool WaiversDisplayed
        {
            get;
        }

        string ErrorMessageText
        {
            get;
        }

        string AdultSingeeValue
        {
            get;
        }

        bool IsSigneeRequiredMessageDisplayed
        {
            get;
        }

        Questions Questions
        {
            get;
        }
    }
}