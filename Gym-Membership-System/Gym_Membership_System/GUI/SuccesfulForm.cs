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
    public partial class Succesful_Form : Form
    {
        public Succesful_Form()
        {
            InitializeComponent();
        }

        public Succesful_Form(string title)
        {
            InitializeComponent();
            Title_Label.Text = title;
        }

        private void Animation_Panel_AutoSizeChanged(object sender, EventArgs e)
        {
            
        }
    }
}
