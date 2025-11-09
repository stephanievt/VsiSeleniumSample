namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    /// <summary>
    ///   <para>
    /// This interface is for use with MODULE pages - where module pages are the pages that contain a header table with filter text boxes and a data grid with the list of items for the given module.
    /// </para>
    ///   <para>This interface allows similar pages to be acted on in the same ways as with the Crud and Clone test. </para>
    /// </summary>
    public interface IModule
    {

        Table DataGrid { get; }

        /// <summary>  This method performs actions in the filter text box.</summary>
        void DoPrimaryFilter(string value);

        string GetChangedText();
        bool IsExists(string code);

        bool DefaultCheckChangeBehavior { get; }

        string DefaultChangedText { get; }


        void ChangeButtonClick();
        void CloseActiveTabEntire();
    }
}
