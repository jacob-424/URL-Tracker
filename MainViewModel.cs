using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Tracker.Commands;
using Tracker.Models;
using HtmlAgilityPack;
using System.Security.Policy;
using System.ComponentModel;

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

            // TODO: learn this. Executes whenever the link collection changes
            Links.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged("LinkCount");
            };
        }

        // Checks if we should add to the list
        private bool CanAddToList(object obj)
        {
            return true;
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

        private bool CanRemoveFromList(object obj) {
            return true;
        }

        private void RemoveFromList(object obj) {
            Link link = (Link)obj;
            LinkTracker.RemoveLink(link);
        }

        private bool CanOpenLink(object obj) {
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

        // Retrieves the title of the video/vod from the url and adds the new Link to the list
        internal void ProcessUrl(string url) {
            HtmlWeb web = new HtmlWeb();
            HtmlDocument doc = web.Load(url); // Load HTML from url
            HtmlNode? titleNode = null; // Node representing the title
            string title = ""; // Title text

            if (url.ToLower().Contains("youtube"))
            {
                // Gets a node representing the title
                titleNode = doc.DocumentNode.SelectSingleNode("//head/title");

                // Display an error if there was no title found
                if (titleNode == null)
                {
                    MessageBox.Show("Null youtube node");
                }

                // Get the text of the title node
                title = titleNode.InnerText;
                title = title.Replace("- YouTube", "").Trim();
            }
            else if (url.ToLower().Contains("twitch")) {
                
                /* Initial request to twitch does not send the full HTML with the vod title,
                    so need to wait 500 miliseconds and request the page again */
                Thread.Sleep(500);
                doc = web.Load(url);

                // Gets a node representing the stream vod title
                /* Right clicked and viewed page source on twitch, then found the property og:title which
                    contains the vod title. SelectSingleNode will parse for this property and return a node
                    that represents it. There are other things that contain the title like, 'title' and 'twitter:title',
                    but they return null more often than og:title */
                titleNode = doc.DocumentNode.SelectSingleNode("//meta[@property=\"og:title\"]");
                
                // Display an error if there was no title found
                if (titleNode == null)
                {
                    MessageBox.Show("Null twitch node");
                }

                // Gets the 'content' attribute of the property og:title. 'content' contains the vod title
                title = titleNode.GetAttributeValue("content", "default value");

                /* Each vod title ends with '- username on Twitch', this loop finds the index of the
                    last '-' that occurs in the title */
                int dashIndex = -1;
                for (int i = title.Length - 1; i >= 0; i--)
                {
                    // Check if a dash is found
                    if (title[i] == '-') {
                        dashIndex = i;
                        break;
                    }
                }

                if (dashIndex == -1) { return; }

                // Cut off the title at the last '-'
                title = title.Remove(dashIndex).Trim();
            }

            // Add the link, display an error if it's a duplicate
            if (!LinkTracker.AddLink(new Link() { Url = url, Title = title, TimestampText = "0" /*TimeStamp = new TimeSpan(0)*/ }, true))
            {
                DuplicatedLink?.Invoke("Duplicate Link");
            }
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
