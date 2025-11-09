using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions  
{
    public class RulesUIActions : ManagementActor, IManagementActor
    {

        
        public void Navigate()
        {
            PageHome.Instance.Navigate("Rule Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            if (dlg.Displayed)
            {
                dlg.ContinueButtonClick();
            }
            new UpdatePanelRules().SetRuleDescription(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleRuleManagement().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)

            {
                throw new System.Exception("Cannot perform delete. Item to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleRuleManagement().IsExists(code);
        }

        public bool IsClonable => false;
    }
}

