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
    public partial class RegisterMemberPayment_Form : Form
    {
        private Form previous;
        private Queries queries;
        private MemberInfo info;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsRegistered { get; private set; } = false;

        public RegisterMemberPayment_Form()
        {
            InitializeComponent();
        }

        public RegisterMemberPayment_Form(Form previous, MemberInfo info)
        {
            InitializeComponent();
            this.previous = previous;
            queries = new Queries();
            this.info = info;
            Payment_Bill bill = new Payment_Bill(info.MembershipType, info.MembershipPlan, 0.0f); // Assuming 0% discount for now

            fname_Label.Text = info.FirstName;
            lname_Label.Text = info.LastName;
            mname_Label.Text = info.MiddleName;
            g_Label.Text = info.Gender.ToString();
            bday_Label.Text = info.BirthDate?.ToString("MM/dd/yyyy");
            contact_Label.Text = info.ContactNumber;
            email_Label.Text = info.EmailAddress;
            med_Label.Text = info.MedicalConditions;
            goals_Label.Text = info.FitnessGoals;
            workout_Label.Text = info.PreferredWorkoutType;
            type_Label.Text = info.MembershipType.ToString();
            plan_Label.Text = info.MembershipPlan.ToString();
            type_Label2.Text = info.MembershipType.ToString();
            plan_Label2.Text = info.MembershipPlan.ToString();
            total_label.Text = bill.Membership_Fee.ToString("C2"); // Format as currency

        }

        private async void Register_Button_Click(object sender, EventArgs e)
        {
            bool success = queries.Register(this.info);

            if (!success)
            {
                MessageBox.Show("Registration failed. Please check your database connection and try again.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Succesful_Form succesful_Form = new Succesful_Form("Register Member");
            succesful_Form.Show();
            this.Hide();
            await Task.Delay(3000);

            succesful_Form.Close();

            IsRegistered = true; 
            this.DialogResult = DialogResult.OK; 
            this.Close(); 
        }

        private void Back_Button_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        
    }
}
