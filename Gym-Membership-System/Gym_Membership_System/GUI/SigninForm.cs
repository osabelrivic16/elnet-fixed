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
    public partial class SigninForm : Form
    {
        private Queries queries;
        public SigninForm()
        {
            InitializeComponent();
            queries = new Queries();
            this.AcceptButton = Login_Button;
        }

        private async void Login_Button_Click(object sender, EventArgs e)
        {
            Fill_ErrorMessage.Hide();
            Invalid_ErrorMessage.Hide();

            List<Login> logins = queries.ShowLogin();

            var matchedUser = logins.FirstOrDefault(login =>
                login.UserName.Equals(Email_TextBox.Text, StringComparison.OrdinalIgnoreCase) &&
                login.Password == Password_TextBox.Text);

            if (string.IsNullOrEmpty(Email_TextBox.Text) || string.IsNullOrEmpty(Password_TextBox.Text))
            {
                Fill_ErrorMessage.Show();
                return;
            }
            else if (matchedUser != null)
            {
                if (!RememberMe_CheckBox.Checked)
                {
                    Email_TextBox.Text = null;
                    Password_TextBox.Text = null;
                }
                this.Hide();
                Succesful_Form succesfulForm = new Succesful_Form("Loging in");
                succesfulForm.Show();

                await Task.Delay(3000);

                succesfulForm.Close();
                DashBoardForm dashboardForm = new DashBoardForm(this, matchedUser);
                dashboardForm.Show();
            }
            else
            {
                Invalid_ErrorMessage.Show();
                return;
            }
        }

        private void Register_Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            RegisterStaffForm registrationForm = new RegisterStaffForm(this);
            registrationForm.Show();
        }

        
            
            
        
    }
}
