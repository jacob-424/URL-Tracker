using System.Collections.ObjectModel;
using System.IO;

namespace Tracker.Models
{
    static class LinkTracker
    {
        // List of all current links
        private static ObservableCollection<Link> Links = new ObservableCollection<Link>();

        //private static string FilePath = "C:\\Users\\Jacob\\source\\repos\\Tracker\\SavedLinks.txt"; // Non-published save file path

        private static string FolderPath = Path.Combine(AppContext.BaseDirectory, "Save");
        private static string FilePath = Path.Combine(FolderPath, "SavedLinks.txt"); // Save file path for published version
        private static char Delimiter = ',';

        internal static ObservableCollection<Link> GetLinks() {
            return Links;
        }

        // Adds a new link. Returns true if added and false if it's a duplicate link
        internal static bool AddLink(Link newLink, bool updateFile)
        {
            // Check if a link with the same url already exists
            if (!Links.Any(l => l.Url == newLink.Url)) {
                Links.Insert(0, newLink);

                if (updateFile) {
                    LinkTracker.AddLinkToFile(newLink);
                }
                return true;
            }
            return false;
        }

        // Removes a link from the collection and updates the save file
        internal static bool RemoveLink(Link link) {
            
            // If the link removal was successful, update the save file
            if (Links.Remove(link)) {
                SaveAllLinks();
                return true;
            }

            return false;
        }

        // Updates a link with a new timestamp
        internal static bool SetTimestamp(Link link, TimeSpan newTimeStamp) {
            
            // Update the timestamp if it exists in Links
            if (Links.Contains(link)) {
                link.TimeStamp = newTimeStamp;
                return true;
            }

            return false;
        }

        // Loads saved links from a CSV file
        internal static void Load() {

            // Create the file if it doesn't exist
            if (!File.Exists(FilePath)) {
                Directory.CreateDirectory(FolderPath);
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
                Link link = new Link() { Url = parts[0], Title = parts[1], TimestampText = parts[2]  /*TimeStamp = TimeSpan.Parse(parts[2])*/ };
                AddLink(link, false);
            }
        }

        // Overwrites the CSV file with all current links in the collection
        internal static void SaveAllLinks() { 

            // Using automatically closes the file when reader goes out of scope
            using StreamWriter writer = new StreamWriter(FilePath, false);

            // Save the current links to the file
            for (int i = Links.Count - 1; i >= 0; i--) {
                string line = Links[i].Url + Delimiter + Links[i].Title + Delimiter + Links[i].TimeStamp.ToString();
                writer.WriteLine(line);
            }
        }

        // Updates the FilePath file with a new link
        private static void AddLinkToFile(Link link) {
            using StreamWriter writer = new StreamWriter(FilePath, true); // Open file for appending

            // Write the new link
            string line = link.Url + Delimiter + link.Title + Delimiter + link.TimeStamp.ToString();
            writer.WriteLine(line);
        }

    }
}
