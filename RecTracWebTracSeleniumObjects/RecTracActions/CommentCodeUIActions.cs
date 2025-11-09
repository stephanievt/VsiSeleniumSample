using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class CommentCodeUIActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("Comment Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            if (dlg.Displayed)
            {
                dlg.ContinueButtonClick();
            }
            UpdatePanelCommentCode update = new UpdatePanelCommentCode();
            update.SetCommentCode(code);
            update.SetRecordType(DefaultDataValuesConstants.Instance.DefaultCommentCodeRecordType);
            update.SaveButtonClick();

        }

        public void Delete(string code)
        {
            ModuleCommentCode modCommentCode = new ModuleCommentCode();
            bool isExists = modCommentCode.IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!isExists)

            {
                throw new System.Exception("Cannot perform delete. Item to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            ModuleCommentCode modCommentCode = new ModuleCommentCode();
            return modCommentCode.IsExists(code);
        }

        public bool IsClonable => true;
    }
}
