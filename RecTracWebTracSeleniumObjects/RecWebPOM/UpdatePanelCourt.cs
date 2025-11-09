using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelCourt : UpdatePanelsCommonButtons, IUpdatePanel
    {
        
        public void SetChangeValue(string value)
        {
            new UpdatePanelFacility().SetChangeValue(value);
        }
    }
}
