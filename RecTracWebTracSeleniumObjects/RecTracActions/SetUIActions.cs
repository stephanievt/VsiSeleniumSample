using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class SetUIActions :ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("Set Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            new UpdatePanelSet().SetDescription(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleSetManagement().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new System.Exception("Cannot perform delete. Item to delete does not exist.");
            }
            base.Delete();
        }
        
        public bool IsExists(string code)
        {
            return new ModuleSetManagement().IsExists(code);
        }

        public bool IsClonable => true;
    }
}
