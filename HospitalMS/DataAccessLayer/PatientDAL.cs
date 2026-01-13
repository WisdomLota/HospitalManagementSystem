using System;
using System.Collections.Generic;
using System.Data.SQLite;
using HospitalMS.Models;

namespace HospitalMS.DataAccessLayer
{
    public class PatientDAL
    {
        public bool AddPatient(Patient patient)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Patients (Name, Age, Gender, Contact, Address) VALUES (@Name, @Age, @Gender, @Contact, @Address)";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", patient.Name);
                        command.Parameters.AddWithValue("@Age", patient.Age);
                        command.Parameters.AddWithValue("@Gender", patient.Gender);
                        command.Parameters.AddWithValue("@Contact", patient.Contact);
                        command.Parameters.AddWithValue("@Address", patient.Address);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch { return false; }
        }

        public List<Patient> GetAllPatients()
        {
            List<Patient> patients = new List<Patient>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Patients";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        patients.Add(new Patient
                        {
                            PatientID = Convert.ToInt32(reader["PatientID"]),
                            Name = reader["Name"].ToString() ?? string.Empty,
                            Age = Convert.ToInt32(reader["Age"]),
                            Gender = reader["Gender"].ToString() ?? string.Empty,
                            Contact = reader["Contact"].ToString() ?? string.Empty,
                            Address = reader["Address"].ToString() ?? string.Empty
                        });
                    }
                }
            }
            return patients;
        }

        public bool UpdatePatient(Patient patient)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Patients SET Name=@Name, Age=@Age, Gender=@Gender, Contact=@Contact, Address=@Address WHERE PatientID=@PatientID";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PatientID", patient.PatientID);
                        command.Parameters.AddWithValue("@Name", patient.Name);
                        command.Parameters.AddWithValue("@Age", patient.Age);
                        command.Parameters.AddWithValue("@Gender", patient.Gender);
                        command.Parameters.AddWithValue("@Contact", patient.Contact);
                        command.Parameters.AddWithValue("@Address", patient.Address);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch { return false; }
        }

        public bool DeletePatient(int patientID)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Patients WHERE PatientID=@PatientID";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PatientID", patientID);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch { return false; }
        }
    }
}