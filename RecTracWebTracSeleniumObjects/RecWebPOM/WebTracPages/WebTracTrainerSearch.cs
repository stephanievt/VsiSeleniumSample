using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracTrainerSearch : IWebTracTrainerSearch
    {
        public TrainersInfo GetTrainersFromDetailPage()
        {
            TrainersInfo trainers = new TrainersInfo();

            
            Elements tableContainer = new Elements(By.XPath("//table[@id='ptwebsearch_output_table']/tbody")); // each table only contains one data row
            

            foreach (Element table in tableContainer)
            {
                 Elements links = new Elements(table, By.XPath(".//tr/td[1]/a"));
                 Element row = new Element(table, By.TagName("tr"));

                 foreach (Element link in links)
                 {
                     TrainerInfo currentTrainer = new TrainerInfo();
                     currentTrainer.ClickableOnPage = link;
                     currentTrainer.TimeBlock = link.Text.Replace("\r\nBook Now", "");
                     
                     Element trainerName = new Element(row, By.XPath(".//td[@data-title='Trainer Name']"));
                     currentTrainer.TrainerName = trainerName.Text;
                     Element eventDate = new Element(row, By.XPath(".//td[@data-title='Date']"));
                     currentTrainer.ReservationDate = eventDate.Text;
                     var prices = new Element(row, By.XPath(".//td[@data-title='Price']")).Text.Split('/');
                     currentTrainer.Price = prices[0];

                     trainers.Add(currentTrainer);
                 }

            }


            return trainers;
        }
    }
}
