namespace Resulter
{
    // there is no reason for this to be a config item. Adds a level of complexity that is completely unnecessary. Could
    // add it as some kind of config (settings files?) in this project
    public static class TestRailAuthValues
    {
        public static string UserName => "stephanies@vermontsystems.com";

        public static string Password => "Meatloaf23";

        public static string Url => "https://vermontsystems.testrail.io/";

    }
}
