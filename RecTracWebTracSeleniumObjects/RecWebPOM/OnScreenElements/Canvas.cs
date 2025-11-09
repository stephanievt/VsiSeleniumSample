using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements
{
    public class Canvas : Element
    {
        
        public Canvas()
        {
            Finder  = By.TagName("canvas");
        }

        // I am making an assumption at this time that there will be only one CANVAS tag on a page.
        public void WriteOnCanvas()
        {
            
            IWebElement element = GetWebElement();
            Actions builder = new Actions(BrowserWindow.GetInstance().Driver);
            IAction drawAction = builder.MoveToElement(element, 135, 15) //start points x axis and y axis. 
                .Click()
                .MoveByOffset(200, 60) // 2nd points (x1,y1)
                .Click()
                .MoveByOffset(100, 70)// 3rd points (x2,y2)
                .DoubleClick()
                .Build();
            drawAction.Perform();

        }
    }
}
