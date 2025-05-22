using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Tracker.Models
{
    static class LinkTracker
    {
        // List of all current links
        public static ObservableCollection<Link> Links = new ObservableCollection<Link>();

        internal static void AddLink(Link link) {
            Links.Add(link);
        }

        public static ObservableCollection<Link> GetLinks() {
            return Links;
        }
    }
}
