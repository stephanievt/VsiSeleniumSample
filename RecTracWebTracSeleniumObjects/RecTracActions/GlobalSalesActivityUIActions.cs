using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GlobalSalesActivityUIActions
    {

        public void AddItemToCartNoQuestions(string activityCode, string sectionCode)
        {
            GlobalSalesActivityPage.Instance.ClickActivityTab();
            new ModuleCommon().SelectDataGridOptions(ModuleCommon.DataGridOptions.ClearFilters);
            GlobalSalesActivityPage.Instance.SetActivityCodeFilter(activityCode);
            GlobalSalesActivityPage.Instance.SetSectionCodeFilter(sectionCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesActivityPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();

        }
        public void AddItemToCartNoQuestions(string activityCode)
        {
            GlobalSalesActivityPage.Instance.ClickActivityTab();
            new ModuleCommon().SelectDataGridOptions(ModuleCommon.DataGridOptions.ClearFilters);
            GlobalSalesActivityPage.Instance.SetActivityCodeFilter(activityCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesActivityPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
        }

        public void AddItemToCart(string activityCode, string sectionCode, string titleForQuestions)
        {
            GlobalSalesActivityPage.Instance.ClickActivityTab();
            new ModuleCommon().SelectDataGridOptions(ModuleCommon.DataGridOptions.ClearFilters);
            GlobalSalesActivityPage.Instance.SetActivityCodeFilter(activityCode);
            GlobalSalesActivityPage.Instance.SetSectionCodeFilter(sectionCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesActivityPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Dialog dlgQuestions = new Dialog(titleForQuestions);
            dlgQuestions.ContinueButtonClick();

        }
        public void AddItemToCart(string activtyCode, string titleForQuestions)
        {
            GlobalSalesActivityPage.Instance.ClickActivityTab();
            GlobalSalesActivityPage.Instance.SetActivityCodeFilter(activtyCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesActivityPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            Dialog dlgQuestions = new Dialog(titleForQuestions);
            dlgQuestions.ContinueButtonClick();

        }

        // This method is useful when an activity code only has one section or only the first section is desired.
        public void AddItemToCart(string activityCode)
        {
            GlobalSalesActivityPage.Instance.ClickActivityTab();
            GlobalSalesActivityPage.Instance.SetActivityCodeFilter(activityCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesActivityPage.Instance.DataTable.SelectRow(1);
            GlobalSalesPageMain.Instance.AddToCartButtonClick();
            GlobalSalesUIActions gsActions = new GlobalSalesUIActions();
            gsActions.ContinueOnQuestions();

        }

        public void FilterActivityAndSelect(string activityCode)
        {
            GlobalSalesActivityPage.Instance.ClickActivityTab();
            GlobalSalesActivityPage.Instance.SetActivityCodeFilter(activityCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            GlobalSalesActivityPage.Instance.DataTable.SelectRow(1);

        }

        public bool SectionExistsInGrid(string activityCode, string sectionCode)
        {
            GlobalSalesActivityPage.Instance.ClickActivityTab();
            new ModuleCommon().SelectDataGridOptions(ModuleCommon.DataGridOptions.ClearFilters);
            GlobalSalesActivityPage.Instance.SetActivityCodeFilter(activityCode);
            GlobalSalesActivityPage.Instance.SetSectionCodeFilter(sectionCode);
            if (GlobalSalesActivityPage.Instance.DataTable.RowCount == 1)
            {
                return true;
            }

            return false;
        }


        // Clicks activity tab, sets activity code filter, Clicks all rows and clicks Add to cart
        public void AddAllSectionsForActivitytoCart(string activityCode)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            GlobalSalesActivityPage.Instance.ClickActivityTab();
            GlobalSalesActivityPage.Instance.SetActivityCodeFilter(activityCode);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            foreach (var row in GlobalSalesActivityPage.Instance.DataTable.Rows)
            {
                row.Click();
            }

            GlobalSalesPageMain.Instance.AddToCartButtonClick();
            
        }
    }
}
