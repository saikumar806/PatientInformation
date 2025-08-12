using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientInformation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public string pid, pname;

        

        private void btnAccept_Click(object sender, EventArgs e)
        {
            pid=Convert.ToString(txtPid.Text);
            pname=Convert.ToString(txtPName.Text);
            txtPid.Text = "";
            txtPName.Text = "";
            txtPid.Focus();
        }
        private void btnDisplay_Click(object sender, EventArgs e)
        {
            lblpid.Text = "Patient ID is " + pid;
            laname.Text = "Patient name is " + pname;
        }
    }
}
