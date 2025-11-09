using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleTrip
    {
        public static InquiryModuleTrip instance;

        private InquiryModuleTrip()
        {

        }

        public static InquiryModuleTrip Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleTrip();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'tptripinquiry_datagrid')]/tbody"));

        public void SetTripCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_tptrip_tripcode')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);

        }

        public int FirstEnrollCount
        {
            get
            {
                By by = By.XPath(".//td[@data-property='tptrip_enrollcount']/div/span");
                Element ele = DataTable.Row(0).GetChildElement(by);
                return Convert.ToInt32(ele.Text);
            }
        }

        public int FirstMaxCount
        {
            get
            {
                By by = By.XPath(".//td[@data-property='tptrip_maxcount']/div/span");
                Element ele = DataTable.Row(0).GetChildElement(by);
                return Convert.ToInt32(ele.Text);
            }
        }
    }
}
