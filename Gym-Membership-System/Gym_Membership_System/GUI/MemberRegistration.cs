using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_Membership_System.GUI
{
    public partial class MemberRegistration : Form
    {
        private Form previous;
        private System.Windows.Forms.Timer refreshTimer;
        public MemberRegistration()
        {
            InitializeComponent();
        }

        public MemberRegistration(Form previous)
        {
            InitializeComponent();
            this.previous = previous;
        }

        private void Register_Button_Click(object sender, EventArgs e)
        {
            bool isValid = true;

            // Clear all previous error indicators
            Error_fname.Hide();
            Error_lname.Hide();
            Error_gender.Hide();
            Error_contact.Hide();
            Error_email.Hide();
            Error_type.Hide();
            Error_plan.Hide();
            Error_date.Hide();

            string firstName = FirstName_TextBox.Text.Trim();
            string lastName = LastName_TextBox.Text.Trim();
            string middleName = MiddleName_TextBox.Text.Trim();
            string contactNumber = ContactNumber_TextBox.Text.Trim();
            string emailAddress = EmailAddress_TextBox.Text.Trim();
            string medicalConditions = MedicalCondi_TextBox.Text.Trim();
            string fitnessGoals = FitnessGoals_TextBox.Text.Trim();
            string workoutType = Workoutype_TextBox.Text.Trim();
            DateTime birthDate = Birthdate_DateTimePicker.Value;


            // Validate First Name
            if (string.IsNullOrWhiteSpace(FirstName_TextBox.Text))
            {
                Error_fname.Show();
                isValid = false;
            }

            // Validate Last Name
            if (string.IsNullOrWhiteSpace(LastName_TextBox.Text))
            {
                Error_lname.Show();
                isValid = false;
            }

            // Validate Gender
            if (!Male.Checked && !Female.Checked && !Others.Checked)
            {
                Error_gender.Show();
                isValid = false;
            }

            // Validate Contact Number
            if (string.IsNullOrWhiteSpace(ContactNumber_TextBox.Text))
            {
                Error_contact.Show();
                isValid = false;
            }

            // Validate Email
            if (string.IsNullOrWhiteSpace(EmailAddress_TextBox.Text))
            {
                Error_email.Show();
                isValid = false;
            }

            // Validate Membership Type
            if (!Gold.Checked && !Silver.Checked && !Platinum.Checked)
            {
                Error_type.Show();
                isValid = false;
            }

            // Validate Membership Plan
            if (!Weekly.Checked && !Monthly.Checked && !Yearly.Checked)
            {
                Error_plan.Show();
                isValid = false;
            }

            // Optionally validate date
            if (Birthdate_DateTimePicker.Value.Date >= DateTime.Today || (DateTime.Today.Year - Birthdate_DateTimePicker.Value.Year) < 16)
            {
                Error_date.Show();
                isValid = false;
            }

            // If validation failed, stop
            if (!isValid)
            {
                MessageBox.Show("Please correct the highlighted errors.", "Validation Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            MemberInfo.EnumGender gender = Male.Checked ? MemberInfo.EnumGender.Male :
                                Female.Checked ? MemberInfo.EnumGender.Female :
                                MemberInfo.EnumGender.Others;

            MemberInfo.ENUMMembershipType membershipType = Gold.Checked ? MemberInfo.ENUMMembershipType.Gold :
                                                           Platinum.Checked ? MemberInfo.ENUMMembershipType.Platinum :
                                                           MemberInfo.ENUMMembershipType.Silver;

            MemberInfo.ENUMMembershipPlan membershipPlan = Yearly.Checked ? MemberInfo.ENUMMembershipPlan.Yearly :
                                                           Monthly.Checked ? MemberInfo.ENUMMembershipPlan.Monthly :
                                                           MemberInfo.ENUMMembershipPlan.Weekly;

            MemberInfo info = new MemberInfo(firstName, lastName, middleName, gender, birthDate, contactNumber, emailAddress, medicalConditions, fitnessGoals, workoutType, membershipType, membershipPlan);

            RegisterMemberPayment_Form registerMemberPayment_Form = new RegisterMemberPayment_Form(this, info);
            this.Hide();
            var result = registerMemberPayment_Form.ShowDialog();

            if (result == DialogResult.OK && registerMemberPayment_Form.IsRegistered){
                previous.Show();
                this.Close();
            }
            else{
                this.Show(); // In case user canceled or closed
            }
        }

        private void Back_Button_Click(object sender, EventArgs e)
        {
            previous.Show();
            this.Close();
        }

        
    }
}
