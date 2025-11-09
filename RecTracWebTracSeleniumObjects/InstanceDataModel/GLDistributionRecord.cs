using System;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class GLDistributionRecord : IComparable<GLDistributionRecord>
    {
        public enum GlDebitCredit
        {
            Debit,
            Credit
        }
        public long GlCode { get; set; }

        public GlDebitCredit DebitCredit { get; set; }

        public decimal Amount { get; set; }

        public PayCode PayCode { get; set; }


        public bool Equals(GLDistributionRecord other)
        {
            if (this.GlCode != other.GlCode) return false;
            if (this.DebitCredit != other.DebitCredit) return false;
            if (!this.PayCode.Equals(other.PayCode)) return false;
            if (this.DebitCredit != other.DebitCredit) return false;
            if (this.Amount != other.Amount) return false;
            return true;
        }

        public override string ToString()
        {
            return  this.GlCode + " " + this.Amount + " " + this.DebitCredit + " " + this.PayCode.ToString();
            
        }

        public int CompareTo(GLDistributionRecord other)
        {
            if (ReferenceEquals(this, other)) return 0;
            if (ReferenceEquals(null, other)) return 1;
            int glCodeComparison = GlCode.CompareTo(other.GlCode);
            if (glCodeComparison != 0) return glCodeComparison;
            return Amount.CompareTo(other.Amount);
        }
    }
}
