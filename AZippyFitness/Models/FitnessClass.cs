using System.ComponentModel.DataAnnotations;

namespace AZippyFitness.Models
{
    public class FitnessClass
    {
        [Key]
        public int FitnessClassId { get; set; }

        [Display(Name ="Fitness Class Title")]
        public string? FitnessClassTitle { get; set; }

        [Display(Name ="Fitness Class Description")]
        public string? FitnessClassDescription { get; set; }

        [Display(Name ="Fitness Class Duration")]
        [Range(1,120,ErrorMessage ="Duration should be less than 120")]
        public int? FitnessClassDuration { get; set; }

        [Display(Name ="Calories Burned")]
        public int? FitnessClassCaloriesBurnedApprox { get; set; }

        [Display(Name ="Fitness Class Max Enrollees")]
        [Range(1,21,ErrorMessage ="Max Enrollees should be less than 21")]
        public int FitnessClassMaxEnrollees { get; set; }

        [Display(Name ="Fitness Class Fee")]
        [Range(1,51,ErrorMessage ="Fess Should be less than 51")]
        public double FitnessClassFee { get; set; }

           
    }

 
}
