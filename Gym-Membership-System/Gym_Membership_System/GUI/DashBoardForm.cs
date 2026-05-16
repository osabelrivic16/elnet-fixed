using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_Membership_System.GUI
{
    public partial class DashBoardForm : Form
    {
        private Form previousForm;
        private Queries queries;
        private System.Windows.Forms.Timer refreshTimer;
        private Login Log;
        private bool sortMemberIdAscending = true;
        private bool sortStaffIdAscending = true;
        private bool sortLogIdAscending = true;


        public DashBoardForm()
        {
            InitializeComponent();
        }
        public DashBoardForm(SigninForm signinForm, Login log)
        {
            InitializeComponent();
            this.previousForm = signinForm;
            this.Log = log;

        }
        private void Logout_Button_Click_1(object sender, EventArgs e)
        {
            this.Close();
            previousForm.Show();
        }

        private void DashBoardForm_Load(object sender, EventArgs e)
        {
            UserName_Label.Text = Log.UserName;
            Title_Label.Text = Log.Role.ToString();
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 1000; // 10 seconds (1000 ms = 1 sec)
            refreshTimer.Tick += (s, args) =>
            {
                Date_Label.Text = DateTime.Now.ToString("dd - MM - yyyy");
                Timer.Text = DateTime.Now.ToString("hh : mm : ss  tt");
            };
            refreshTimer.Start();
            queries = new Queries();
            if (Log.Role == Login.ENUMRole.Admin)
            {
                UpdateLogsDataGridView();
                UpdateLoginDataGridView();
            }
            else
            {
                DashBoardTab.TabPages.Remove(StaffTabs);
                DashBoardTab.TabPages.Remove(LogsTabs);
            }
            UpdateMembersDataGridView();
            MemberCountLabelCount();
            StaffCountLabelCount();


            Refresh_Button.PerformClick();

        }

        public void UpdateLogsDataGridView(List<RecordsLogs> recordsLogs = null)
        {
            if(recordsLogs == null) recordsLogs = queries.ReadLogs();

            Logs_DataGridView.DataSource = null;
            Logs_DataGridView.DataSource = recordsLogs;

            // Set headers
            Logs_DataGridView.Columns["UpdateType"].HeaderText = "Action Type";
            Logs_DataGridView.Columns["MemberID"].HeaderText = "Member ID";
            Logs_DataGridView.Columns["Date"].HeaderText = "Timestamp";
            Logs_DataGridView.Columns["Info"].HeaderText = "Details";

            // Format the Date column
            Logs_DataGridView.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm:ss tt";

            Logs_DataGridView.DefaultCellStyle.Padding = new Padding(3);

            Logs_DataGridView.Columns["UpdateType"].Width = 150;
            Logs_DataGridView.Columns["MemberID"].Width = 100;
            Logs_DataGridView.Columns["Date"].Width = 230;
            Logs_DataGridView.Columns["Info"].Width = 400;

            Logs_DataGridView.Refresh();

            int totalColumnWidth = Logs_DataGridView.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .Sum(c => c.Width);

            int visibleWidth = Logs_DataGridView.ClientSize.Width;

            Logs_hScrollBar.Minimum = 0;
            Logs_hScrollBar.Maximum = Math.Max(0, totalColumnWidth - visibleWidth);
            Logs_hScrollBar.LargeChange = visibleWidth;
            Logs_hScrollBar.SmallChange = 50;
            Logs_hScrollBar.Enabled = totalColumnWidth > visibleWidth;

            int rowCount = Logs_DataGridView.RowCount;
            int visibleRows = Logs_DataGridView.DisplayedRowCount(false);
            if (rowCount > visibleRows)
            {
                Logs_vScrollBar.Maximum = rowCount - 1;
                Logs_vScrollBar.LargeChange = visibleRows;
                Logs_vScrollBar.Enabled = true;
            }
            else
            {
                Logs_vScrollBar.Enabled = false;
                Logs_vScrollBar.Value = 0;
            }

        }

        private void Logs_vScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            Logs_DataGridView.FirstDisplayedScrollingRowIndex = Logs_vScrollBar.Value;
        }

        private void Logs_hScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            Logs_DataGridView.HorizontalScrollingOffset = Logs_hScrollBar.Value;
        }

        public void UpdateMembersDataGridView(List<MemberInfo> members = null)
        {
            if (members == null)
            {
                members = queries.ReadMemberInfo();
            }

            Members_DataGridView.DataSource = null;
            Members_DataGridView.DataSource = members;

            // Set headers
            Members_DataGridView.Columns["MemberID"].HeaderText = "Member ID";
            Members_DataGridView.Columns["FirstName"].HeaderText = "First Name";
            Members_DataGridView.Columns["MiddleName"].HeaderText = "Middle Name";
            Members_DataGridView.Columns["LastName"].HeaderText = "Last Name";
            Members_DataGridView.Columns["Gender"].HeaderText = "Gender";
            Members_DataGridView.Columns["BirthDate"].HeaderText = "Birth Date";
            Members_DataGridView.Columns["ContactNumber"].HeaderText = "Contact Number";
            Members_DataGridView.Columns["EmailAddress"].HeaderText = "Email Address";
            Members_DataGridView.Columns["MedicalConditions"].HeaderText = "Medical Conditions";
            Members_DataGridView.Columns["FitnessGoals"].HeaderText = "Fitness Goals";
            Members_DataGridView.Columns["PreferredWorkoutType"].HeaderText = "Workout Type";
            Members_DataGridView.Columns["MembershipType"].HeaderText = "Membership Type";
            Members_DataGridView.Columns["MembershipPlan"].HeaderText = "Membership Plan";

            Members_DataGridView.Columns["BirthDate"].DefaultCellStyle.Format = "MM-dd-yyyy";

            Members_DataGridView.Columns["MemberID"].Width = 100;
            Members_DataGridView.Columns["FirstName"].Width = 220;
            Members_DataGridView.Columns["MiddleName"].Width = 220;
            Members_DataGridView.Columns["LastName"].Width = 220;
            Members_DataGridView.Columns["Gender"].Width = 80;
            Members_DataGridView.Columns["BirthDate"].Width = 120;
            Members_DataGridView.Columns["ContactNumber"].Width = 150;
            Members_DataGridView.Columns["EmailAddress"].Width = 250;
            Members_DataGridView.Columns["MedicalConditions"].Width = 350;
            Members_DataGridView.Columns["FitnessGoals"].Width = 200;
            Members_DataGridView.Columns["PreferredWorkoutType"].Width = 180;
            Members_DataGridView.Columns["MembershipType"].Width = 150;
            Members_DataGridView.Columns["MembershipPlan"].Width = 150;

            // Force rendering
            Members_DataGridView.Refresh();

            int totalColumnWidth = Members_DataGridView.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .Sum(c => c.Width);

            int visibleWidth = Members_DataGridView.ClientSize.Width;

            Members_hScrollBar.Minimum = 0;
            Members_hScrollBar.Maximum = Math.Max(0, totalColumnWidth - visibleWidth);
            Members_hScrollBar.LargeChange = visibleWidth;
            Members_hScrollBar.SmallChange = 50;
            Members_hScrollBar.Enabled = totalColumnWidth > visibleWidth;

            int rowCount = Members_DataGridView.RowCount;
            int visibleRows = Members_DataGridView.DisplayedRowCount(false);
            if (rowCount > visibleRows)
            {
                Members_vScrollBar.Maximum = rowCount - 1;
                Members_vScrollBar.LargeChange = visibleRows;
                Members_vScrollBar.Enabled = true;
            }
            else
            {
                Members_vScrollBar.Enabled = false;
                Members_vScrollBar.Value = 0;
            }
        }

        private void Members_vScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            Members_DataGridView.FirstDisplayedScrollingRowIndex = Members_vScrollBar.Value;
        }

        private void Members_hScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            Members_DataGridView.HorizontalScrollingOffset = e.NewValue;
        }

        public void UpdateLoginDataGridView()
        {
            List<Login> logins = queries.ShowLogin();
            Staff_DataGridView.DataSource = null;
            Staff_DataGridView.DataSource = logins;

            Staff_DataGridView.Columns["LoginID"].HeaderText = "Login ID";
            Staff_DataGridView.Columns["UserName"].HeaderText = "UserName";
            Staff_DataGridView.Columns["Role"].HeaderText = "Role";

            Staff_DataGridView.Refresh();

            int rowCount = Staff_DataGridView.RowCount;
            int visibleRows = Staff_DataGridView.DisplayedRowCount(false);
            if (rowCount > visibleRows)
            {
                Staff_vScrollBar.Maximum = rowCount - 1;
                Staff_vScrollBar.LargeChange = visibleRows;
                Staff_vScrollBar.Enabled = true;
            }
            else
            {
                Staff_vScrollBar.Enabled = false;
                Staff_vScrollBar.Value = 0;
            }
        }

        private void Staff_vScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            Staff_DataGridView.FirstDisplayedScrollingRowIndex = Staff_vScrollBar.Value;
        }

        private void MemberCountLabelCount()
        {
            List<MemberInfo> members = queries.ReadMemberInfo();
            int memberCount = members.Count;
            MemberCountLabel.Text = memberCount.ToString();
        }

        private void StaffCountLabelCount()
        {
            List<Login> logins = queries.ShowLogin();
            int staffCount = logins.Count;
            StaffCountLabel.Text = staffCount.ToString();
        }

        private void DashBoardTab_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (DashBoardTab.SelectedTab.Name)
            {
                case "DashBoard":
                    TabTitleLabel.Text = "Dashboard";
                    break;
                case "MembersTab":
                    TabTitleLabel.Text = "Members";
                    break;
                case "StaffTabs":
                    TabTitleLabel.Text = "Staff";
                    break;
                case "LogsTabs":
                    TabTitleLabel.Text = "Logs";
                    break;
            }
        }

        private void RegisterMember_Button_Click(object sender, EventArgs e)
        {
            this.Hide();
            MemberRegistration memberRegistration = new MemberRegistration(this);
            memberRegistration.Show();
        }

        private void UpdateInfo_Click(object sender, EventArgs e)
        {
            this.Hide();
            Member_Update memberUpdate = new Member_Update(this);
            memberUpdate.Show();
        }

        private void Refresh_Button_Click(object sender, EventArgs e)
        {
            UpdateMembersDataGridView();
            MemberCountLabelCount();

            if (Log.Role == Login.ENUMRole.Admin)
            {
                UpdateLoginDataGridView();
                StaffCountLabelCount();
                UpdateLogsDataGridView();
            }
        }

        private void switch_memberlist_Click(object sender, EventArgs e)
        {
            List<MemberInfo> members = queries.ReadMemberInfo();

            if (sortMemberIdAscending)
            {
                members = members.OrderBy(m => m.MemberID).ToList();
                switch_memberlist.Text = "Sort Descending";
            }
            else
            {
                members = members.OrderByDescending(m => m.MemberID).ToList();
                switch_memberlist.Text = "Sort Ascending";
            }

            sortMemberIdAscending = !sortMemberIdAscending;
            UpdateMembersDataGridView(members);
            MemberCountLabel.Text = members.Count.ToString();
        }

        private void switch_stafflist_Click(object sender, EventArgs e)
        {
            List<Login> staffList = queries.ShowLogin();

            if (sortStaffIdAscending)
            {
                staffList = staffList.OrderBy(s => s.LoginID).ToList();
                switch_stafflist.Text = "Sort Descending";
            }
            else
            {
                staffList = staffList.OrderByDescending(s => s.LoginID).ToList();
                switch_stafflist.Text = "Sort Ascending";
            }

            sortStaffIdAscending = !sortStaffIdAscending;

            Staff_DataGridView.DataSource = null;
            Staff_DataGridView.DataSource = staffList;

            StaffCountLabel.Text = staffList.Count.ToString();
        }

        private void switch_recordlist_Click(object sender, EventArgs e)
        {
            List<RecordsLogs> logs = queries.ReadLogs();

            if (sortLogIdAscending)
            {
                logs = logs.OrderBy(log => log.MemberID).ToList();
                switch_recordlist.Text = "Sort Descending";
            }
            else
            {
                logs = logs.OrderByDescending(log => log.MemberID).ToList();
                switch_recordlist.Text = "Sort Ascending";
            }

            sortLogIdAscending = !sortLogIdAscending;
            UpdateLogsDataGridView(logs);
        }
    }
}
