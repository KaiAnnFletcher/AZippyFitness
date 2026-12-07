using System.ComponentModel.DataAnnotations;

namespace AZippyFitness.Models
{
    public class MembershipType
    {
        [Key]
        public int MembershipTypeId { get; set; }
        public string? MembershipTypeDescription { get; set; }
        public double? MembershipMonthlyRate { get; set; }
        
    }
}