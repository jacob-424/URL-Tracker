using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tracker.Models
{
    public class Link
    {
        public string Url { get; set; } = "";
        public TimeSpan TimeStamp { get; set; }
        public string Title { get; set; } = "";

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
