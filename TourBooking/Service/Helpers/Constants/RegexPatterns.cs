namespace Service.Helpers.Constants
{
    public static class RegexPatterns
    {
        // Tour name
        public const string TourName =
            @"\A\p{L}[\p{L}0-9]*(?: [\p{L}0-9]+|-\p{L}[\p{L}0-9]*)*\z";

        // Destination
        public const string Destination =
            @"\A\p{L}+(?:[ -]\p{L}+)*\z";

        // Full name and customer name
        public const string FullName =
            @"^\p{L}+(?:[-']\p{L}+)*(?: +\p{L}+(?:[-']\p{L}+)*)+$";

        // Email
        public const string Email =
            @"^[A-Za-z0-9]+(?:\.[A-Za-z0-9]+)*@[A-Za-z0-9]+(?:\.[A-Za-z0-9]+)*\.[A-Za-z]{2,}$";

        // Password requirements
        public const string UppercaseLetter = @"\p{Lu}";
        public const string LowercaseLetter = @"\p{Ll}";
        public const string Digit = @"[0-9]";
        public const string SpecialCharacter = @"[@!#%$&*?._-]";

        // Numeric inputs
        public const string PositiveInteger = @"^[1-9][0-9]*$";
        public const string DecimalNumber = @"^[0-9]+(?:[.,][0-9]{1,2})?$";
        public const string InvalidFullNameCharacters = @"[^\p{L} '-]";
        public const string InvalidTourNameCharacters = @"[^\p{L}0-9 -]";
        public const string InvalidDestinationCharacters = @"[^\p{L} -]";
        public const string StartsWithLetter = @"^\p{L}";
        public const string EmailDomain = @"^[A-Za-z0-9]+(?:\.[A-Za-z0-9]+)*\.[A-Za-z]{2,}$";
    }
}