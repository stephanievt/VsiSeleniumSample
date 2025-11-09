namespace Resulter
{
    public class AssertionPoint
    {

        public bool ScreenShotSuccess { get; set; } = false;

        public bool Pass { get; set; } = false;  // assume failure until check code says otherwise

        public string Short { get; set; }

        public string Message { get; set; }

        public string ExpectedValue { get; set; }


        public override string ToString()
        {
            string wip = "Assertion point Message: " + Message + " Short: " + Short + " Expected Value: " +
                         ExpectedValue;
            return wip;
        }


        public string ScreenShotFile { get; set; }

    }
}
