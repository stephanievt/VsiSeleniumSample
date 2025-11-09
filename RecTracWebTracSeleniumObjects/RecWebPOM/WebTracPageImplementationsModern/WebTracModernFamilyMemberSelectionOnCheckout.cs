using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernFamilyMemberSelectionOnCheckout : IWebTracFamilyMemberSelectionOnCheckout
    {
        private readonly By ByFormContainer = By.XPath("//form[@id='webaddtocartmatrix']");

        public void ContinueClick()
        {
            By by = By.XPath("//button[contains(text(), 'Continue')]");
            Button btn = new Button(by);
            btn.Click();
        }
        public bool Displayed
        {
            get
            {
                By by = By.XPath("//h1[text()='Family Member Selection']");
                Element ele = new Element(by);
                return ele.Visible;

            }
        }

        public HouseholdMembersInfo Members
        {
            get
            {
                //List<HouseholdMemberInfo> members = new List<HouseholdMemberInfo>();
                HouseholdMembersInfo members = new HouseholdMembersInfo();


                By byMemberGroup = By.XPath(".//div[@class='group webaddtocartmatrix__membergroup']");
                Element formContainer = new Element(ByFormContainer);
                Elements membersElements = new Elements(formContainer, byMemberGroup);
                foreach (Element member in membersElements)
                {
                    HouseholdMemberInfo currentMember = new HouseholdMemberInfo();
                    By byHeaderForName = By.TagName("h1");
                    Element eleName = new Element(member, byHeaderForName);
                    var splitString = eleName.Text.Split(' ');
                    currentMember.FirstName = splitString[0];
                    currentMember.LastName = splitString[1];
                    By byLableForPuchasable = By.TagName("label");
                    Element elePurchasable = new Element(member, byLableForPuchasable);
                    currentMember.PurchasebleItem = elePurchasable.Text;
                    By bySelectableForPurchasable = By.TagName("button");
                    Elements eleSelectable = new Elements(member, bySelectableForPurchasable);
                    currentMember.FirstWebTracSelectableForPurchasableItem = eleSelectable[0];
                    currentMember.AllWebTracSelectableForPurchasableItem = eleSelectable;
                    members.Add(currentMember);
                }

                return members;
            }
        }



    }
}
