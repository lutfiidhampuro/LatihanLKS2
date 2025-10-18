using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LatihanLKS2
{
    public partial class FormMain : Form
    {

        string name;

        public FormMain(string name)
        {
            InitializeComponent();
            this.name = name;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }

        private void btnMt_Click(object sender, EventArgs e)
        {
            new MasterTeacherForm().Show();
            Hide();
        }

        private void btnMs_Click(object sender, EventArgs e)
        {   
           new MasterStudentForm().Show();
           Hide();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            lblName.Text = $"Welome, {name}!";
        }
    }
}
