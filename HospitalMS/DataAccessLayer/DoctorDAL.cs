using System;
using System.Collections.Generic;
using System.Data.SQLite;
using HospitalMS.Models;

namespace HospitalMS.DataAccessLayer
{
    public class DoctorDAL
    {
        public bool AddDoctor(Doctor doctor)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Doctors (Name, Specialization, Contact, Schedule) VALUES (@Name, @Specialization, @Contact, @Schedule)";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", doctor.Name);
                        command.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                        command.Parameters.AddWithValue("@Contact", doctor.Contact);
                        command.Parameters.AddWithValue("@Schedule", doctor.Schedule);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch { return false; }
        }

        public List<Doctor> GetAllDoctors()
        {
            List<Doctor> doctors = new List<Doctor>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Doctors";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        doctors.Add(new Doctor
                        {
                            DoctorID = Convert.ToInt32(reader["DoctorID"]),
                            Name = reader["Name"].ToString() ?? string.Empty,
                            Specialization = reader["Specialization"].ToString() ?? string.Empty,
                            Contact = reader["Contact"].ToString() ?? string.Empty,
                            Schedule = reader["Schedule"].ToString() ?? string.Empty
                        });
                    }
                }
            }
            return doctors;
        }

        public bool UpdateDoctor(Doctor doctor)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Doctors SET Name=@Name, Specialization=@Specialization, Contact=@Contact, Schedule=@Schedule WHERE DoctorID=@DoctorID";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DoctorID", doctor.DoctorID);
                        command.Parameters.AddWithValue("@Name", doctor.Name);
                        command.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                        command.Parameters.AddWithValue("@Contact", doctor.Contact);
                        command.Parameters.AddWithValue("@Schedule", doctor.Schedule);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch { return false; }
        }

        public bool DeleteDoctor(int doctorID)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Doctors WHERE DoctorID=@DoctorID";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DoctorID", doctorID);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch { return false; }
        }
    }
}