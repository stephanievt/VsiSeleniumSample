using System;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    // There is no real reason for singletons for POM. Statics would work fine.
    // Examining with this example for now.
    public static class InquiryModuleHouseholdActivitySection
    {
        private static readonly By bySectionCode = By.XPath(".//td[@data-property='arsection_section']/div");
        private  static readonly By byActivityCode = By.XPath(".//td[@data-property='arsection_activitycode']/div");

        private static readonly By byactivityCodeFromHhInq = By.XPath(".//td[@data-property='sadetail_filelinkcode1']/div");
        private static readonly By byactivitySectionCodeFromHhInq = By.XPath(".//td[@data-property='sadetail_filelinkcode2']/div");


        private static Table DataGrid
        {
            get
            {
                // the identifier on this page is different depending on if it is accessed from HH inquiry
                Table wip;
                try
                {
                    wip = new Table(By.XPath("//table[starts-with(@id, 'arsectioninquiry_datagrid')]"));
                    wip.GetWebElement();


                }
                catch (NoSuchElementException)
                {
                    wip = new Table(By.XPath("//table[starts-with(@id, 'arsectionhhsadetailinquiry_datagrid')]"));
                    wip.GetWebElement();
                }

                return wip;
            }
        }


        public static void RostersButtonClick()
        {
            By by = By.XPath("//button[@title='Rosters']");
            Button btn = new Button(by);
            btn.Click();
        }
        public static void DetailButtonClick()
        {
            By byDetailButton = By.XPath("//button[@title='Detail']");
            Button btn = new Button(byDetailButton);
            btn.Click();
        }

        public static void IncomeExpenseButtonClick()
        {
            By byIncomeExpenseButton = By.XPath("//button[starts-with(@id, 'arsectioninquiry_buttonsamiscincome')]");
            Button btn = new Button(byIncomeExpenseButton);
            btn.Click();
        }

        public static void SelectSection(ActivitySectionInfo actSect)
        {
            SetActivityCodeFilter(actSect.ActivityInfo.ActivityCode);
            SetSectionCodeFilter(actSect.SectionCode);
            DataGrid.SelectRow(1);
        }

        public static void SelectSectionFileLinkCode(ActivitySectionInfo actSect)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            SetActivityCodeFilter(actSect.ActivityInfo.ActivityCode, true);
            SetSectionCodeFilter(actSect.SectionCode, true);
            DataGrid.SelectRow(1);
        }

        // For whatever reason, the exact same page can idenitfy input fields with different values.
        public static void SetActivityCodeFilter(string code, bool byFileLinkeCode1 = false)
        {
            By by;
            if (byFileLinkeCode1)
            {
                by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode1')]");
            }
            else
            {
                by = By.XPath("//input[contains(@name, 'filter_arsection_activitycode')]");
            }

            Textbox txt = new Textbox(by);
            txt.SetText(code, Textbox.KeyToPress.Tab);
        }

        public static void SetSectionCodeFilter(string code, bool byFileLinkCode2 = false)
        {
            By by;
            if (byFileLinkCode2)
            {
                by = By.XPath("//input[contains(@name, 'filter_sadetail_filelinkcode2')]");
            }
            else
            {
                by = By.XPath("//input[contains(@name, 'filter_arsection_section')]");
            }

            Textbox txt = new Textbox(by);
            txt.SetText(code, Textbox.KeyToPress.Tab);
            
        
        }

        public static void SelectSection(string sectionCode)
        {
            foreach (Element row in DataGrid.Rows)
            {
                Element currentSectionCode = new Element(row, bySectionCode);

                currentSectionCode.Highlight();
                if (currentSectionCode.Text == sectionCode)
                {
                    DataGrid.SelectRow(row);
                    break;
                }
                currentSectionCode.Lowlight();
            }
        }

        // The on screen identifiers for some of this are different if accessed from Household inq vs directly from section inq
        // This gets activity data from the Household Inq / Activity Section...
        public static ActivitySectionsInfo GetSectionsFromGridHousehold()
        {
            ActivitySectionsInfo sectionsWip = new ActivitySectionsInfo();
            ActivityInfo activityWip = new ActivityInfo();

            // The by elements don't need to be at the class level
            By byBeginDate = By.XPath(".//td[@data-property='sadetail_begindate']/div");
            By byEndDate = By.XPath(".//td[@data-property='sadetail_enddate']/div");
            By byStatus = By.XPath(".//td[@data-property='sadetail_recordstatus']/div");
            By byTotalAmount = By.XPath(".//td[@data-property='sadetail_totalamount']/div");
            By byTotalPaid = By.XPath(".//td[@data-property='sadetail_totalpaid']/div");
            By byTotalDue = By.XPath(".//td[@data-property='sadetail_totaldue']/div");

            foreach (Element row in DataGrid.Rows)
            {
                ActivitySectionInfo sectionWip = new ActivitySectionInfo();
                row.Highlight();
                Element eleWip = new Element(row, byactivityCodeFromHhInq);
                activityWip.ActivityCode = eleWip.Text;

                eleWip = new Element(row, byactivitySectionCodeFromHhInq);
                sectionWip.ActivityInfo = activityWip;
                sectionWip.SectionCode = eleWip.Text;

                eleWip = new Element(row, byBeginDate);
                sectionWip.BeginDate = Convert.ToDateTime(eleWip.Text);
                eleWip = new Element(row, byEndDate);
                sectionWip.EndDate = Convert.ToDateTime(eleWip.Text);
                eleWip = new Element(row, byStatus);
                sectionWip.Status = (ActivitySectionInfo.SectionStatus) Enum.Parse(typeof(ActivitySectionInfo.SectionStatus), eleWip.Text);
                eleWip = new Element(row, byTotalAmount);
                sectionWip.TotalAmount = eleWip.Text;
                eleWip = new Element(row, byTotalPaid);
                sectionWip.TotalPaid = eleWip.Text;
                eleWip = new Element(row, byTotalDue);
                sectionWip.TotalDue = eleWip.Text;



                // Do not add activity sections ships with RecTrac. 
                if (sectionWip.ActivityInfo.ActivityCode != DefaultDataValuesConstants.Instance.ActivityCodeExistsOnInstall &&
                    sectionWip.SectionCode != DefaultDataValuesConstants.Instance.ActivityCodeExistsOnInstall)
                {
                    sectionsWip.AddActivitySectionInfo(sectionWip);
                }

                

                row.Lowlight();
            }

            return sectionsWip;
        }
    

        public static ActivitySectionsInfo GetSectionsFromDataGrid()
        {
            ActivitySectionsInfo sectionsWip = new ActivitySectionsInfo();
            ActivityInfo activityWip = new ActivityInfo();

            foreach (Element row in DataGrid.Rows)
            {
                ActivitySectionInfo sectionWip = new ActivitySectionInfo();
                row.Highlight();
                Element eleWip = new Element(row, byActivityCode);
                activityWip.ActivityCode = eleWip.Text;

                eleWip = new Element(row, bySectionCode);
                sectionWip.ActivityInfo = activityWip;
                sectionWip.SectionCode = eleWip.Text;

                // Do not add activity sections ships with RecTrac. 
                if (sectionWip.ActivityInfo.ActivityCode != DefaultDataValuesConstants.Instance.ActivityCodeExistsOnInstall &&
                    sectionWip.SectionCode != DefaultDataValuesConstants.Instance.ActivityCodeExistsOnInstall)
                {
                    sectionsWip.AddActivitySectionInfo(sectionWip);
                }

                row.Lowlight();
            }

            return sectionsWip;
        }

        public static void FeeGlButtonClick()
        {
            By by = By.XPath("//button[@title='Fee And GL']");
            Button btn = new Button(by);
            btn.Click();
        }

        public static void QuestionsAnswersButtonClick()
        {
            By by = By.XPath("//button[@title='Questions/Answers']");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
