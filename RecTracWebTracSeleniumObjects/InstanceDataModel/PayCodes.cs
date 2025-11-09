using System.Collections;
using System.Collections.Generic;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class PayCodes : IEnumerable<PayCode>
    {

        private readonly List<PayCode> _payCodes = new List<PayCode>();

        public void Add(PayCode payCode)
        {
            _payCodes.Add(payCode);
        }


        public int Count => _payCodes.Count;

        public PayCode this[int i] => _payCodes[i];

        public IEnumerator<PayCode> GetEnumerator()
        {
            return _payCodes.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public PayCode GetByCode(string code)
        {
            foreach (PayCode payCode in _payCodes)
            {
                if (payCode.Code == code)
                {
                    return payCode;
                }
            }

            return null;
        }

        public static PayCodes DefaultPayCodes
        {
            get
            {
                PayCodes wips = new PayCodes();
                PayCode wip = new PayCode();

                wip.Code = "02";
                wip.PaymentType = "Cash";
                wips.Add(wip);

                wip = new PayCode();
                wip.Code = "01";
                wip.PaymentType = "Check";
                wips.Add(wip);

                wip = new PayCode();
                wip.Code = "03";
                wip.PaymentType = "Credit Card";
                wips.Add(wip);

                wip = new PayCode();
                wip.Code = "07";
                wip.PaymentType = "Journal Payment";
                wips.Add(wip);

                return wips;
            }
        }
    }
}
