namespace HospitalMS.Models
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Schedule { get; set; } = string.Empty;
    }
}