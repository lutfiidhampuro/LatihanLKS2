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
    public partial class MasterStudentForm : Form
    {
        private DatabaseDataContext db = new DatabaseDataContext();
        int selectedId = -1;
        public MasterStudentForm()
        {
            InitializeComponent();
        }

        void clearfield()
        {
            tbName.Clear();
            cboGen.Text = "Male";
            tbAddress.Clear();
            tbPhone.Clear();
            tbClass.Clear();
        }

        private void LoadDgv()
        {
            dgvData.Columns.Clear();
            var data = db.Students.Where(x => x.Name.Contains(tbSearch.Text)).Select(x => new
            {
                x.Id,
                x.Name,
                x.Class,
                x.Gender,
                x.Address,
                x.Phone,
            });
            dgvData.DataSource = data;
            dgvData.Columns["Id"].Visible = false;
        }

        void showDataCbo()
        {
            var data = new List<string>();
            data.Add("Male");
            data.Add("Female");

            cboGen.DataSource = data;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            var newData = new Student();
            newData.Name = tbName.Text;
            newData.Gender = cboGen.Text;
            newData.Address = tbAddress.Text;
            newData.Phone = tbPhone.Text;
            newData.Class = tbClass.Text;

            db.Students.InsertOnSubmit(newData);
            db.SubmitChanges();

            LoadDgv();

            clearfield();
            
        }



        private void MasterStudentForm_Load(object sender, EventArgs e)
        {
            LoadDgv();
            showDataCbo();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            LoadDgv();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                selectedId = (int)dgvData.Rows[e.RowIndex].Cells["Id"].Value;
                tbName.Text = dgvData.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                cboGen.Text = dgvData.Rows[e.RowIndex].Cells["Gender"].Value.ToString();
                tbAddress.Text = dgvData.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                tbPhone.Text = dgvData.Rows[e.RowIndex].Cells["Phone"].Value.ToString();
                tbClass.Text = dgvData.Rows[e.RowIndex].Cells["Class"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                Helper.msw("Please select a row to update");
                return;
            }

            var dataStudent = db.Students.Where(x => x.Id == selectedId).FirstOrDefault();
            dataStudent.Name = tbName.Text;
            dataStudent.Address = tbAddress.Text;
            dataStudent.Phone = tbPhone.Text;
            dataStudent.Class = tbClass.Text;
            dataStudent.Gender = cboGen.Text;

            db.SubmitChanges();
            clearfield();
            LoadDgv();
            Helper.msi("Data Successfully Updated");
            selectedId = -1;

        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                Helper.msw("Please select a row to delete");
                return;
            }

            var dataStudent = db.Students.Where(x => x.Id == selectedId).FirstOrDefault();

            db.Students.DeleteOnSubmit(dataStudent);
            db.SubmitChanges();
            clearfield();
            LoadDgv();
            Helper.msi("Data Successfully Deleted");
            selectedId = -1;

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMain(Helper.Name).Show();
            Hide();
        }
    }
}
