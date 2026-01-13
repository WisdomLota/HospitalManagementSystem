using System;
using System.Windows.Forms;
using HospitalMS.BusinessLogicLayer;

namespace HospitalMS.Forms
{
    public partial class BillingForm : Form
    {
        private AppointmentBLL appointmentBLL = new AppointmentBLL();

        public BillingForm()
        {
            InitializeComponent();
            LoadBilling();
        }

        private void LoadBilling()
        {
            var appointments = appointmentBLL.GetAllAppointments();
            dgvBilling.DataSource = appointments;

            decimal total = appointmentBLL.CalculateTotalBilling(appointments);
            lblTotal.Text = "Total Revenue: $" + total.ToString("0.00");
        }
    }
}
