using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class GolfCourseUIActions : ManagementActor, IManagementActor
    {
        public void Navigate()
        {
            PageHome.Instance.Navigate("Golf Course Management");
        }

        public void Add(string code)
        {
            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dialog = new DialogDefaultRecordAdd();
            if (dialog.Displayed)
            {
                dialog.ContinueButtonClick();
            }            

            UpdatePanelGolfCourse updatePanelPage = new UpdatePanelGolfCourse();
            updatePanelPage.SetGolfCourseNumber(new Random().Next(1, 99));
            updatePanelPage.SetGolfCourseName(code);
            
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            bool exists = new ModuleGolfCourse().IsExists(code);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            if (!exists)
            {
                throw new Exception("Cannot perform delete. Golf course to delete does not exist.");
            }

            Delete();
        }

        public bool IsExists(string code)
        {
            return new ModuleGolfCourse().IsExists(code);
        }

        public bool IsClonable => false;
    }
}
