using System.ComponentModel;

namespace RecTracWebTracSeleniumObjects.InstanceDataModel
{
    public static class WaiverSigningMethod
    {
        public enum WaiverSigngingMethod
        {
            [Description("I am signing as an adult participant")]
            SelfAdult,
            [Description("I am signing as a parent or guardian of a participant")]
            ParentGuardian
        }
    }
}