using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleHouseholdTicket
    {
        private static InquiryModuleHouseholdTicket instance;

        private InquiryModuleHouseholdTicket()
        {

        }

        public static InquiryModuleHouseholdTicket Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleHouseholdTicket();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'psticketmainhhsadetailinquiry_datagrid')]"));

        public void SetTicketCodeFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]");
            Textbox txt = new Textbox(by);
            txt.SetText(value, Textbox.KeyToPress.Enter);
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public TicketInfo FirstTicket
        {
            get
            {
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                TicketInfo ticket = new TicketInfo();

                By byContainer = By.XPath(".//tbody/tr");
                Element eleContainer = new Element(DataTable, byContainer);

                By byCode = By.XPath(".//td[@data-property='sadetail_filelinkcode1']");
                Element eleCode = new Element(eleContainer, byCode);
                ticket.Code = eleCode.Text;

                By byDate = By.XPath(".//td[@data-property='sadetail_begindate']");
                Element eleDate = new Element(eleContainer, byDate);
                ticket.EventDate = eleDate.Text;

                By byTotalAmount = By.XPath(".//td[@data-property='sadetail_totalamount']");
                Element eleTotalAmount = new Element(eleContainer, byTotalAmount);
                ticket.TotalAmount = eleTotalAmount.Text;

                By byAmountPaid = By.XPath(".//td[@data-property='sadetail_totalpaid']");
                Element eleTotalPaid = new Element(eleContainer, byAmountPaid);
                ticket.TotalPaid = eleTotalPaid.Text;

                return ticket;
            }
        }
    }
}
