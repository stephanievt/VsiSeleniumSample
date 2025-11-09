using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class QuestionsUIActions : ManagementActor, IManagementActor
    {

        public enum QuestionTypes
        {
            Visit,
            Purchase,
            SystemReservations
        }

        public QuestionsUIActions()
        {
            QuestionType = QuestionTypes.Visit; // default
        }


        public QuestionTypes QuestionType { get; set; }

        public void Navigate()
        {
            new PageHome().Navigate("Question Management");
        }

        public void Add(string code)
        {
            UpdatePanelQuestions panel = new UpdatePanelQuestions();
            new ModuleCommon().AddButtonClick();
            panel.SetQuestionType(QuestionType);
            panel.SetQuestionText(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleQuestionManagement().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)

            {
                throw new System.Exception("Cannot perform delete. Item to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleQuestionManagement().IsExists(code);
        }

        public bool IsClonable => true;
        

        public string QuestionTypeString
        {
            get
            {
                //"System ReservationsButton"
                switch (QuestionType)
                {
                    case QuestionTypes.Purchase:
                        return "Purchase";

                    case QuestionTypes.Visit:
                        return "Visit";

                    case QuestionTypes.SystemReservations:
                        return "System ReservationsButton";

                    default:
                        return null;
                }
            }
        }

        // Different UI sequence requires NEW Clone method that hides the base method in CrudItem
        public new void Clone(string code)
        {
            UpdatePanelQuestions panel = new UpdatePanelQuestions();
            string clonedValue = "Cloned Question: " + code;
            new ModuleCommon().CloneButtonClick();
            DialogFileMaintenanceClone dlg = new DialogFileMaintenanceClone();
            dlg.ContinueButtonClick();

            // The standard RecTrac clone behavior asks for a new code. Questions does not. In order for hte remainder of the CrudClone to work, the code pattern must be observed.
            this.IsExists(clonedValue);
            string newClonedValue = code + GenericConstantHelper.CloneSuffix;
            new ModuleCommon().ChangeButtonClick();
            panel.SetQuestionText(newClonedValue);
            panel.SaveButtonClick();

        }
    }
}
