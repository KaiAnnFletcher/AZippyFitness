using System.ComponentModel.DataAnnotations;

namespace AZippyFitness.Models
{
    public class ClassEnrollee
    {
        [Key]
        public int EnrolleeRegistrationId { get; set; }

        public int? ClassSessionId { get; set; }

        public int? MemberId { get; set; }

        public virtual ClassSession? ClassSession { get; set; }
        public virtual Member? Member { get; set; }

    }
}
