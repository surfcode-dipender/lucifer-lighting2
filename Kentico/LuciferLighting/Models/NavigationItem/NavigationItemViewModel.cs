using CMS.DocumentEngine.Types.Lucifer;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LuciferLighting.Models
{
    public class NavigationItemViewModel
    {
        // Defines the properties of the NavigationItemViewModel view model
        public int ID { get; }
        public int NodeID { get; }
        public System.Guid NodeGUID { get; }
        public string NavigationName { get; set; }
        public string NavigationUrl { get; set; }
        public bool HasChildren { get; set; }
        public int ChildrenCount { get; set; }
        public bool HasTwoColumnsSubmenu { get; set; }
        public bool HasThreeLevelSubmenu { get; set; }
        public bool HideHeading { get; set; }
        public int ItemIndex { get; set; }
        public List<NavigationItemViewModel> childrenItems = new List<NavigationItemViewModel>();
        // Maps the data from the NavigationItem page type's fields to the view model properties
        public NavigationItemViewModel(NavigationItem navigationItem)
        {
            ID = navigationItem.Fields.ID;
            NodeID = navigationItem.NodeID;
            NodeGUID = navigationItem.NodeGUID;
            NavigationName = !string.IsNullOrEmpty(navigationItem.NameWithSymbols) ? navigationItem.NameWithSymbols: navigationItem.Name;
            NavigationUrl = navigationItem.URL;
            ChildrenCount = 0;
            HasTwoColumnsSubmenu = false;
            HasTwoColumnsSubmenu = navigationItem.HasTwoColumnsSubmenu;//For Resources and Contacts
            HideHeading = false;
            HideHeading = navigationItem.HideHeading;
            HasThreeLevelSubmenu = false;//for Gallery
            HasChildren = false;
            ItemIndex = 2;
        }
    }
}