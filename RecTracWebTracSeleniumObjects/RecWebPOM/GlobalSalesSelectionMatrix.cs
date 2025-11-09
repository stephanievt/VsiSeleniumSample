using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    /// <summary>
    /// This corresponds to the dialog with the title Global Sales Selection Matrix which can be displayed when multiple
    /// family members and/or multiple items need to be selected.
    /// </summary>
    public class GlobalSalesSelectionMatrix
    {
        private static GlobalSalesSelectionMatrix instance;
        private static readonly By byContinueButton = By.XPath("//button[@title='Continue']");
        private readonly Element parentDialogDiv;

        private GlobalSalesSelectionMatrix()
        {
            By byParentDiv = By.XPath("//div[@dataautoid='dialog-screen']");
            parentDialogDiv = new Element(byParentDiv);
            // test that the title is correct
            By byTitle = By.XPath(".//div/span");
            Element title = new Element(parentDialogDiv, byTitle);
            if (title.Text != "Global Sales Selection Matrix")
            {
                throw new ApplicationException("Global Sales Selection Matrix not displayed.");
            }
        }

        public static GlobalSalesSelectionMatrix Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GlobalSalesSelectionMatrix();
                }

                return instance;
            }
        }

        /// <summary> Clicks the select all checkbox for the provided member. The target of the select all button must be acheived through the containing element for the member.</summary>
        /// <param name="memberFirstName">First name of the member.</param>
        /// <param name="memberLastName">Last name of the member.</param>
        public void SelectAllForMember(string memberFirstName, string memberLastName)
        {
            string memberName = memberFirstName + " " + memberLastName;
            // Find the div for the desired member that contains the item to select.
            By byNameHeader = By.XPath("//h2[text()='" + memberName + "']/..");
            Element ele = new Element(byNameHeader);
            ele.Highlight();

            By btnSelectAll = By.XPath("//button[@title = 'Select All']");
            Button btn = new Button(btnSelectAll);
            btn.Click();
        }

        public void SetCrossReference(string crossReference)
        {
            By byCrossReferenceInput = By.XPath("//input[@name='processingprompts_xrefprompt']");
            By.XPath("//button[@title='Continue']");
            Textbox txt = new Textbox(byCrossReferenceInput);
            txt.SetText(crossReference);
        }

        public void ContinueButtonClick()
        {
            Button btn = new Button(byContinueButton);
            btn.Click();
        }

        public bool FamilyMemberPresent(string memberFirstName, string memberLastName)
        {
            string memberName = memberFirstName + " " + memberLastName;
            // Find the div for the desired member that contains the item to select.
            By byNameHeader = By.XPath(".//h2[text()='" + memberName + "']/..");
            try
            {
                Element ele = new Element(parentDialogDiv, byNameHeader);
                if (!ele.Exists && !ele.Visible)
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }
    }
}
