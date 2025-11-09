using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleMembershipItem
    {

        private static InquiryModuleMembershipItem instance;
        private readonly By byPassCodeFilter = By.CssSelector("input[name*=filter_sadetail_filelinkcode1]");
        private readonly By byPassCodeCell = By.CssSelector("td[data-property='sadetail_filelinkcode1']");
        private readonly By byDatagrid = By.CssSelector("table[id^=pmpasshhsadetailinquiry_datagrid]");

        public Table DataTable => new Table(byDatagrid);

        private InquiryModuleMembershipItem()
        {

        }

        public static InquiryModuleMembershipItem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleMembershipItem();
                }
                return instance;
            }
        }

        public bool PassCodeExists(string passCode)
        {
            return DataTable.IsItemExists(byPassCodeCell, passCode);

        }

        /// <summary>  Determines the presence of the pass by the Pass Code and Total Amount.</summary>
        /// <param name="memberInfo">The member information.</param>
        /// <returns>
        ///   <c>true</c> if a purchase was made for this pass code and total amount, <c>false</c> otherwise.</returns>
        public bool PassPresent(MembershipInfo memberInfo)
        {
            bool itemExistsInTable = DataTable.IsItemExists(byPassCodeCell, memberInfo.PassCode);
            if (itemExistsInTable)
            {
                // DataTable isitemexists above has already performed filter. So the desired row is row 1.
                string totalAmount = GetTotalAmountForRowIndex(1);
                if (totalAmount == memberInfo.Fee)
                {
                    return true;
                }
            }

            return false;
        }

        public string GetTotalAmountForRowIndex(int rowIndex)
        {
            Element row = DataTable.Row(rowIndex);
            By byTotalFee = By.XPath(".//td[@data-property='sadetail_totalamount']/div/span");
            Element eleAmount = new Element(row, byTotalFee);
            return eleAmount.Text;
        }

        public string PassCodeFilter
        {
            get
            {
                return new Textbox(byPassCodeFilter).Value;
            }

            set
            {
                new Textbox(byPassCodeFilter).SetText(value);
            }
        }

    }
}
