using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class WebtracGraphicalManagementUIActions
    {
        public void Navigate()
        {
            ModuleWebtracGraphicalManagement.Instance.Navigate();
        }

        public void ImportFile(string fileSpecification)
        {
            ModuleWebtracGraphicalManagement.Instance.ImportClick();
            DialogImport.Instance.DoImport(fileSpecification);

        }

        public void MarkItemDone(string item)
        {
            ModuleWebtracGraphicalManagement.Instance.RefreshClick();
            ModuleWebtracGraphicalManagement.Instance.SelectItem(item);
            ModuleWebtracGraphicalManagement.Instance.DoneClick();

        }
    }
}
