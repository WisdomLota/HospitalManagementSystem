using System.Collections.Generic;
using HospitalMS.DataAccessLayer;
using HospitalMS.Models;

namespace HospitalMS.BusinessLogicLayer
{
    public class DoctorBLL
    {
        private DoctorDAL doctorDAL = new DoctorDAL();

        public bool AddDoctor(Doctor doctor)
        {
            if (string.IsNullOrWhiteSpace(doctor.Name))
                return false;
            return doctorDAL.AddDoctor(doctor);
        }

        public List<Doctor> GetAllDoctors()
        {
            return doctorDAL.GetAllDoctors();
        }

        public bool UpdateDoctor(Doctor doctor)
        {
            if (string.IsNullOrWhiteSpace(doctor.Name))
                return false;
            return doctorDAL.UpdateDoctor(doctor);
        }

        public bool DeleteDoctor(int doctorID)
        {
            return doctorDAL.DeleteDoctor(doctorID);
        }
    }
}