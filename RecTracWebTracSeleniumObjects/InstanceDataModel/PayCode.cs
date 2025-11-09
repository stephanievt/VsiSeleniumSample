using System;
using System.Diagnostics.Eventing.Reader;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class PayCode : IComparable<PayCode>
    {
        public string Code { get; set; }

        public string PaymentType { get; set; }

        public bool Equals(PayCode other)
        {
            if (this.Code != other.Code) return false;
            if (this.PaymentType != other.PaymentType) return false;
            return true;
        }

        public override string ToString()
        {
            return Code + " " + PaymentType;
        }
        public int CompareTo(PayCode other)
        {
            if (ReferenceEquals(this, other)) return 0;
            if (ReferenceEquals(null, other)) return 1;
            return string.Compare(Code, other.Code, StringComparison.Ordinal);
        }
    }
}
