using System.Text;

public class MemberInfo
{
    public int MemberID { get; set; } // Unique identifier for each member
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? MiddleName { get; set; } // Nullable to allow for cases where middle name is not provided
    public EnumGender? Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? ContactNumber { get; set; }
    public string? EmailAddress { get; set; }
    public string? MedicalConditions { get; set; }
    public string? FitnessGoals { get; set; }
    public string? PreferredWorkoutType { get; set; }
    public ENUMMembershipType? MembershipType { get; set; }
    public ENUMMembershipPlan? MembershipPlan { get; set; }

    // Parameterized constructor
    public MemberInfo(string? firstName, string? lastName, string? middleName, EnumGender gender, DateTime? birthDate, string? contactNumber, string? emailAddress,
                        string? medicalConditions, string? fitnessGoals, string? preferredWorkoutType, 
                        ENUMMembershipType? membershipType, ENUMMembershipPlan? membershipPlan)
    {
        this.FirstName = firstName;
        this.LastName = lastName;
        this.MiddleName = middleName;
        this.Gender = gender;
        this.BirthDate = birthDate;
        this.ContactNumber = contactNumber;
        this.EmailAddress = emailAddress;

        this.MedicalConditions = medicalConditions;
        this.FitnessGoals = fitnessGoals;
        this.PreferredWorkoutType = preferredWorkoutType;
        
        this.MembershipType = membershipType;
        this.MembershipPlan = membershipPlan;
    }

    // Constructor with MemberID
    public MemberInfo(int memberID, string? firstName, string? lastName, string? middleName, EnumGender gender, DateTime? birthDate, string? contactNumber, string? emailAddress,
                        string? medicalConditions, string? fitnessGoals, string? preferredWorkoutType, 
                        ENUMMembershipType? membershipType, ENUMMembershipPlan? membershipPlan)
    {
        this.MemberID = memberID;
        this.FirstName = firstName;
        this.LastName = lastName;
        this.MiddleName = middleName;
        this.Gender = gender;
        this.BirthDate = birthDate;
        this.ContactNumber = contactNumber;
        this.EmailAddress = emailAddress;

        this.MedicalConditions = medicalConditions;
        this.FitnessGoals = fitnessGoals;
        this.PreferredWorkoutType = preferredWorkoutType;
        
        this.MembershipType = membershipType;
        this.MembershipPlan = membershipPlan;
    }

    public MemberInfo(string? contactNumber, string? emailAddress, string? medicalConditions, string? fitnessGoals, string? preferredWorkoutType, ENUMMembershipType? membershipType, ENUMMembershipPlan? membershipPlan)
    {
        this.ContactNumber = contactNumber;
        this.EmailAddress = emailAddress;
        this.MedicalConditions = medicalConditions;
        this.FitnessGoals = fitnessGoals;
        this.PreferredWorkoutType = preferredWorkoutType;
        this.MembershipType = membershipType;
        this.MembershipPlan = membershipPlan;
    }

    // Method to return all information as a string
    public override string ToString()
    {
        return $"\nMemberID: {MemberID}\n" +
               $"Personal Information:\n" +
               $"Name: {FirstName} {MiddleName} {LastName}\n" +
               $"Gender: {Gender}\n" +
               $"Birth Date: {BirthDate:MM-dd-yyyy}\n" +
               $"Contact Number: {ContactNumber}\n" +
               $"Email Address: {EmailAddress}\n" +
               $"Health and Fitness Information:\n" +
               $"Medical Conditions: {MedicalConditions}\n" +
               $"Fitness Goals: {FitnessGoals}\n" +
               $"Preferred Workout Type: {PreferredWorkoutType}\n" +
               $"Membership Details:\n" +
               $"Membership Type: {MembershipType}\n" +
               $"Membership Plan: {MembershipPlan}";
    }

    public enum ENUMMembershipType // Enum for membership plans
    {
        Silver,
        Gold,
        Platinum
    }
    public enum ENUMMembershipPlan // Enum for membership durations
    {   //'Weekly','Monthly','Yearly'
        Weekly,
        Monthly,
        Yearly,
    }
    public enum EnumGender // Enum for Gender
    {
        Male,
        Female,
        Others
    }
    
}