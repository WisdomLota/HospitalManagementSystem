using System.Collections.Generic;
using HospitalMS.DataAccessLayer;
using HospitalMS.Models;

namespace HospitalMS.BusinessLogicLayer
{
    public class AppointmentBLL
    {
        private AppointmentDAL appointmentDAL = new AppointmentDAL();

        public bool AddAppointment(Appointment appointment)
        {
            if (appointment.PatientID <= 0 || appointment.DoctorID <= 0)
                return false;
            return appointmentDAL.AddAppointment(appointment);
        }

        public List<Appointment> GetAllAppointments()
        {
            return appointmentDAL.GetAllAppointments();
        }

        public bool UpdateAppointmentStatus(int appointmentID, string status)
        {
            return appointmentDAL.UpdateAppointmentStatus(appointmentID, status);
        }

        public decimal CalculateTotalBilling(List<Appointment> appointments)
        {
            decimal total = 0;
            foreach (var apt in appointments)
            {
                if (apt.Status == "Completed")
                    total += apt.Fee;
            }
            return total;
        }
    }
}