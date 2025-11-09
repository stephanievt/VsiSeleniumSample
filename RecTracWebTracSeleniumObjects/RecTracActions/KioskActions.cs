using System.Threading;
using RecTracAutoHelpers;
using RecTracWebTracSeleniumObjects.RecWebPOM;

namespace RecTracWebTracSeleniumObjects.RecTracActions
{
    public class KioskActions
    {
        private static KioskActions instance;

        private KioskActions()
        {

        }

        public static KioskActions Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new KioskActions();

                }

                return instance;
            }
        }

        public void ManualEnterFromHome(string memberId)
        {
            // something is causing the member id not found displayed to pop 
            // this does not happen ever in debug or when testing manually.
            // So handle it and move on.
            if (KioskMemberSelect.Instance.MemberIdNotFoundDisplayed)
            {
                if (KioskMemberSelect.Instance.GotItButtonDisplayed)
                {
                    KioskMemberSelect.Instance.GotItClick();
                }
                else
                {
                    KioskMemberSelect.Instance.BackClick();
                }
            }
            Thread.Sleep(GenericConstantHelper.MediumTimeout);
            KioskHome.Instance.ManuallyEnterIdClick();
            Thread.Sleep(GenericConstantHelper.LongTimeout);
            KioskManualIdLookup.Instance.SetLookupId(memberId);
            KioskManualIdLookup.Instance.LookupByIdClick();

        }

        public void SelectMemberFromList(string memberName)
        {
            KioskMemberSelect.Instance.SelectMemeber(memberName);

        }
    }
}
