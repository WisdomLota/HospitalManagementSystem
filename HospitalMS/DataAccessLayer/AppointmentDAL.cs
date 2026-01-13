using System;
using System.Collections.Generic;
using System.Data.SQLite;
using HospitalMS.Models;

namespace HospitalMS.DataAccessLayer
{
    public class AppointmentDAL
    {
        public bool AddAppointment(Appointment appointment)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Status, Fee) VALUES (@PatientID, @DoctorID, @AppointmentDate, @Status, @Fee)";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PatientID", appointment.PatientID);
                        command.Parameters.AddWithValue("@DoctorID", appointment.DoctorID);
                        command.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate.ToString("yyyy-MM-dd HH:mm"));
                        command.Parameters.AddWithValue("@Status", appointment.Status);
                        command.Parameters.AddWithValue("@Fee", appointment.Fee);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch { return false; }
        }

        public List<Appointment> GetAllAppointments()
        {
            List<Appointment> appointments = new List<Appointment>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Appointments";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        appointments.Add(new Appointment
                        {
                            AppointmentID = Convert.ToInt32(reader["AppointmentID"]),
                            PatientID = Convert.ToInt32(reader["PatientID"]),
                            DoctorID = Convert.ToInt32(reader["DoctorID"]),
                            AppointmentDate = DateTime.Parse(reader["AppointmentDate"].ToString() ?? string.Empty),
                            Status = reader["Status"].ToString() ?? string.Empty,
                            Fee = Convert.ToDecimal(reader["Fee"])
                        });
                    }
                }
            }
            return appointments;
        }

        public bool UpdateAppointmentStatus(int appointmentID, string status)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Appointments SET Status=@Status WHERE AppointmentID=@AppointmentID";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AppointmentID", appointmentID);
                        command.Parameters.AddWithValue("@Status", status);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch { return false; }
        }
    }
}