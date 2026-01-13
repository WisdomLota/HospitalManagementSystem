using System;
using System.Windows.Forms;
using HospitalMS.BusinessLogicLayer;
using HospitalMS.Models;

namespace HospitalMS.Forms
{
    public partial class DoctorForm : Form
    {
        private DoctorBLL doctorBLL = new DoctorBLL();

        public DoctorForm()
        {
            InitializeComponent();
            LoadDoctors();
        }

        private void LoadDoctors()
        {
            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = doctorBLL.GetAllDoctors();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Doctor doctor = new Doctor
            {
                Name = txtName.Text,
                Specialization = txtSpecialization.Text,
                Contact = txtContact.Text,
                Schedule = txtSchedule.Text
            };

            if (doctorBLL.AddDoctor(doctor))
            {
                MessageBox.Show("Doctor added successfully!");
                LoadDoctors();
                ClearFields();
            }
            else
                MessageBox.Show("Failed to add doctor.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null) return;

            Doctor doctor = new Doctor
            {
                DoctorID = Convert.ToInt32(dgvDoctors.CurrentRow.Cells["DoctorID"].Value),
                Name = txtName.Text,
                Specialization = txtSpecialization.Text,
                Contact = txtContact.Text,
                Schedule = txtSchedule.Text
            };

            if (doctorBLL.UpdateDoctor(doctor))
            {
                MessageBox.Show("Doctor updated successfully!");
                LoadDoctors();
                ClearFields();
            }
            else
                MessageBox.Show("Failed to update doctor.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null) return;

            int doctorID = Convert.ToInt32(dgvDoctors.CurrentRow.Cells["DoctorID"].Value);
            if (doctorBLL.DeleteDoctor(doctorID))
            {
                MessageBox.Show("Doctor deleted successfully!");
                LoadDoctors();
                ClearFields();
            }
            else
                MessageBox.Show("Failed to delete doctor.");
        }

        private void dgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDoctors.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value?.ToString() ?? string.Empty;
                txtSpecialization.Text = row.Cells["Specialization"].Value?.ToString() ?? string.Empty;
                txtContact.Text = row.Cells["Contact"].Value?.ToString() ?? string.Empty;
                txtSchedule.Text = row.Cells["Schedule"].Value?.ToString() ?? string.Empty;
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtSpecialization.Clear();
            txtContact.Clear();
            txtSchedule.Clear();
        }
    }
}