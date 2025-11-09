using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using OpenQA.Selenium;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageInterfaces;
using RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPages;

namespace RecTracWebTracSeleniumObjects.RecWebPOM.WebTracPageImplementationsModern
{
    public class WebTracModernVenueTicketResults : IWebtracVenueTicketResults
    {
        // ReSharper disable once UnusedMember.Local
        private static readonly By bySelectOption = By.XPath("//select[@id='subselection']");

        public bool NoSearchResultsDisplayed()
        {
            By by = By.XPath("//div[text()='No Search Results Found. Please change your search criteria and try again.']");
            Element ele = new Element(by);
            if (ele.Visible)
            {
                return true;
            }

            return false;
        }
        
        
        public string GetSelectedValue
        {
            get
            {
                By by = By.XPath("//button[@id='subselection_vm_5_button']/span");
                Element ele = new Element(by);
                return ele.Text;
            }
        }

        public void ClickItem(WebtracVenueTicketResults.Seat seat)
        {
            WebtracVenueTicketResults.Seat seatOnPage = GetMatchingSeatFromPage(seat);
            if (seatOnPage == null)
            {
                throw new ApplicationException("Seat not found on page. Nothing to click.");
            }
            seatOnPage.Element.Click();

            // give page time to refresh
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
        }

        public WebtracVenueTicketResults.Seat GetMatchingSeatFromPage(WebtracVenueTicketResults.Seat seatToFind)
        {
            IList<WebtracVenueTicketResults.Seat> itemsToCompare = GetSeatsFromPage(seatToFind.Short);
            foreach (var item in itemsToCompare)
            {
                if (item.Equals(seatToFind))
                    return item;
            }

            return null;
        }

        public IList<WebtracVenueTicketResults.Seat> GetSeatsFromSelectedResults()
        {
            IList<WebtracVenueTicketResults.Seat> allSeats = new List<WebtracVenueTicketResults.Seat>();

            By byParentDiv = By.XPath("//div[@class='multiselectlist__content']");
            By byItems = By.XPath(".//p[contains(@class, 'multiselectlist__items')]");

            //Elements allWebElements = new Elements(byParentDiv, byItems);
            IWebElement root = BrowserWindow.GetInstance().Driver.FindElement(byParentDiv);
            IReadOnlyCollection<IWebElement> allWebElements = root.FindElements(byItems);
            foreach (IWebElement curentElement in allWebElements)
            {
                Element currentElement = new Element(curentElement);
                WebtracVenueTicketResults.Seat currentSeat = new WebtracVenueTicketResults.Seat();
                string elementText = currentElement.Text;
                string[] wip = elementText.Split(',');

                currentSeat.Short = wip[0].Split('(', ')')[1].Trim();
                currentSeat.Long = wip[0].Replace(currentSeat.Short, "").Replace("(", "").Replace(")", "").Trim() + " - " + currentSeat.Short.Trim();
                currentSeat.Section = wip[2].Replace("Section: ", "").Trim();
                currentSeat.Area = wip[3].Replace("Area: ", "").Trim();
                currentSeat.Row = wip[4].Replace("Row: ", "").Trim();
                currentSeat.SeatNumber = wip[5].Replace("Seat: ", "").Trim();

                allSeats.Add(currentSeat);
            }

            return allSeats;
        }

        private IList<WebtracVenueTicketResults.Seat> GetSeatsFromPage(string value)
        {
            By finder = By.XPath("//a[contains(@data-tooltip, '" + value + "')]");
            IList<WebtracVenueTicketResults.Seat> items = new List<WebtracVenueTicketResults.Seat>();
            ReadOnlyCollection<IWebElement> elements = BrowserWindow.GetInstance().Driver.FindElements(finder);

            foreach (var element in elements)
            {
                string wholeToolTip = element.GetAttribute("data-tooltip");
                // build the seat from the tooltip text
                WebtracVenueTicketResults.Seat newSeat = new WebtracVenueTicketResults.Seat();
                char[] delimiters = { '<', '>' };
                string[] byParagraph = wholeToolTip.Split(delimiters);
                newSeat.Short = value;
                newSeat.Long = byParagraph[4] + byParagraph[6];
                string[] nextToParse = byParagraph[10].Split(',');
                newSeat.Section = nextToParse[0].Replace("Section: ", "").Trim();
                newSeat.Area = nextToParse[1].Replace("Area: ", "").Trim();
                newSeat.Row = nextToParse[2].Replace("Row: ", "").Trim();
                newSeat.SeatNumber = nextToParse[3].Replace("Seat: ", "").Trim();
                newSeat.Status = byParagraph[14].Replace("Status: ", "");
                newSeat.BackgroundImage = GetBackgroundImageFromStyle(element);
                newSeat.Element = element;


                items.Add(newSeat);
            }


            return items;


        }


        /// <summary>
        /// The background image can specify the state of an item to the user. A seat with one image indicates available another selected, for example. Pass the IWebElement to parse the string for a set item.
        /// </summary>
        /// <param name="element">The element.</param>
        /// <returns>System.String.</returns>
        private string GetBackgroundImageFromStyle(IWebElement element)
        {
            string wip = element.GetAttribute("style");
            string[] parse = wip.Split(';');

            string background = parse[1];
            string[] parse2 = background.Split('/');

            string image = parse2[parse2.Length - 1].Replace("//\"", "");
            image = image.Replace("\"", "");
            image = image.TrimEnd(')');

            return image;
        }

        public class Seat
        {
            public string Short { get; set; }
            public string Long { get; set; }
            public string Section { get; set; }
            public string Area { get; set; }
            public string Row { get; set; }
            public string SeatNumber { get; set; }

            public string Status { get; set; }
            public IWebElement Element { get; set; }

            public string BackgroundImage { get; set; }

            public override string ToString()
            {
                return "Short: " + Short + " Long: " + Long + " Section: " + Section + " Area: " + Area +
                             " Row: " + " SeatNumber: " + SeatNumber;

            }

            public bool Equals(WebtracVenueTicketResults.Seat seatToCheck)
            {
                return this.Short == seatToCheck.Short &
                       this.Row == seatToCheck.Row &
                       this.SeatNumber == seatToCheck.SeatNumber &
                       this.Section == seatToCheck.Section &
                       this.Area == seatToCheck.Area &
                       this.Long == seatToCheck.Long;
            }
        }

    }

}
