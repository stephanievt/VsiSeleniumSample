using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelTrip : UpdatePanelsCommonButtons, IUpdatePanel
    {
        private static readonly By byDepartDate = By.Name("tptrip_departuredate");
        private static readonly By byReturnDate = By.Name("tptrip_returndate");
        private static readonly By byShortDescription = By.Name("tptrip_shortdescription");

        private readonly By byTripCode = By.Name("tptrip_tripcode");


        public void SetTripCode(string value)
        {
            Textbox txt = new Textbox(byTripCode);
            txt.SetText(value);
        }

        public void SetDepartureDate(DateTime date)
        {
            DatePicker picker = new DatePicker(byDepartDate);
            picker.SetDate(date);
        }

        public void SetReturnDate(DateTime date)
        {
            DatePicker picker = new DatePicker(byReturnDate);
            picker.SetDate(date);
        }

        public void SetShortDescription(string value)
        {
            Textbox txt = new Textbox(byShortDescription);
            txt.SetText(value);
        }
        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }
    }
}
