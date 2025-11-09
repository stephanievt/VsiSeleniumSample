using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernTrainerSearch : IWebTracTrainerSearch
    {
        public TrainersInfo GetTrainersFromDetailPage()
        {
            TrainersInfo trainers = new TrainersInfo();

            By byResultsContainer = By.XPath("//div[@class='result-content']");
            By byResultsRows = By.XPath(".//table[@id='ptwebsearch_output_table']/tbody/tr");
            By byTimeLinks = By.TagName("a");
            By byDate = By.XPath(".//td[@data-title='Date']/span");
            By byPrice = By.XPath(".//td[@data-title='Price']");

            Elements resultsContainers = new Elements(byResultsContainer);
            foreach (Element resultContainer in resultsContainers)
            {
                Elements resultsRows = new Elements(resultContainer, byResultsRows);
                
                Elements timeLinks = new Elements(resultsRows[1], byTimeLinks);
                foreach (Element timeLink in timeLinks)
                {
                    TrainerInfo currentTrainer = new TrainerInfo();
                    currentTrainer.ClickableOnPage = timeLink;
                    currentTrainer.TimeBlock = timeLink.Text;
                    currentTrainer.TrainerName = new Element(resultContainer, By.TagName("h2")).Text;
                    
                    Element trainerDate  = new Element(resultsRows[0], byDate);
                    currentTrainer.ReservationDate = trainerDate.GetAttribute("data-tooltip");
                    
                    Element price = new Element(resultsRows[0], byPrice);
                    var prices = price.Text.Split('/');
                    currentTrainer.Price = prices[0];

                    trainers.Add(currentTrainer);
                }

            }
            

            return trainers;
        }
    }
}
