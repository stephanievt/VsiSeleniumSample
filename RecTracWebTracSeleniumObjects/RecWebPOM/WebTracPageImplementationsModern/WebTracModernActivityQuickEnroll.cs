using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernActivityQuickEnroll
    {
        private static WebTracModernActivityQuickEnroll instance;

        private WebTracModernActivityQuickEnroll()
        {

        }

        public static WebTracModernActivityQuickEnroll Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new WebTracModernActivityQuickEnroll();
                }

                return instance;
            }
        }

        public void SetActivityCode(string activityCode)
        {
            By by = By.XPath("//input[@id='arwebmanualentry_primarycode']");
            Textbox txt = new Textbox(by);
            txt.SetText(activityCode);

        }

        public void SetSectionId(string sectionCode)
        {
            By by = By.XPath("//input[@id='arwebmanualentry_secondarycode']");
            Textbox txt = new Textbox(by);
            txt.SetText(sectionCode);
        }

        public void AddToCartClick()
        {
            By by = By.XPath("//input[@id='arwebmanualentry_buttonaddtocart']");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
