using System.ComponentModel.DataAnnotations;

namespace AZippyFitness.Models
{
    public class ClassSession
    {
        [Key]
        public int ClassSessionId { get; set; }

        public int FitnessClassId { get; set; }

        [Display(Name = "Class Start Time")]
        public DateTime? ClassSessionStartTime { get; set; }

        public int LocationId { get; set; }

        public virtual FitnessClass? FitnessClass { get; set; }
        public virtual Location? Location { get; set; }  
    }
}