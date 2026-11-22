using System;
using System.Linq;

namespace FixFlow
{
    public class Customer
    {
        public int CustomerID { get; set; }
        private string _fullName = "";
        private string _phone = "";

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name is required.");
                _fullName = value.Trim();
            }
        }

        // Digits, spaces, + and - only; 7 to 15 digits
        public string Phone
        {
            get => _phone;
            set
            {
                string v = (value ?? "").Trim();
                int digits = v.Count(char.IsDigit);
                bool allowed = v.All(c => char.IsDigit(c) || c == ' ' || c == '+' || c == '-');
                if (!allowed || digits < 7 || digits > 15)
                    throw new ArgumentException("Please enter a valid phone number.");
                _phone = v;
            }
        }

        public string? Email { get; set; }
        public string? Address { get; set; }

        public Customer(string fullName, string phone, string? email = null, string? address = null)
        {
            FullName = fullName;
            Phone = phone;
            Email = email;
            Address = address;
        }

        public override string ToString() => FullName;
    }
}