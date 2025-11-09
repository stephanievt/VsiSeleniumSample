using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class InventoryPostingUIActions
    {
        private const string navigatorText = "Inventory Posting";

        public void Navigate()
        {
            PageHome.Instance.Navigate(navigatorText);
        }

        public void SelectOption(InventoryPostingMain.PostingOptions option)
        {
            InventoryPostingMain.Instance.SelectPostingOption(option);
        }

    }
}
