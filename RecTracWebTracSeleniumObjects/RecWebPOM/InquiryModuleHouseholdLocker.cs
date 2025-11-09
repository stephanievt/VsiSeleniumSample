using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleHouseholdLocker
    {
        private static InquiryModuleHouseholdLocker instance;

        private InquiryModuleHouseholdLocker()
        {

        }

        public static InquiryModuleHouseholdLocker Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleHouseholdLocker();
                }

                return instance;
            }
        }

        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'lklockerhhsadetailinquiry_datagrid')]"));

        public void SetLockerCodeFilter(string code)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode2')]");
            Textbox ele = new Textbox(by);
            ele.SetText(code);

        }

        public void SetLockerRoomFilter(string value)
        {
            By by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]");
            Textbox ele = new Textbox(by);
            ele.SetText(value);

        }

        public bool Exists(LockerInfo locker)
        {
            SetLockerCodeFilter(locker.LockerCode);
            SetLockerRoomFilter(locker.LockerRoom);
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            if (DataTable.RowCount >= 1)
            {
                DataTable.SelectRow(1);
                return true;
            }

            return false;
        }
    }
}
