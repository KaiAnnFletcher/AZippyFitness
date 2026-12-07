using Microsoft.EntityFrameworkCore;


namespace AZippyFitness.Models
{
    public class MemberDbContext:DbContext
    {
   

        public MemberDbContext(DbContextOptions<MemberDbContext> options) : base(options)
        {      
        }

        // New Classes Added

        #region New Classes
        public DbSet<FitnessClass>? FitnessClasses { get; set; }
        public DbSet<PersonalTrainer>? PersonalTrainers { get; set; }
        public DbSet<ClassSession>? ClassSessions { get; set; }
        public DbSet<ClassEnrollee>? ClassEnrollees { get; set; }

        #endregion

        #region Old Classes 
        public DbSet<Member>? Members { get; set; }
        public DbSet<MembershipType>? Membershiptypes { get; set; }

        public DbSet<MembershipStatus>? MembershipStatuses { get; set; }
        public DbSet<Location>? MemberLocations { get; set; }

        #endregion


        // Below code is for seeding records to database and it was for week 5 Assignment . IGNORE FOR NOW !!
        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<Member>().HasData(
                new Member
                {
                    MemberId=101,
                    FirstName="Joe",
                    LastName="Doe",
                    StreetAddress="7070 Anywhere Place",
                    City="River Forest",
                    State="IL",
                    ZipCode=60305,
                    EmailAddress="joedoe@somehwere.com",
                    PhoneHome="708-366-3696",
                    PhoneMobile="708-998-0873",
                    MembershipTypeId=1,
                    Employer="XYZ Firm",
                    EmployerPhone="630-445-9809",
                    MembershipStatusId=1,
                    EmergencyContactName="Jane Doe",
                    EmergencyContactPhone="708-366-3696",
                    EmergencyContactRelationship="Spouse",
                    PrimaryLocationId=3
                    
                },
                new Member
                {
                    MemberId = 102,
                    FirstName = "Hermen",
                    LastName = "Munster",
                    StreetAddress = "1313 Mockingbird Lane",
                    City = "Mockingbird Heights",
                    State = "IL",
                    ZipCode = 90000,
                    EmailAddress = "hermen@frights.com",
                    PhoneHome = "310-100-1009",
                    PhoneMobile = "310-100-1009",
                    MembershipTypeId = 2,
                    Employer = "Gateman Goodbury and Graves",
                    EmployerPhone = "310-101-1109",
                    MembershipStatusId = 1,
                    EmergencyContactName = "Lily",
                    EmergencyContactPhone = "310-100-1009",
                    EmergencyContactRelationship = "Spouse",
                    PrimaryLocationId = 1

                }
                );
            model.Entity<Location>().HasData(
                new Location { 
                    LocationId=1,
                    LocationShortName="AZippy Schaumburg",
                    LocationStreetAddress="1704 E Higgins",
                    LocationCity="Schaumburg",
                    LocationState="IL",
                    LocationZipCode=603173,
                    LocationPhoneNumber="847-706-559"
                },
                  new Location
                  {
                      LocationId = 2,
                      LocationShortName = "AZippy Oak Park",
                      LocationStreetAddress = "403 N Harlem",
                      LocationCity = "Oak Park",
                      LocationState = "IL",
                      LocationZipCode = 60301,
                      LocationPhoneNumber = "708-445-5460"
                  }

                );

            model.Entity<MembershipStatus>().HasData(
                new MembershipStatus
                {
                    MembershipStatusId=1,
                    MembershipStatusDescription="Good Standing"
                },
                new MembershipStatus
                {
                    MembershipStatusId = 2,
                    MembershipStatusDescription = "Banned"
                },
                new MembershipStatus
                {
                    MembershipStatusId = 3,
                    MembershipStatusDescription = "Suspended"
                },
                new MembershipStatus
                {
                    MembershipStatusId = 4,
                    MembershipStatusDescription = "Quit"
                }

                );

            model.Entity<MembershipType>().HasData(
                new MembershipType { MembershipTypeId=1, MembershipTypeDescription="Single", MembershipMonthlyRate=75.0},
                new MembershipType { MembershipTypeId = 2, MembershipTypeDescription = "Family", MembershipMonthlyRate = 160.0 },
                new MembershipType { MembershipTypeId = 3, MembershipTypeDescription = "Social", MembershipMonthlyRate = 60.0 }
                );
            model.Entity<PersonalTrainer>().HasData(
             new PersonalTrainer
             {
                 TrainerId = 1,
                 TrainerFirstName = "Amandla",
                 TrainerLastName = "Stenberg",
                 Gender = "Female",
                 TrainerSpecialties = "Cardio",
                 TrainerPrimaryLocationId = 10
             },
             new PersonalTrainer
             {
                 TrainerId = 2,
                 TrainerFirstName = "Jennifer",
                 TrainerLastName = "Lawrence",
                 Gender = "Female",
                 TrainerSpecialties = "Weights",
                 TrainerPrimaryLocationId = 20
             },
             new PersonalTrainer
             {
                 TrainerId = 3,
                 TrainerFirstName = "Jason",
                 TrainerLastName = "Mamoa",
                 Gender = "Male",
                 TrainerSpecialties = "Yoga",
                 TrainerPrimaryLocationId = 30
             }
             );

        }

      
    }
}
