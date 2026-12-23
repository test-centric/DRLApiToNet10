namespace Common.Extension
{
    public static class DecimalExtension
    {
        public static string DecimalToDRLString(this decimal? myDecimal)
        {
            if (myDecimal == null)
                return "0.00";

            return myDecimal.Value.ToString();

        }
    }
}
