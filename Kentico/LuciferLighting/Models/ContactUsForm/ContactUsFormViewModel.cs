using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LuciferLighting.Models
{
    public class ContactUsFormViewModel
    {
        [DisplayName("Name")]
        [DataType(DataType.Text)]
        [Required(ErrorMessage = "First name is required.")]
        [MaxLength(200, ErrorMessage = "The name cannot be longer than 200 characters.")]
        public string FirstName
        {
            get;
            set;
        }

        [DisplayName("Last name")]
        [DataType(DataType.Text)]
        [MaxLength(200, ErrorMessage = "The last name cannot be longer than 200 characters.")]
        public string LastName
        {
            get;
            set;
        }

        [DisplayName("Email address")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "The email address field is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [MaxLength(254, ErrorMessage = "The email address cannot be longer than 254 characters.")]
        public string Email
        {
            get;
            set;
        }

        [DisplayName("Company")]
        [DataType(DataType.Text)]
        [MaxLength(200, ErrorMessage = "The Company name cannot be longer than 200 characters.")]
        public string Company
        {
            get;
            set;
        }

        [DisplayName("City")]
        [DataType(DataType.Text)]
        [MaxLength(200, ErrorMessage = "The city name cannot be longer than 200 characters.")]
        public string City
        {
            get;
            set;
        }

        [DisplayName("State")]
        [DataType(DataType.Text)]
        [MaxLength(200, ErrorMessage = "The state cannot be longer than 200 characters.")]
        public string State
        {
            get;
            set;
        }

        [DisplayName("Country")]
        [DataType(DataType.Text)]
        [MaxLength(200, ErrorMessage = "The Country name cannot be longer than 200 characters.")]
        public string Country
        {
            get;
            set;
        }

        [DisplayName("Phone")]
        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "You must provide a phone number")]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Not a valid phone number")]
        public string Phone
        {
            get;
            set;
        }
        [DisplayName("Interests")]
        [DataType(DataType.MultilineText)]
        [Required(ErrorMessage = "The Interests field is required.")]
        [MaxLength(2000, ErrorMessage = "The Interests cannot be longer than 2000 characters.")]
        public string Interests
        {
            get;
            set;
        }

        [DisplayName("Tradeshow")]
        [Description("Tradeshow")]
        public Boolean Tradeshow
        {
            get;
            set;
        }

        [DisplayName("Magazine")]
        [Description("Magazine")]
        public Boolean Magazine
        {
            get;
            set;
        }
        [DisplayName("WebSearch")]
        [Description("WebSearch")]
        public Boolean WebSearch
        {
            get;
            set;
        }
        [DisplayName("Advertisement")]
        [Description("Advertisement")]
        public Boolean Advertisement
        {
            get;
            set;
        }
        [DisplayName("Recommendation")]
        [Description("Recommendation")]
        public Boolean Recommendation
        {
            get;
            set;
        }
        [DisplayName("Architect")]
        [Description("Architect")]
        public Boolean Architect
        {
            get;
            set;
        }
        [DisplayName("Contractor")]
        [Description("Contractor")]
        public Boolean Contractor
        {
            get;
            set;
        }
        [DisplayName("DistributorRepresentative")]
        [Description("DistributorRepresentative")]
        public Boolean DistributorRepresentative
        {
            get;
            set;
        }
        [DisplayName("Engineer")]
        [Description("Engineer")]
        public Boolean Engineer
        {
            get;
            set;
        }
        [DisplayName("InteriorDesigner")]
        [Description("InteriorDesigner")]
        public Boolean InteriorDesigner
        {
            get;
            set;
        }
        [DisplayName("LandscapeArchitect")]
        [Description("LandscapeArchitect")]
        public Boolean LandscapeArchitect
        {
            get;
            set;
        }
        [DisplayName("LightingDesigner")]
        [Description("LightingDesigner")]
        public Boolean LightingDesigner
        {
            get;
            set;
        }

        [DisplayName("Other")]
        [DataType(DataType.Text)]
        [MaxLength(50, ErrorMessage = "Other cannot be longer than 50 characters.")]
        public string Other
        {
            get;
            set;
        }
    }
}