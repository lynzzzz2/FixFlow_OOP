namespace FixFlow
{
    public class Technician
    {
        private int _technicianID;
        private string _fullName = "";
        private string _specialization = "";
        private string? _phone;

        public int TechnicianID
        {
            get => _technicianID;
            set => _technicianID = value >= 0
                ? value
                : throw new System.ArgumentException("Technician ID cannot be negative.");
        }

        public string FullName
        {
            get => _fullName;
            set => _fullName = RequiredText(value, nameof(FullName));
        }

        public string Specialization
        {
            get => _specialization;
            set => _specialization = RequiredText(value, nameof(Specialization));
        }

        public string? Phone
        {
            get => _phone;
            set => _phone = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        public Technician(string fullName, string specialization, string? phone = null)
        {
            FullName = fullName;
            Specialization = specialization;
            Phone = phone;
        }

        public override string ToString() => FullName;

        private static string RequiredText(string? value, string propertyName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new System.ArgumentException($"{propertyName} is required.", propertyName);
            return value.Trim();
        }
    }
}
