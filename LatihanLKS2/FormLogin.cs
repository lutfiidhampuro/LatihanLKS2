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
    public partial class FormLogin : Form
    {
        public static string name;
        private DatabaseDataContext db = new DatabaseDataContext();
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (tbName.Text == "" || tbPassword.Text == "")
            {
                Helper.msw("All fields must be filled");
                return;
            }

            var id = db.Teachers.Where(x => x.Name == tbName.Text 
            && x.Password == tbPassword.Text).FirstOrDefault();
            if (id != null) 
            {
                Helper.Id = id.Id;
                Helper.Password = id.Password;
                Helper.Name = id.Name;

                FormMain mainForm = new FormMain(id.Name);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                Helper.msw("Your Data Is not Valid!");

                tbName.Clear();
                tbPassword.Clear();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tbName.Text = "Purwanto";
            tbPassword.Text = "admin123";
        }
    }
}
