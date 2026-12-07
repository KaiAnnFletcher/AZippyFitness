using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AZippyFitness.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public int? ZipCode { get; set; }
        public string? EmailAddress { get; set; }
        public string? PhoneHome { get; set; }
        public string? PhoneMobile { get; set; }

        
        public int? MembershipTypeId { get; set; }
        public string? Employer { get; set; }
        public int? EmployerZipCode { get; set; }
        public string? EmployerPhone { get; set; }
        public int? MembershipStatusId { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? EmergencyContactRelationship { get; set; }
        public double? CurrentAmountOwned { get; set; }
        public int? PrimaryLocationId { get; set; }
        public virtual MembershipType? MembershipType { get; set; }
        
        public virtual Location? Location { get; set; }

        public virtual MembershipStatus? MembershipStatus { get; set; }



    }
}
