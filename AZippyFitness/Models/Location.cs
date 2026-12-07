using System.ComponentModel.DataAnnotations;

namespace AZippyFitness.Models
{
    public class Location
    {
        [Key]
        public int LocationId { get; set; }
        public string? LocationStreetAddress { get; set; }
        public string? LocationCity { get; set; }
        public string? LocationState { get; set; }
        public int? LocationZipCode { get; set; }
        public string? LocationShortName { get; set; }
        public string? LocationPhoneNumber { get; set; }

    }
}