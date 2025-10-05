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
    public partial class MasterTeacherForm : Form
    {
        private DatabaseDataContext db = new DatabaseDataContext();
        int SelectedId;
        public MasterTeacherForm()
        {
            InitializeComponent();
        }

        private void MasterTeacherForm_Load(object sender, EventArgs e)
        {
            showData();
            showDataCbo();
        }

        void showDataCbo()
        {
            var data = new List<string>();
            data.Add("Male");
            data.Add("Female");

            cboGen.DataSource = data;
        }

        void clearField()
        {
            tbName.Clear();
            tbPhone.Clear();
            cboGen.Text = "Male";
            tbAddress.Clear();
            tbPass.Clear();
            tbSubj.Clear();
            tbPhone.Clear();
        }

        private void showData()
        {
            dgvData.Columns.Clear();
            var data = db.Teachers.Where(x => x.Name.Contains(tbSearch.Text)).
                Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Gender,
                    x.Address,
                    x.Phone,
                    x.Subject,
                    x.Password,

                });
            dgvData.DataSource = data;
            dgvData.Columns["Id"].Visible = false;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            var newData = new Teacher();
            newData.Name = tbName.Text;
            newData.Phone = tbPhone.Text;
            newData.Gender = cboGen.Text;
            newData.Address = tbAddress.Text;
            newData.Subject = tbSubj.Text;
            newData.Password = tbPass.Text;

            db.Teachers.InsertOnSubmit(newData);
            db.SubmitChanges();

            showData();
            clearField();

        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            showData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (SelectedId == -1)
            {
                Helper.msw("Please select a row to update");
                return;
            }

            var teacher = db.Teachers.Where(x => x.Id == SelectedId).FirstOrDefault();
            teacher.Name = tbName.Text;
            teacher.Phone = tbPhone.Text;
            teacher.Subject = tbSubj.Text;
            teacher.Password = tbPass.Text;
            teacher.Gender = cboGen.Text;
            teacher.Address = tbAddress.Text;

            db.SubmitChanges();
            showData();
            clearField();
            Helper.msi("Data successfully updated");
            SelectedId = -1;
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (SelectedId == -1)
            {
                Helper.msw("Please select a row to delete");
                return;
            }

            var teacher = db.Teachers.Where(x => x.Id == SelectedId).FirstOrDefault();

            db.Teachers.DeleteOnSubmit(teacher);
            db.SubmitChanges();
            showData();
            clearField();
            Helper.msi("Data successfully deleted");
            SelectedId = -1;
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == 0) 
            {
                SelectedId = (int)dgvData.Rows[e.RowIndex].Cells["Id"].Value;
                tbName.Text = dgvData.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                tbAddress.Text = dgvData.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                cboGen.Text = dgvData.Rows[e.RowIndex].Cells["Gender"].Value.ToString();
                tbPhone.Text = dgvData.Rows[e.RowIndex].Cells["Phone"].Value.ToString();
                tbSubj.Text = dgvData.Rows[e.RowIndex].Cells["Subject"].Value.ToString();
                tbPass.Text = dgvData.Rows[e.RowIndex].Cells["Password"].Value.ToString();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMain(Helper.Name).Show();
            Hide();
        }
    }
}
