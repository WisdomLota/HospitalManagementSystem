using System;
using System.Windows.Forms;
using HospitalMS.BusinessLogicLayer;
using HospitalMS.Models;

namespace HospitalMS.Forms
{
    public partial class PatientForm : Form
    {
        private PatientBLL patientBLL = new PatientBLL();

        public PatientForm()
        {
            InitializeComponent();
            LoadPatients();
        }

        private void LoadPatients()
        {
            dgvPatients.DataSource = null;
            dgvPatients.DataSource = patientBLL.GetAllPatients();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Patient patient = new Patient
            {
                Name = txtName.Text,
                Age = int.Parse(txtAge.Text),
                Gender = cmbGender.Text,
                Contact = txtContact.Text,
                Address = txtAddress.Text
            };

            if (patientBLL.AddPatient(patient))
            {
                MessageBox.Show("Patient added successfully!");
                LoadPatients();
                ClearFields();
            }
            else
                MessageBox.Show("Failed to add patient.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null) return;

            Patient patient = new Patient
            {
                PatientID = Convert.ToInt32(dgvPatients.CurrentRow.Cells["PatientID"].Value),
                Name = txtName.Text,
                Age = int.Parse(txtAge.Text),
                Gender = cmbGender.Text,
                Contact = txtContact.Text,
                Address = txtAddress.Text
            };

            if (patientBLL.UpdatePatient(patient))
            {
                MessageBox.Show("Patient updated successfully!");
                LoadPatients();
                ClearFields();
            }
            else
                MessageBox.Show("Failed to update patient.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null) return;

            int patientID = Convert.ToInt32(dgvPatients.CurrentRow.Cells["PatientID"].Value);
            if (patientBLL.DeletePatient(patientID))
            {
                MessageBox.Show("Patient deleted successfully!");
                LoadPatients();
                ClearFields();
            }
            else
                MessageBox.Show("Failed to delete patient.");
        }

        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPatients.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value?.ToString() ?? string.Empty;
                txtAge.Text = row.Cells["Age"].Value?.ToString() ?? string.Empty;
                cmbGender.Text = row.Cells["Gender"].Value?.ToString() ?? string.Empty;
                txtContact.Text = row.Cells["Contact"].Value?.ToString() ?? string.Empty;
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtAge.Clear();
            cmbGender.SelectedIndex = -1;
            txtContact.Clear();
            txtAddress.Clear();
        }
    }
}