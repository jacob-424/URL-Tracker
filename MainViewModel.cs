using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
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

        public ICommand AddToListCommand { get; set; } // Command for adding a new link to the ListView
        public string? UrlText { get; set; } // Binds to the link text box
        public event Action<string>? DuplicatedLink;

        public MainViewModel()
        {
            AddToListCommand = new RelayCommand(AddToList, CanAddToList);
        }

        // Checks if we should add to the list
        private bool CanAddToList(object obj) {
            return true;
        }

        // Adds a new link to the list
        private void AddToList(object obj) {
            // Check for duplicate links
            if (!LinkTracker.AddLink(new Link() { Url = UrlText })) {
                DuplicatedLink?.Invoke("Duplicate Link");
            }
        }
    }
}
