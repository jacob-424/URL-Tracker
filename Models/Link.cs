namespace Tracker.Models
{
    public class Link
    {
        public string Url { get; set; } = "";
        public TimeSpan TimeStamp { get; set; }
        public string Title { get; set; } = "";

        // String representation of the link's timestamp
        public string TimestampText
        {
            get { return TimeStamp.ToString(); }

            set
            {
                if (TimeSpan.TryParse(value, out TimeSpan result))
                {
                    TimeStamp = result;
                }
            }
        }
    }
}
