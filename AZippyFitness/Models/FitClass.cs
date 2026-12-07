namespace AZippyFitness.Models
{
    public class FitClass
    {
        public int ClassNumber { get; set; }
        public double ClassFee { get; set; }
        public string? ClassTitle { get; set; }


        public enum CourseList
    {
        Yoga,
        Aerobics,
        Pilates,
        Martial_arts,
        Spinning,
        Weight_training,
        Cycling,
        Dance,
        Boxing,
        Barre,
        HIIT,
        Zumba,
        Cardio,
        CrossFit,
        Gymnastics

    }
    }
}
