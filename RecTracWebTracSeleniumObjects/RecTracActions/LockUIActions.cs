using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class LockUIActions : ManagementActor, IManagementActor
    {

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            new UpdatePanelLock().SetLockNumber(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();

        }

        public void Delete(string code)
        {
            bool exists = new ModuleLock().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new System.Exception("Cannot perform delete. Seat to delete does not exist.");
            }
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleLock().IsExists(code);
        }

        public void Navigate()
        {
            PageHome.Instance.Navigate("Lock Management");
        }

        public bool IsClonable
        {
            get
            {
                return true;
            }
        }
    }
}
