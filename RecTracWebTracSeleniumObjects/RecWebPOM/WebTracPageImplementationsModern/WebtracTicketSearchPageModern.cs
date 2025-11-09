using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebtracTicketSearchPageModern : IWebtracTicketSearchPage
    {
        public TicketsInfo GetTicketsFromDetailView()
        {
            TicketsInfo tickets = new TicketsInfo();


            By byContainerForResults = By.XPath("//div[@class='result-content']");
            Elements eleContainers = new Elements(byContainerForResults);

            foreach (Element container in eleContainers)
            {
                TicketInfo currentTicket = new TicketInfo();
                By byLongDesc = By.TagName("h2");
                Element eleLongDesc = new Element(container, byLongDesc);
                currentTicket.LongDescription = eleLongDesc.Text;


                By byShortDesc = By.XPath(".//td[@data-title='Description']");
                Element eleShortDesc = new Element(container, byShortDesc);
                currentTicket.ShortDescription = eleShortDesc.Text;


                By byEventDate = By.XPath(".//td[@data-title='Event Date']");
                Element eleEventDate = new Element(container, byEventDate);
                currentTicket.EventDate = eleEventDate.Text;

                By byEventTimes = By.XPath(".//td[@data-title='Event Time']");
                Element eleEventTimes = new Element(container, byEventTimes);
                var times = eleEventTimes.Text.Split('-');
                currentTicket.EventStartTime = times[0].Trim();
                currentTicket.EventEndTime = times[1].Trim();

                By byAddToCart = By.XPath(".//a[@data-tooltip='Add To Cart']");
                Element eleAddtoCart = new Element(container, byAddToCart);
                currentTicket.AddToCart = eleAddtoCart;
                

                tickets.Add(currentTicket);

            }



            return tickets;
        }
    }
}
