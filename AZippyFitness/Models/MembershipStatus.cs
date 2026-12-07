using System.ComponentModel.DataAnnotations;

namespace AZippyFitness.Models
{
    public class MembershipStatus
    {
        [Key]
        public int MembershipStatusId { get; set; }
        public string? MembershipStatusDescription { get; set; }
     
    }
}