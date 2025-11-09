using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernMembershipSearch : IWebTracMembershipSearch
    {
        public bool Displayed
        {
            get
            {
                return new Element(By.CssSelector("form[id=pmwebsearch]")).Visible;
            }
        }

        public MembershipsInfo GetMembershipsFromList()
        {
            Thread.Sleep(GenericConstantHelper.MediumTimeout);

            MembershipsInfo memberships = new MembershipsInfo();

            Elements results = new Elements(By.CssSelector("div.result-content"));

            // Loop through all results and build new MembershipInfo
            foreach (Element result in results)
            {
                Element headerEl = new Element(result, By.CssSelector("h2"));
                string longDesc = headerEl.Text;

                Element feesEl = new Element(result, By.CssSelector("td[data-title='Price']"));
                string[] feesTextParts = feesEl.Text.Split('/');

                MembershipInfo membership = new MembershipInfo();
                membership.ShortDesc = new Element(result, By.CssSelector("td[data-title='Description']")).Text;
                membership.LongDesc = longDesc;
                membership.Fee = feesTextParts.Length > 0 ? feesTextParts[0].Trim() : "";
                membership.AddToCartElement = new Element(result, By.CssSelector("a.cart-button"));                     
                memberships.Add(membership);
            }

            return memberships;
        }
    }
}
