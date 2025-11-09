using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using System;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages
{
    public class WebTracLeagueSearch : IWebtracLeagueSearch
    {
        public LeaguesInfo GetLeaguesFromPage()
        {
            By byTables = By.XPath("//table[@id='lswebsearch_output_table']");
            By byDesc = By.XPath(".//td[@data-title='Description']");
            By byClickable = By.XPath(".//a[@data-tooltip='Add To Cart']");
            By byRows = By.XPath(".//tbody/tr");
            LeaguesInfo leagues = new LeaguesInfo();

            Tables resultsTables = new Tables(byTables);
            foreach (Table table in resultsTables)
            {
                Elements rows = new Elements(table, byRows);
                foreach (Element row in rows)
                {
                    LeagueInfo currentLeague = new LeagueInfo();
                    currentLeague.ShortDescription = new Element(row, byDesc).Text;
                    currentLeague.ClickableOnPage = new Element(row, byClickable);
                    leagues.Add(currentLeague);
                }

            }

            return leagues;
        }

        public void SetBeginDate(DateTime dateToSet)
        {
            By by = By.Id("begindate");
            WebtracLegacyDatePicker dtPick = new WebtracLegacyDatePicker(by);
            dtPick.SetDate(dateToSet);
        }
    }
}
