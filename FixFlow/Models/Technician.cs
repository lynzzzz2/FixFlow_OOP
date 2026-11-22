#nullable enable
using System;

namespace FixFlow
{
    public class Technician
    {
        private string _fullName = "";
        private string _specialization = "";

        public int TechnicianID { get; set; }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Full name is required.");
                _fullName = value.Trim();
            }
        }

        public string Specialization
        {
            get => _specialization;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Specialization is required.");
                _specialization = value.Trim();
            }
        }

        public string? Phone { get; set; }

        public Technician(string fullName, string specialization, string? phone = null)
        {
            FullName = fullName;
            Specialization = specialization;
            Phone = phone;
        }

        public override string ToString() { return FullName; }
    }
}