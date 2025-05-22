using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Tracker.Commands;
using Tracker.Models;

namespace Tracker
{
    public class MainViewModel
    {
        // Creates a new reference to the collection of links so it can be binded to the ListView
        public ObservableCollection<Link> Links { get; } = LinkTracker.GetLinks();

        // Command for adding a new link to the ListView
        public ICommand AddToListCommand { get; set; }

        // Binds to the link text box
        public string? UrlText { get; set; }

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
            LinkTracker.AddLink(new Link() { Url = UrlText });
        }
    }
}
