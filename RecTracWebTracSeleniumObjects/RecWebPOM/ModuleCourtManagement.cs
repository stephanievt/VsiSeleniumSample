using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class ModuleCourtManagement : ModuleCommon, IModule
    {

        public bool DefaultCheckChangeBehavior => true;

        public string DefaultChangedText => null;
        public Table DataGrid => new ModuleFacilityManagement().DataGrid;

        public void DoPrimaryFilter(string value)
        {
            new ModuleFacilityManagement().DoPrimaryFilter(value);
        }

        public string GetChangedText()
        {
            return new ModuleFacilityManagement().GetChangedText();
        }

        public bool IsExists(string code)
        {
            return new ModuleFacilityManagement().IsExists(code);
        }
    }
}
