using System.ComponentModel;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InventoryPostingMain
    {

        private static InventoryPostingMain instance;

        private InventoryPostingMain()
        {

        }

        public static InventoryPostingMain Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InventoryPostingMain();
                }

                return instance;
            }
        }
        public enum PostingOptions
        {
            // ADd more values easily here as needed.
            [Description("Physical Count")]
            PhysicalCount,
            [Description("Post Orders")]
            PostOrders

        }


        public void SelectPostingOption(PostingOptions option)
        {
            SelectAggregate sele = new SelectAggregate("inventoryposting_postingoption");
            string optionString = GeneralHelpers.GetEnumDescription(option);
            sele.SelectItem(optionString);
        }

        public void SelectButtonClick()
        {
            By by = By.XPath("//button[starts-with(@id, 'inventoryposting_buttonselect')]");
            Elements buttons = new Elements(by);
            foreach (Element button in buttons)
            {
                if (button.Visible)
                {
                    button.Click();
                }
            }
        }
    }
}
