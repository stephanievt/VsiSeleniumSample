using System;
using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class TicketUIActions : ManagementActor, IManagementActor
    {
        private readonly string navString = "Ticket Management";

        private readonly UpdatePanelPosTicket panelPosTicket = new UpdatePanelPosTicket();
        private readonly ModulePosTicketManagement modulePosTicket = new ModulePosTicketManagement();

        public bool WebtracSettingsDisplayOnWeb { get; set; } = false;
        public string TicketCode { get; set; }

        public void Navigate()
        {
            PageHome.Instance.Navigate(navString);
        }

        public void Add(string code)
        {

            new ModuleCommon().AddButtonClick();
            DialogDefaultRecordAdd dlg = new DialogDefaultRecordAdd();
            dlg.ContinueButtonClick();
            panelPosTicket.SetTicketCode(code);
            new UpdatePanelsCommonButtons().SaveButtonClick();
        }

        public void Delete(string code)
        {
            SelectTicket(code);
            base.Delete();
        }

        public bool IsExists(string code)
        {
            return modulePosTicket.IsExists(code);
        }

        private void SelectTicket(string ticketCode)
        {
            IsExists(ticketCode);
            modulePosTicket.DataGrid.SelectRow(1);
        }

        public bool IsClonable => true;

        public void ImportTicketManagementItem(string fileSpecification)
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            new ModuleCommon().ClickMoreButton();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            new ModuleCommon().ClickImportMenu();
            DialogImport.Instance.DoImport(fileSpecification);

        }

        public void EditTicket()
        {
            if(String.IsNullOrEmpty(TicketCode))
            {
                throw new ArgumentException("System code property must be sent to a value indicating what ticket to edit");
            }

            if (!IsExists(TicketCode))
            {
                throw new ArgumentException("Ticket code does not exist and cannot be editted");
            }

            SelectTicket(TicketCode);
            new ModuleCommon().ChangeButtonClick();

            panelPosTicket.SetDisplayOnWeb(WebtracSettingsDisplayOnWeb);
            new UpdatePanelsCommonButtons().SaveButtonClick();

        }
    }
}
