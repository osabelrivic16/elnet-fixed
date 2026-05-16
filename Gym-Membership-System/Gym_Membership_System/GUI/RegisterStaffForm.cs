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
    public partial class RegisterStaffForm : Form
    {
        private Form previousForm;
        private Queries queries;
        private System.Windows.Forms.Timer refreshTimer;
        public RegisterStaffForm()
        {
            InitializeComponent();
        }

        public RegisterStaffForm(Form previousForm)
        {
            InitializeComponent();
            this.previousForm = previousForm;
            queries = new Queries();
        }

        private void Back_Button_Click(object sender, EventArgs e)
        {
            this.Close();
            previousForm.Show();
        }

        
        private async void Register_Button_Click(object sender, EventArgs e)
        {
            FATMB.Hide();
            EDU.Hide();
            InvalidEmail.Hide();
            EP.Hide();
            PassIncorrect.Hide();

            List<Login> loginList = queries.ShowLogin();
            string enteredUsername = UserName_TextBox.Text.Trim();
            string enteredEmail = Email_TextBox.Text.Trim();
            string enteredPassword = Password_TextBox.Text;
            string retypePassword = RetypePassword_TextBox.Text;

            if (string.IsNullOrEmpty(enteredUsername) &&
                string.IsNullOrEmpty(enteredEmail) &&
                string.IsNullOrEmpty(enteredPassword) &&
                string.IsNullOrEmpty(retypePassword))
            {
                FATMB.Show();
                return;
            }

            if (loginList.Any(login => login.UserName.Equals(enteredUsername, StringComparison.OrdinalIgnoreCase)))
            {
                EDU.Show(); // EDU now means "username taken"
                return;
            }
            
            if (string.IsNullOrEmpty(enteredEmail))
            {
                InvalidEmail.Show();
                return;
            }

            if (string.IsNullOrEmpty(enteredPassword))
            {
                EP.Show();
                return;
            }


            if (enteredPassword != retypePassword)
            {
                PassIncorrect.Show();
                return;
            }

            if (RoleAdmin.Checked)
            {
                queries.RegisterStaff(new Login(0 ,enteredUsername, enteredPassword, Login.ENUMRole.Admin));
            }
            else if (RoleStaff.Checked)
            {
                queries.RegisterStaff(new Login(0, enteredUsername, enteredPassword, Login.ENUMRole.Staff));
            }
            else
            {
                MessageBox.Show("Please select a role (Admin or Staff).", "Missing Role", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Succesful_Form successfulForm = new Succesful_Form("Registered Member");
            successfulForm.Show();
            this.Hide();

            await Task.Delay(3000); // Wait for 3 seconds asynchronously

            successfulForm.Close();
            this.previousForm.Show();
            this.Close();

        }


    }
}
