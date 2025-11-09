using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.InstanceDataModel;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class TransactionInquiryUIActions
    {
        public TransactHistoriesInfo GetTransactionForItemDescription(string description)
        {
            
            InquiryModuleTransaction.Instance.SetDescriptionFilter(description);
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            return InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();
            
        }

        public TransactHistoriesInfo GetTransactionsFromPage()
        {
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            return InquiryModuleTransaction.Instance.GetTransactHistoryFromPage();
        }
        
    }

    
}
