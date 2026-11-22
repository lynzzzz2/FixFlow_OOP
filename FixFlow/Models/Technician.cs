namespace FixFlow
{
    public class Technician
    {
        public int TechnicianID { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }
        public string? Phone { get; set; }

        public Technician(string fullName, string specialization, string? phone = null)
        {
            FullName = fullName;
            Specialization = specialization;
            Phone = phone;
        }

        public override string ToString() => FullName;
    }
}
