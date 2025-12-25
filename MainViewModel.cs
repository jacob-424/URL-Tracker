using System.Collections.ObjectModel;
using System.Windows.Input;
using Tracker.Commands;
using Tracker.Models;
using HtmlAgilityPack;
using System.ComponentModel;
using System.Diagnostics;

namespace Tracker
{
    public class MainViewModel
    {
        // Creates a new reference to the collection of links so it can be binded to the ListView
        public ObservableCollection<Link> Links { get; } = LinkTracker.GetLinks();

        // Bind to the url, title, and time stamp text field
        public string UrlText { get; set; } = "";
        public string TitleText { get; set; } = "";
        public string TimeStampText { get; set; } = "";

        public ICommand AddToListCommand { get; set; } // Adds a new link to the ListView
        public ICommand RemoveFromListCommand { get; } // Removes a link from the ListView
        public ICommand OpenLinkCommand { get; } // Opens the links url after a button click

        public event Action<string>? DuplicatedLink;
        public event PropertyChangedEventHandler PropertyChanged;

        public MainViewModel()
        {
            AddToListCommand = new RelayCommand(AddToList, CanAddToList);
            RemoveFromListCommand = new RelayCommand(RemoveFromList, CanRemoveFromList);
            OpenLinkCommand = new RelayCommand(OpenLink, CanOpenLink);

            // Executes whenever the link collection changes
            Links.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged("LinkCount");
            };
        }

        // Adds a new link to the list
        private void AddToList(object obj)
        {
            TimeSpan timeStamp = TimeSpan.Parse(TimeStampText);

            // Add the link, display an error if it's a duplicate
            if (!LinkTracker.AddLink(new Link() { Url = UrlText, Title = TitleText, TimeStamp = timeStamp}, true))
            {
                DuplicatedLink?.Invoke("Duplicate Link");
            }
        }

        private bool CanAddToList(object obj)
        {
            return true;
        }

        // Removes a link from the list
        private void RemoveFromList(object obj) {
            Link link = (Link)obj;
            LinkTracker.RemoveLink(link);
        }

        private bool CanRemoveFromList(object obj)
        {
            return true;
        }

        // Opens a link in the default browser. MVVM implementation of MainWindow's Open link
        private void OpenLink(object obj) {
            Link link = (Link)obj;
            string url = link.Url;

            // Check if the URL is a youtube or twitch link, then add the timestamp to the end of the url
            if (url.Contains("youtube") && link.TimeStamp != TimeSpan.Zero)
            {
                url += "&t=" + (int)link.TimeStamp.TotalSeconds + "s";
            }
            else if (url.Contains("twitch") && link.TimeStamp != TimeSpan.Zero)
            {
                if (url.Contains('?'))
                {
                    url += '&';
                }
                else { url += '?'; }

                url += "t=" + link.TimeStamp.Hours + 'h' + link.TimeStamp.Minutes + 'm' + link.TimeStamp.Seconds + 's';
            }

            // Opens the URL using the defualt web browser. Code from stackoverflow
            var sInfo = new System.Diagnostics.ProcessStartInfo(url);
            sInfo.UseShellExecute = true;
            System.Diagnostics.Process.Start(sInfo);
        }

        private bool CanOpenLink(object obj)
        {
            return true;
        }

        // Retrieves the title of the video/vod from the url and adds the new Link to the list
        internal void ProcessUrl(string url) {
            url = NormalizeURL(url);
            string title = ""; // Title text
            string xpath = "";
            HtmlWeb web = new HtmlWeb()
            {
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)"
            };

            if (url.ToLower().Contains("twitch")) 
            { 
                // Most consistent path for finding twitch vod titles
                xpath = "//meta[@property=\"og:title\"]"; 
            }
            else xpath = "//head/title"; // General path for most websites

            HtmlAgilityPack.HtmlDocument doc = web.Load(url); // Load HTML from url
            HtmlNode? titleNode = doc.DocumentNode.SelectSingleNode(xpath);

            // Check if the initial request succeeded, if not, wait 500ms and try again
            if (string.IsNullOrWhiteSpace(titleNode.InnerText))
            {
                Thread.Sleep(500);
                doc = web.Load(url);
                titleNode = doc.DocumentNode.SelectSingleNode(xpath);
            }

            // Get title
            if (string.IsNullOrWhiteSpace(titleNode.InnerText))
            {
                // Get twitch vod title
                if (url.ToLower().Contains("twitch"))
                {
                    // Gets the 'content' attribute of the property og:title which contains the vod title
                    title = titleNode.GetAttributeValue("content", "default value");

                    /* Each vod title ends with '- username on Twitch', this loop finds the index of the
                        last '-' that occurs in the title */
                    int dashIndex = -1;
                    for (int i = title.Length - 1; i >= 0; i--)
                    {
                        // Check if a dash is found
                        if (title[i] == '-')
                        {
                            dashIndex = i;
                            break;
                        }
                    }

                    if (dashIndex == -1) { return; }

                    // Cut off the title at the last '-'
                    title = title.Remove(dashIndex).Trim();
                }
                else title = url; // Could not find title tag text and not a twitch link, so use the url for the title
            }
            else {
                // Get youtube video title
                if (url.ToLower().Contains("youtube")) 
                {
                    title = titleNode.InnerText;
                    title = title.Replace("- YouTube", "").Trim();
                }
                else title = titleNode.InnerText; // Get regular website title
            }

            // Add the link, display an error if it's a duplicate
            if (!LinkTracker.AddLink(new Link() { Url = url, Title = title, TimestampText = "0" /*TimeStamp = new TimeSpan(0)*/ }, true))
            {
                DuplicatedLink?.Invoke("Duplicate Link");
            }
        }

        // Trims whitespace and ensures URL scheme is present
        private static string NormalizeURL(string url) {
            url.Trim();

            // Add https if it's not there
            if (!url.StartsWith("https://")) {
                url = "https://" + url;
            }

            return url;
        }

        // Returns the current number of Links
        internal int LinkCount() {
            return Links.Count;
        }

        protected void OnPropertyChanged(string name) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
