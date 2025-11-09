namespace RecTracAutoHelpers
{
    public static class ElementVisibility
    {
        public enum Color
        {
            Upspecified,
            LightGreen,  //"rgba(241, 252, 237, 1)"
            Blue,
        }

        public static Color GetColor(string rgbValue)
        {
            rgbValue = rgbValue.Replace("rgba", "");
            rgbValue = rgbValue.Replace("rgb", "");
            if (rgbValue == "(241, 252, 237)" || rgbValue == "(241, 252, 237, 1)")
            {
                return Color.LightGreen;
            }

            if (rgbValue == "(232, 239, 249)" || rgbValue == "(232, 239, 249, 1)")
            {
                return Color.Blue;
            }

            return Color.Upspecified;
        }

    }
}
