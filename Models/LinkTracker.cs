using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Tracker.Models
{
    static class LinkTracker
    {
        // List of all current links
        private static ObservableCollection<Link> Links = new ObservableCollection<Link>();

        internal static ObservableCollection<Link> GetLinks() {
            return Links;
        }

        // Adds a new link. Returns true if added and false if it's a duplicate link
        internal static bool AddLink(Link newLink)
        {
            // Check if a link with the same url already exists
            if (!Links.Any(l => l.Url == newLink.Url)) {
                Links.Add(newLink);
                return true;
            }
            return false;
        }

        internal static bool RemoveLink(Link link) {
            return Links.Remove(link);
        }
    }
}
