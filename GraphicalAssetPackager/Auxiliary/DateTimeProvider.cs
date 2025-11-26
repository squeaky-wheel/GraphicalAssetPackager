namespace GraphicalAssetPackager.Auxiliary
{
    public class DateTimeProvider : IDateTimeProvider
    {
        public DateTime GetCurrentTimeUTC()
        {
            return DateTime.UtcNow;
        }
    }
}
