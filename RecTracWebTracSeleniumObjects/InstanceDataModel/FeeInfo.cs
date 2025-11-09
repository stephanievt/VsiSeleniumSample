using System;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{

    public class FeeInfo : IComparable<FeeInfo>, IEquatable<FeeInfo>
    {
        public FeeInfo()
        {
            Description = String.Empty;
            Status = String.Empty;
        }

        public string Description { get; set; }
        public string Status { get; set; }
        public decimal FeeAmount { get; set; }
        public decimal FeePaid { get; set; }

        //public bool Equals(FeeInfo targetFee)
        //{
        //    if (targetFee.Description == this.Description && targetFee.Status == this.Status &&
        //        targetFee.FeeAmount == this.FeeAmount && targetFee.FeePaid == this.FeePaid)
        //    {
        //        return true;
        //    }

        //    return false;
        //}


        public int CompareTo(FeeInfo other)
        {
            if (ReferenceEquals(this, other)) return 0;
            if (ReferenceEquals(null, other)) return 1;
            return string.Compare(Description, other.Description, StringComparison.Ordinal);
        }

        public bool Equals(FeeInfo other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Description == other.Description && Status == other.Status && FeeAmount == other.FeeAmount && FeePaid == other.FeePaid;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((FeeInfo) obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hashCode = Description != null ? Description.GetHashCode() : 0;
                hashCode = (hashCode * 397) ^ (Status != null ? Status.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ FeeAmount.GetHashCode();
                hashCode = (hashCode * 397) ^ FeePaid.GetHashCode();
                return hashCode;
            }
        }
    }
}