using System.Data.SQLite;
using System.IO;

namespace HospitalMS.DataAccessLayer
{
    public class DatabaseHelper
    {
        private static string connectionString = "Data Source=hospital.db;Version=3;";

        public static void InitializeDatabase()
        {
            if (!File.Exists("hospital.db"))
            {
                SQLiteConnection.CreateFile("hospital.db");
            }

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string createPatients = @"CREATE TABLE IF NOT EXISTS Patients (
                    PatientID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Age INTEGER,
                    Gender TEXT,
                    Contact TEXT,
                    Address TEXT
                )";

                string createDoctors = @"CREATE TABLE IF NOT EXISTS Doctors (
                    DoctorID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Specialization TEXT,
                    Contact TEXT,
                    Schedule TEXT
                )";

                string createAppointments = @"CREATE TABLE IF NOT EXISTS Appointments (
                    AppointmentID INTEGER PRIMARY KEY AUTOINCREMENT,
                    PatientID INTEGER,
                    DoctorID INTEGER,
                    AppointmentDate TEXT,
                    Status TEXT,
                    Fee DECIMAL,
                    FOREIGN KEY(PatientID) REFERENCES Patients(PatientID),
                    FOREIGN KEY(DoctorID) REFERENCES Doctors(DoctorID)
                )";

                ExecuteNonQuery(createPatients, connection);
                ExecuteNonQuery(createDoctors, connection);
                ExecuteNonQuery(createAppointments, connection);
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        private static void ExecuteNonQuery(string query, SQLiteConnection connection)
        {
            using (var command = new SQLiteCommand(query, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}