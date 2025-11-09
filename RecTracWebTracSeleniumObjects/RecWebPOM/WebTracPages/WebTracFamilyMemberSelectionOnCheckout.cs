using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracFamilyMemberSelectionOnCheckout : IWebTracFamilyMemberSelectionOnCheckout
    {
        private readonly By byFormContainer = By.XPath("//form[@id='webaddtocartmatrix']");

        public bool Displayed
        {
            get
            {
                Element ele = new Element(byFormContainer);
                return ele.Exists;
            }
        }

        public HouseholdMembersInfo Members
        {
            get
            {
                HouseholdMembersInfo wipMembers = new HouseholdMembersInfo();
                By byContainingDiv = By.XPath(".//div[starts-with(@class, 'group webaddtocartmatrix__membergroup')]");
                By byName = By.TagName("h2");
                By byClickableElement = By.XPath(".//input[starts-with(@class, 'checkbox')]");
                By byPurchasable =      By.XPath(".//label[starts-with(@for, 'matrix')]");

                Element containingForm = new Element(byFormContainer);
                Element containingDiv = new Element(containingForm, byContainingDiv);
                Elements nameElements = new Elements(containingDiv, byName);
                foreach (Element nameElement in nameElements)
                {
                    HouseholdMemberInfo currentMember = new HouseholdMemberInfo();
                    var splitForName = nameElement.Text.Split(' ');
                    currentMember.FirstName = splitForName[0];
                    currentMember.LastName = splitForName[1];



                    // find the purchasable item and clickable element from parent
                    Element parentOfName = nameElement.GetParentElement("div");
                    Element purchasableElement = new Element(parentOfName, byPurchasable);
                    currentMember.PurchasebleItem = purchasableElement.Text;

                    Elements clickable = new Elements(parentOfName, byClickableElement);
                    currentMember.FirstWebTracSelectableForPurchasableItem = clickable[0];
                    currentMember.AllWebTracSelectableForPurchasableItem = clickable;

                    wipMembers.Add(currentMember);

                }

                return wipMembers;
            }
        }

        public void ContinueClick()
        {
            By by = By.XPath("//input[@title='Continue']");
            Button btn = new Button(by);
            btn.Click();
            Thread.Sleep(GenericConstantHelper.MediumTimeout);

        }
    }
}
