using System.Collections;
using System.Collections.Generic;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class InquiryModuleActivityHistory
    {
        private static InquiryModuleActivityHistory instance;

        private InquiryModuleActivityHistory()
        {

        }

        public static InquiryModuleActivityHistory Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new InquiryModuleActivityHistory();
                }

                return instance;
            }
        }
        
        public Table DataTable => new Table(By.XPath("//table[starts-with(@id, 'arsectionhhsadetailinquiry_datagrid')]"));

        public ActivityHistories GetAllActivityHistory()
        {
            ActivityHistories wip = new ActivityHistories();
            By byActivityCode = By.XPath(".//td[@data-property='sadetail_filelinkcode1']/div");
            By bySectionCode = By.XPath(".//td[@data-property='sadetail_filelinkcode2']/div");
            By byStatus = By.XPath(".//td[@data-property='sadetail_recordstatus']/div");
            By byTotalAmount = By.XPath(".//td[@data-property='sadetail_totalamount']/div");
            

            Table table = DataTable;
            table.Highlight();

            foreach (Element row in DataTable.Rows)
            {
                ActivityHistory current = new ActivityHistory();
                current.ActivityCode = new Element(row, byActivityCode).Text;
                current.SectionCode = new Element(row, bySectionCode).Text;
                current.Status = new Element(row, byStatus).Text;
                current.TotalAmount = new Element(row, byTotalAmount).Text;
                wip.Add(current);
            }

            return wip;
        }


        public class ActivityHistories : IEnumerable<ActivityHistory>
        {
            private readonly IList<ActivityHistory> _activityHistories = new List<ActivityHistory>();

            public int Count => _activityHistories.Count;

            public ActivityHistory this[int i] => _activityHistories[i];


            public void Add(ActivityHistory add)
            {
                _activityHistories.Add(add);
            }

           

            public IEnumerator<ActivityHistory> GetEnumerator()
            {
                return _activityHistories.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            public bool Equals(ActivityHistories compareTo)
            {
                if (this.Count != compareTo.Count)
                {
                    return false;
                }

                // this is an ORDERED equality
                for (int i = 0; i < this.Count - 1; i++)
                {
                    if (this[i].ActivityCode != compareTo[i].ActivityCode)
                    {
                        return false;
                    }

                    if (this[i].SectionCode != compareTo[i].SectionCode)
                    {
                        return false;
                    }

                    if (this[i].Status != compareTo[i].Status)
                    {
                        return false;

                    }

                    if (this[i].TotalAmount != compareTo[i].TotalAmount)
                    {
                        return false;
                    }
                }

                return true;
            }
        }
        public class ActivityHistory
        {
            public string ActivityCode { get; set; }
            public string SectionCode { get; set; }
            public string Status { get; set; }

            public string TotalAmount { get; set; }

        }
    }
}
