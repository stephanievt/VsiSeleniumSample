using System;
using System.ComponentModel;
using System.Reflection;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public class PaymentMethods
    {
        /// <summary>
        /// Payment Methods for purchases. Payment type is often used with <see cref="CreditCardType"/>. When not testing for a Credit Card payment method, use the credit card type None.
        /// </summary>
        public enum PaymentMethod
        {
            /// <summary>  Designates the cash payment method for a purchase.</summary>
            [Description("Cash")]
            Cash,
            /// <summary>
            /// Designates the check payment type for purchases,
            /// </summary>
            [Description("Check")]
            Check,
            /// <summary>
            /// Designates the credit card payment type.
            /// </summary>
            [Description("Credit Card")]
            CreditCard
        }

        public enum CreditCardType
        {
            /// <summary>
            /// The none credit card type is most often used with non-credit card purchases.
            /// </summary>
            [Description("None")]
            None,
            /// <summary>
            /// PayTrac for using PayTrac credit card type for purchases. A test using this credit card type must have
            /// an interface parameter in the URL which is designated for PayTrac.
            /// </summary>
            [Description("PayTrac")]
            PayTrac,
            /// <summary>
            /// CardConnect for using PayTrac credit card type for purchases. A test using this credit card type must have
            /// an interface parameter in the URL which is designated for CardConnect.

            /// </summary>
            [Description("CardConnect")]
            CardConnect
        }
    }



    public static class Extensions
    {
        public static string ToDescription(this Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            DescriptionAttribute attribute = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
            return attribute == null ? value.ToString() : attribute.Description;
        }
    }
}
