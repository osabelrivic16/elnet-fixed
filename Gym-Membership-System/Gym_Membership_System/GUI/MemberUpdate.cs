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
    public partial class Member_Update : Form
    {
        private Form previous;
        private Queries queries;
        public Member_Update()
        {
            InitializeComponent();
        }

        public Member_Update(Form previous)
        {
            InitializeComponent();
            this.previous = previous;
            this.queries = new Queries();
        }

        private void Back_Button_Click(object sender, EventArgs e)
        {
            this.Close();
            this.previous.Show();
        }

        private async void Register_Button_Click(object sender, EventArgs e)
        {
            MemberInfo.ENUMMembershipType membershipType = Gold.Checked ? MemberInfo.ENUMMembershipType.Gold :
                                                           Platinum.Checked ? MemberInfo.ENUMMembershipType.Platinum :
                                                           MemberInfo.ENUMMembershipType.Silver;

            MemberInfo.ENUMMembershipPlan membershipPlan = Yearly.Checked ? MemberInfo.ENUMMembershipPlan.Yearly :
                                                           Monthly.Checked ? MemberInfo.ENUMMembershipPlan.Monthly :
                                                           MemberInfo.ENUMMembershipPlan.Weekly;
            queries.Update(Convert.ToInt32(MemberID_TextBox.Text), new MemberInfo(Contact_TextBox.Text, Email_TextBox.Text, Medical_TextBox.Text, Fitness_TextBox.Text, Workout_TextBox.Text, membershipType, membershipPlan));

            Succesful_Form succesful_Form = new Succesful_Form("Update Member");
            succesful_Form.Show();
            this.Hide();

            await Task.Delay(3000);

            succesful_Form.Close();
            this.previous.Show();
            this.Close();

        }
    }
}
