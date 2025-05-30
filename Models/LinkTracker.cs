using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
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

        private static string FilePath = "C:\\Users\\Jacob\\source\\repos\\Tracker\\Glorp.txt";
        private static char Delimiter = ',';

        internal static ObservableCollection<Link> GetLinks() {
            return Links;
        }

        // Adds a new link. Returns true if added and false if it's a duplicate link
        internal static bool AddLink(Link newLink, bool updateFile)
        {
            // Check if a link with the same url already exists
            if (!Links.Any(l => l.Url == newLink.Url)) {
                Links.Add(newLink);

                if (updateFile) {
                    //LinkTracker.Update(newLink);                          REENABLE UPDATING~~~~~!!!!!
                }
                return true;
            }
            return false;
        }

        internal static bool RemoveLink(Link link) {
            return Links.Remove(link);
        }

        // Loads saved links from a CSV file
        internal static void Load() {

            // Create the file if it doesn't exist
            if (!File.Exists(FilePath)) {
                FileStream file = File.Create(FilePath);
                file.Close();
            }

            // Using automatically closes the file when reader goes out of scope
            using StreamReader reader = new StreamReader(FilePath);

            // Load each link into the Links collection
            string? line;
            while ((line = reader.ReadLine()) != null) {
                string[] parts = line.Split(Delimiter); // Separate each element of the CSV

                // Create and add the new link to the collection
                Link link = new Link() { Url = parts[0], Title = parts[1], TimeStamp = TimeSpan.Parse(parts[2]) };
                AddLink(link, false);
            }
        }

        // Saves all links in the collection to a CSV file
        private static void SaveAllLinks() { 

            // Using automatically closes the file when reader goes out of scope
            using StreamWriter writer = new StreamWriter(FilePath, false);

            // Save the current links to the file
            for (int i = 0; i < Links.Count; i++) {
                string line = Links[i].Url + Delimiter + Links[i].Title + Delimiter + Links[i].TimeStamp.ToString();
                writer.WriteLine(line);
            }
        }

        // Updates the FilePath file with a new link
        private static void Update(Link link) {
            using StreamWriter writer = new StreamWriter(FilePath, true); // Open file for appending

            // Write the new link
            string line = link.Url + Delimiter + link.Title + Delimiter + link.TimeStamp.ToString();
            writer.WriteLine(line);
        }
    }
}
