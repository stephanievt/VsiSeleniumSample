using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelGolfCourse : UpdatePanelsCommonButtons, IUpdatePanel
    {
        private readonly By byGolfCourse = By.CssSelector("input[name='grcourse_golfcourse']");
        private readonly By byCourseName = By.CssSelector("input[name='grcourse_name']");
        private readonly By byTeeDesc1 = By.CssSelector("input[name='grcourse_teedescription1']");

        public void SetChangeValue(string value)
        {
            SetTeeDesc1(value);
        }

        public void SetGolfCourseNumber(int courseNumber)
        {
            new Textbox(byGolfCourse).SetText(courseNumber.ToString(), Textbox.MaskType.Numeric);
        }

        public void SetGolfCourseName(string value)
        {
            new Textbox(byCourseName).SetText(value);
        }

        public void SetTeeDesc1(string value)
        {
            Textbox el = new Textbox(byTeeDesc1);
            if (el.Exists && !el.Visible)
            {
                Group grp = new Group(el);
                if (grp.Exists && grp.Collapsed)
                {
                    grp.Collapsed = false;
                }
            }
            el.SetText(value);
        }
    }
}
