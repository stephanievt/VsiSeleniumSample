using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernFamilyMemberSelection
    {
        private static WebTracModernFamilyMemberSelection instance;

        private WebTracModernFamilyMemberSelection()
        {

        }

        public static WebTracModernFamilyMemberSelection Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new WebTracModernFamilyMemberSelection();
                }

                return instance;
            }
        }

        public void ClickLastMember()
        {
            By by = By.XPath("//input[starts-with(@id, 'matrix')]");
            Elements eles = new Elements(by);
            eles[eles.Count - 1].Click();
        }

        public void ContinueClick()
        {
            By by = By.XPath("//input[@title='Continue']");
            Button btn = new Button(by);
            btn.Click();

        }
    }
}
