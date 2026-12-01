namespace Presentation.Extensions
{
    public static class CustomExtension
    {
        public static bool IsNullOrEmpty(this int? value)
        {
            if (value == 0)
                return true;
            if (value == null)
                return true;
            return false;
        }
        public static bool IsNullOrEmpty(this int value)
        {
            if (value == 0)
                return true;
            return false;
        }

        public static bool IsNullOrEmpty(this decimal? value)
        {
            if (value == 0)
                return true;
            if (value == null)
                return true;
            return false;
        }

        public static bool IsNullOrEmpty(this decimal value)
        {
            if (value == 0)
                return true;
            return false;
        }

    }
}
