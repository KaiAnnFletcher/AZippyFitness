using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AZippyFitness.Migrations
{
    public partial class InitialDBCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FitnessClasses",
                columns: table => new
                {
                    FitnessClassId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FitnessClassTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FitnessClassDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FitnessClassDuration = table.Column<int>(type: "int", nullable: true),
                    FitnessClassCaloriesBurnedApprox = table.Column<int>(type: "int", nullable: true),
                    FitnessClassMaxEnrollees = table.Column<int>(type: "int", nullable: false),
                    FitnessClassFee = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FitnessClasses", x => x.FitnessClassId);
                });

            migrationBuilder.CreateTable(
                name: "MemberLocations",
                columns: table => new
                {
                    LocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationStreetAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationCity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationZipCode = table.Column<int>(type: "int", nullable: true),
                    LocationShortName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberLocations", x => x.LocationId);
                });

            migrationBuilder.CreateTable(
                name: "MembershipStatuses",
                columns: table => new
                {
                    MembershipStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MembershipStatusDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipStatuses", x => x.MembershipStatusId);
                });

            migrationBuilder.CreateTable(
                name: "Membershiptypes",
                columns: table => new
                {
                    MembershipTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MembershipTypeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MembershipMonthlyRate = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Membershiptypes", x => x.MembershipTypeId);
                });

            migrationBuilder.CreateTable(
                name: "PersonalTrainers",
                columns: table => new
                {
                    TrainerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainerFirstName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    TrainerLastName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrainerSpecialties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrainerPrimaryLocationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalTrainers", x => x.TrainerId);
                });

            migrationBuilder.CreateTable(
                name: "ClassSessions",
                columns: table => new
                {
                    ClassSessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FitnessClassId = table.Column<int>(type: "int", nullable: false),
                    ClassSessionStartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassSessions", x => x.ClassSessionId);
                    table.ForeignKey(
                        name: "FK_ClassSessions_FitnessClasses_FitnessClassId",
                        column: x => x.FitnessClassId,
                        principalTable: "FitnessClasses",
                        principalColumn: "FitnessClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClassSessions_MemberLocations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "MemberLocations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    MemberId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StreetAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZipCode = table.Column<int>(type: "int", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneHome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneMobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MembershipTypeId = table.Column<int>(type: "int", nullable: true),
                    Employer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployerZipCode = table.Column<int>(type: "int", nullable: true),
                    EmployerPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MembershipStatusId = table.Column<int>(type: "int", nullable: true),
                    EmergencyContactName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyContactRelationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrentAmountOwned = table.Column<double>(type: "float", nullable: true),
                    PrimaryLocationId = table.Column<int>(type: "int", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.MemberId);
                    table.ForeignKey(
                        name: "FK_Members_MemberLocations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "MemberLocations",
                        principalColumn: "LocationId");
                    table.ForeignKey(
                        name: "FK_Members_MembershipStatuses_MembershipStatusId",
                        column: x => x.MembershipStatusId,
                        principalTable: "MembershipStatuses",
                        principalColumn: "MembershipStatusId");
                    table.ForeignKey(
                        name: "FK_Members_Membershiptypes_MembershipTypeId",
                        column: x => x.MembershipTypeId,
                        principalTable: "Membershiptypes",
                        principalColumn: "MembershipTypeId");
                });

            migrationBuilder.CreateTable(
                name: "ClassEnrollees",
                columns: table => new
                {
                    EnrolleeRegistrationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassSessionId = table.Column<int>(type: "int", nullable: true),
                    MemberId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassEnrollees", x => x.EnrolleeRegistrationId);
                    table.ForeignKey(
                        name: "FK_ClassEnrollees_ClassSessions_ClassSessionId",
                        column: x => x.ClassSessionId,
                        principalTable: "ClassSessions",
                        principalColumn: "ClassSessionId");
                    table.ForeignKey(
                        name: "FK_ClassEnrollees_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "MemberId");
                });

            migrationBuilder.InsertData(
                table: "MemberLocations",
                columns: new[] { "LocationId", "LocationCity", "LocationPhoneNumber", "LocationShortName", "LocationState", "LocationStreetAddress", "LocationZipCode" },
                values: new object[,]
                {
                    { 1, "Schaumburg", "847-706-559", "AZippy Schaumburg", "IL", "1704 E Higgins", 603173 },
                    { 2, "Oak Park", "708-445-5460", "AZippy Oak Park", "IL", "403 N Harlem", 60301 }
                });

            migrationBuilder.InsertData(
                table: "MembershipStatuses",
                columns: new[] { "MembershipStatusId", "MembershipStatusDescription" },
                values: new object[,]
                {
                    { 1, "Good Standing" },
                    { 2, "Banned" },
                    { 3, "Suspended" },
                    { 4, "Quit" }
                });

            migrationBuilder.InsertData(
                table: "Membershiptypes",
                columns: new[] { "MembershipTypeId", "MembershipMonthlyRate", "MembershipTypeDescription" },
                values: new object[,]
                {
                    { 1, 75.0, "Single" },
                    { 2, 160.0, "Family" },
                    { 3, 60.0, "Social" }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "MemberId", "City", "CurrentAmountOwned", "EmailAddress", "EmergencyContactName", "EmergencyContactPhone", "EmergencyContactRelationship", "Employer", "EmployerPhone", "EmployerZipCode", "FirstName", "LastName", "LocationId", "MembershipStatusId", "MembershipTypeId", "PhoneHome", "PhoneMobile", "PrimaryLocationId", "State", "StreetAddress", "ZipCode" },
                values: new object[] { 101, "River Forest", null, "joedoe@somehwere.com", "Jane Doe", "708-366-3696", "Spouse", "XYZ Firm", "630-445-9809", null, "Joe", "Doe", null, 1, 1, "708-366-3696", "708-998-0873", 3, "IL", "7070 Anywhere Place", 60305 });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "MemberId", "City", "CurrentAmountOwned", "EmailAddress", "EmergencyContactName", "EmergencyContactPhone", "EmergencyContactRelationship", "Employer", "EmployerPhone", "EmployerZipCode", "FirstName", "LastName", "LocationId", "MembershipStatusId", "MembershipTypeId", "PhoneHome", "PhoneMobile", "PrimaryLocationId", "State", "StreetAddress", "ZipCode" },
                values: new object[] { 102, "Mockingbird Heights", null, "hermen@frights.com", "Lily", "310-100-1009", "Spouse", "Gateman Goodbury and Graves", "310-101-1109", null, "Hermen", "Munster", null, 1, 2, "310-100-1009", "310-100-1009", 1, "IL", "1313 Mockingbird Lane", 90000 });

            migrationBuilder.CreateIndex(
                name: "IX_ClassEnrollees_ClassSessionId",
                table: "ClassEnrollees",
                column: "ClassSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassEnrollees_MemberId",
                table: "ClassEnrollees",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassSessions_FitnessClassId",
                table: "ClassSessions",
                column: "FitnessClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassSessions_LocationId",
                table: "ClassSessions",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_LocationId",
                table: "Members",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_MembershipStatusId",
                table: "Members",
                column: "MembershipStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_MembershipTypeId",
                table: "Members",
                column: "MembershipTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClassEnrollees");

            migrationBuilder.DropTable(
                name: "PersonalTrainers");

            migrationBuilder.DropTable(
                name: "ClassSessions");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "FitnessClasses");

            migrationBuilder.DropTable(
                name: "MemberLocations");

            migrationBuilder.DropTable(
                name: "MembershipStatuses");

            migrationBuilder.DropTable(
                name: "Membershiptypes");
        }
    }
}
