namespace Service.Helpers.Constants
{
    public static class ValidationConstants
    {
        public const decimal MinTourPrice = 10m;
        public const int MinCapacity = 1;
        public const int MinSeatCount = 1;
        public const int MinPasswordLength = 8;
        public const int MinFullNameParts = 2;
        public const int MinValidId = 1;
        public const int MinTopCount = 1;
        public const int MinTourNameLetters = 3;
        public const int MinDestinationLetters = 3;

        public const int PriceDecimalPlaces = 2;

        public const string DateFormat = "dd.MM.yyyy";
        public const string TourStartDateFormat = "dd.MM.yyyy HH:mm";
        public const string Ascending = "ASC";
        public const string Descending = "DESC";
    }
}
