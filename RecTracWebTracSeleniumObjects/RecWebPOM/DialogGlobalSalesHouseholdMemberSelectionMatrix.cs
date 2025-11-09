using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    /// <summary>
    /// This needs to be instantiated immediately before use as the constructor has logic to make sure the correct dialog is found.
    /// </summary>
    public class DialogGlobalSalesHouseholdMemberSelectionMatrix
    {
        private Element rootDialogElement;

        public DialogGlobalSalesHouseholdMemberSelectionMatrix()
        {
            string dialogTitle = "Global Sales Selection Matrix";
            Element rootCandidate = new Element(By.XPath("//div[@dataautoid='dialog-screen']"));
            Element checkDialogTitle = new Element(rootCandidate, By.XPath(".//div/span"));
            if (checkDialogTitle.Text == dialogTitle)
            {
                rootDialogElement = rootCandidate;
            }
            else
            {
                throw new ApplicationException("Global Sales Selection Matrix Dialog Not Found");
            }
        }

        public List<HouseholdMemberInfo> Members
        {
            get
            {
                List<HouseholdMemberInfo> wip = new List<HouseholdMemberInfo>();
                Elements headersWithNames = new Elements(rootDialogElement, By.TagName("h2"));
                
                foreach (Element headerWithName in headersWithNames)
                {
                    if (!String.IsNullOrEmpty(headerWithName.Text))
                    {
                        HouseholdMemberInfo currentHouseholdMember = new HouseholdMemberInfo();
                        string[] nameSplit = headerWithName.Text.Split(' ');
                        currentHouseholdMember.FirstName = nameSplit[0];
                        currentHouseholdMember.LastName = nameSplit[1];

                        currentHouseholdMember.FirstWebTracSelectableForPurchasableItem =
                            headerWithName.GetFollowingSibling("button");
                        wip.Add(currentHouseholdMember);
                    }
                }

                return wip;
            }
        }

        public void ContinueButtonClick()
        {
            By by = By.XPath("//button[@title='Continue']");
            Button btn = new Button(by);
            btn.Click();
        }
    }
}
