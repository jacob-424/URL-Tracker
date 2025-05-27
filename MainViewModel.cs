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
            HttpClient client = new HttpClient();
            string? html = client.GetStringAsync(url).ToString();

            using StreamWriter writer = new StreamWriter("C:\\Users\\Jacob\\source\\repos\\Tracker\\html.txt", false);
            writer.Write(html);

        }
    }
}
