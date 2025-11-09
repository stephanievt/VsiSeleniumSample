using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class MaintracFacilityUIActions : ManagementActor, IManagementActor
    {

        private readonly UpdatePanelMaintracFacililty panel = new UpdatePanelMaintracFacililty();
        private readonly ModuleMaintracFacility module = new ModuleMaintracFacility();


        public void Navigate()
        {
            PageHome.Instance.Navigate("MainTrac Facility Management");
        }

        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public string AssetCategory { get; set; }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            panel.SetFacilityCode(code);
            if (String.IsNullOrEmpty(AssetCategory))
            {
                panel.SetCategoryByText(DefaultDataValuesConstants.Instance.AssetCategoryFacility);
            }
            else
            {
                panel.SetCategoryByText(AssetCategory);
            }

            panel.SaveButtonClick();
        }

        public void Delete(string code)
        {
            IsExists(code);
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            module.DataGrid.SelectRow(1);
            new ModuleCommon().DoDeleteEntire();
        }

        public bool IsExists(string code)
        {
            By byCellToSearch = By.XPath("//td[@data-property='mtfacility_facilitycode']");
            module.DoPrimaryFilter(code);
            return module.DataGrid.IsItemExists(byCellToSearch, code);
        }

        public bool IsClonable => true;
    }
}
