namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    /// <summary>
    ///  Many module management screens and actions within RecTrac are very similar. In order for like tests to act together (example Crud and Clone), implementing this interface is recommended for Management Actors that perform reusable things like Navigating to the Management page for the module, Adding a module item...
    /// </summary>
    public interface IManagementActor
    {
        void Navigate();
        void Add(string code);

        void Delete(string code);

        void Delete();

        bool IsExists(string code);

        void Clone(string code);

        bool IsClonable { get; }
    }
}
