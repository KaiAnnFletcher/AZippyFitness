
using System.ComponentModel.DataAnnotations;

namespace AZippyFitness.Models
{
    public class PersonalTrainer
    {
      
        [Key]
        public int TrainerId { get; set; }

        [Display(Name ="Trainer First Name")]
       // [Range(2,25,ErrorMessage ="First Name should be between 2 to 25 characters")]
        [StringLength(25, ErrorMessage = "First Name cannot be longer than 25 characters")]
        public string? TrainerFirstName { get; set; }
        
        [Display(Name ="Trainer Last Name")]
      //  [Range(2,25,ErrorMessage ="Last Name should be between 2 to 25 characters")]
        [StringLength(25,ErrorMessage ="Last Name cannot be longer than 25 characters")]
        public string? TrainerLastName { get; set; }

        [Display(Name ="Gender")]
        public string? Gender { get; set; }

        [Display(Name ="Trainer Specialities")]
        public string? TrainerSpecialties { get; set; }


        [Display(Name ="Trainer Primary Location")]
        public int? TrainerPrimaryLocationId { get; set; }


    }
}
