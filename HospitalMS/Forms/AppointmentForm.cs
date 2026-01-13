using System;
using System.Windows.Forms;
using HospitalMS.BusinessLogicLayer;
using HospitalMS.Models;

namespace HospitalMS.Forms
{
    public partial class AppointmentForm : Form
    {
        private AppointmentBLL appointmentBLL = new AppointmentBLL();
        private PatientBLL patientBLL = new PatientBLL();
        private DoctorBLL doctorBLL = new DoctorBLL();

        public AppointmentForm()
        {
            InitializeComponent();
            LoadAppointments();
            LoadPatients();
            LoadDoctors();
        }

        private void LoadAppointments()
        {
            dgvAppointments.DataSource = null;
            dgvAppointments.DataSource = appointmentBLL.GetAllAppointments();
        }

        private void LoadPatients()
        {
            cmbPatient.DataSource = patientBLL.GetAllPatients();
            cmbPatient.DisplayMember = "Name";
            cmbPatient.ValueMember = "PatientID";
        }

        private void LoadDoctors()
        {
            cmbDoctor.DataSource = doctorBLL.GetAllDoctors();
            cmbDoctor.DisplayMember = "Name";
            cmbDoctor.ValueMember = "DoctorID";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Appointment appointment = new Appointment
            {
                PatientID = (int)cmbPatient.SelectedValue!,
                DoctorID = (int)cmbDoctor.SelectedValue!,
                AppointmentDate = dtpAppointment.Value,
                Status = cmbStatus.Text,
                Fee = decimal.Parse(txtFee.Text)
            };

            if (appointmentBLL.AddAppointment(appointment))
            {
                MessageBox.Show("Appointment added successfully!");
                LoadAppointments();
                ClearFields();
            }
            else
                MessageBox.Show("Failed to add appointment.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null) return;

            int appointmentID = Convert.ToInt32(dgvAppointments.CurrentRow.Cells["AppointmentID"].Value);
            string status = cmbStatus.Text;

            if (appointmentBLL.UpdateAppointmentStatus(appointmentID, status))
            {
                MessageBox.Show("Appointment status updated!");
                LoadAppointments();
            }
            else
                MessageBox.Show("Failed to update appointment.");
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];
                cmbStatus.Text = row.Cells["Status"].Value?.ToString() ?? string.Empty;
            }
        }

        private void ClearFields()
        {
            cmbPatient.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            dtpAppointment.Value = DateTime.Now;
            cmbStatus.SelectedIndex = 0;
            txtFee.Clear();
        }
    }
}