using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class SystemCodesUIActions : ManagementActor, IManagementActor
    {
        private readonly string navigator = "System Code Management";
        public void Navigate()
        {
            PageHome.Instance.Navigate(navigator);

        }

        public void Add(string code)
        {
            UpdatePanelSystemCode panel = new UpdatePanelSystemCode();

            new ModuleCommon().AddButtonClick();
            panel.SetCode(code);
            panel.SetType(DefaultDataValuesConstants.Instance.SystemCodeType);

            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            IsExists(code);
            DeleteSelected();
        }

        public void Delete(string type, string code)
        {
            new ModuleSystemCode().IsExists(type, code);
            DeleteSelected();

        }

        private void DeleteSelected()
        {
            new ModuleCommon().ClickMoreButton();
            new ModuleCommon().DeleteButtonClick();
            DialogInformation dlg = new DialogInformation();
            dlg.ClickButtonByButtonTitle("Yes");
        }

        public bool IsExists(string code)
        {
            return new ModuleSystemCode().IsExists(code);
        }

        public bool IsClonable => true;

        public void ImportSystemCodeItem(string sFilePathandName)
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            new ModuleCommon().ClickMoreButton();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            new ModuleCommon().ClickImportMenu();
            DialogImport.Instance.DoImport(sFilePathandName);
        }
    }
}
