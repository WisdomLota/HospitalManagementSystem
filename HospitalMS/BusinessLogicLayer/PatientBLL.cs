using System.Collections.Generic;
using HospitalMS.DataAccessLayer;
using HospitalMS.Models;

namespace HospitalMS.BusinessLogicLayer
{
    public class PatientBLL
    {
        private PatientDAL patientDAL = new PatientDAL();

        public bool AddPatient(Patient patient)
        {
            if (string.IsNullOrWhiteSpace(patient.Name))
                return false;
            return patientDAL.AddPatient(patient);
        }

        public List<Patient> GetAllPatients()
        {
            return patientDAL.GetAllPatients();
        }

        public bool UpdatePatient(Patient patient)
        {
            if (string.IsNullOrWhiteSpace(patient.Name))
                return false;
            return patientDAL.UpdatePatient(patient);
        }

        public bool DeletePatient(int patientID)
        {
            return patientDAL.DeletePatient(patientID);
        }
    }
}