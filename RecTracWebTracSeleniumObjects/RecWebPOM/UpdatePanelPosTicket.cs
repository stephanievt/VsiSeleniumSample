using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using RecTracWebTracSeleniumObjects.RecWebPOM.OnScreenElements;

namespace RecTracWebTracSeleniumObjects.RecWebPOM
{
    public class UpdatePanelPosTicket : UpdatePanelsCommonButtons, IUpdatePanel
    {
        private readonly List<Textbox> requiredTextboxes = new List<Textbox>();

        private readonly By byTicketCode = By.XPath("//input[starts-with(@id,'psticketmain_ticketcode')]");
        private readonly By byLongDescription = By.XPath("//input[starts-with(@id, 'psticketmain_longdescription')]");
        private readonly By byShortDescription = By.XPath("//input[starts-with(@id, 'psticketmain_shortdescription')]");
        private readonly By byOriginalCountCol = By.XPath(".//td[@data-property='psticketblock_originalcount']");
        private readonly By byAvailCountCol = By.XPath(".//td[@data-property='psticketblock_availablecount']");

        // WebTracSettings header
        private readonly By byWebTracSettingsHeader = By.XPath("//h4[text()='WebTrac Settings']");

        public UpdatePanelPosTicket()
        {
            requiredTextboxes.Add(new Textbox(byTicketCode));
        }
        

        public List<Textbox> Required
        {
            get
            {
                return requiredTextboxes;
            }
        }


        public void SetTicketCode(string ticketCode)
        {
            Textbox txtTicketCode = new Textbox(byTicketCode);
            txtTicketCode.SetText(ticketCode);

        }

        public string TicketCode
        {
            get
            {
                Textbox txtTicketCode = new Textbox(byTicketCode);
                return txtTicketCode.Value;
            }
        }

        public void SetShortDescription(string description)
        {
            Textbox txtShortDescription = new Textbox(byShortDescription);
            txtShortDescription.SetText(description);
        }

        public void SetLongDescription(string description)
        {
            Textbox txtLongDescription = new Textbox(byLongDescription);
            txtLongDescription.SetText(description);

        }

        public void SetRequiredValues(string value)
        {
            foreach (Textbox item in requiredTextboxes)
            {
                item.SetText(value);
            }
        }

        public void SetChangeValue(string value)
        {
            SetShortDescription(value);
        }

        public void SetDisplayOnWeb(bool displayValue)
        {
            SelectAggregate selectDisplay = new SelectAggregate("psticketmain_displayonweb");

            if (!selectDisplay.Visible)
            {
                Element header = new Element(byWebTracSettingsHeader);
                header.Click();
            }

            selectDisplay.SelectItem(displayValue);
        }

        public Table TicketBlocksDataTable =>
            new Table(By.XPath("//table[starts-with(@id, 'psticketmainupdate_psticketblockdatagrid')]/tbody"));

        public bool IsTicketBlockExists(string value)
        {

            foreach (var row in TicketBlocksDataTable.Rows)
            {
                if (row.Text.Contains(value))
                {
                    return true;
                }

                
            }

            return false;
        }

        public int GetFirstOriginalCount()
        {
            Element row = TicketBlocksDataTable.Row(0);
            Element count = new Element(row, byOriginalCountCol);
            string countString = count.Text;
            return Convert.ToInt32(countString);
        }

        public int GetFirstAvailableCount()
        {
            Element row = TicketBlocksDataTable.Row(0);
            Element count = new Element(row, byAvailCountCol);
            string countString = count.Text;
            return Convert.ToInt32(countString);
        }
    }
}
