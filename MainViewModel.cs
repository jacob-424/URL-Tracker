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

        public ICommand AddToListCommand { get; set; } // Command for adding a new link to the ListView
        public event Action<string>? DuplicatedLink;

        public MainViewModel()
        {
            AddToListCommand = new RelayCommand(AddToList, CanAddToList);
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

        internal void ProcessUrl(string url) {
            HtmlWeb web = new HtmlWeb();
            HtmlDocument doc = web.Load(url); // Load HTML from url
            HtmlNode? titleNode = null; // Node representing the title
            string title = ""; // Title text

            if (url.ToLower().Contains("youtube"))
            {
                // Gets a node representing the title
                titleNode = doc.DocumentNode.SelectSingleNode("//head/title");

                // Check if there was no title found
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
                
                // Check if there was no title found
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

                // Cut off the title at the last '-'
                title = title.Remove(dashIndex).Trim();
            }

            // Add the link, display an error if it's a duplicate
            if (!LinkTracker.AddLink(new Link() { Url = url, Title = title, TimeStamp = new TimeSpan(0) }, true))
            {
                DuplicatedLink?.Invoke("Duplicate Link");
            }
        }
    }
}
