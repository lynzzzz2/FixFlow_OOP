using System;

namespace FixFlow
{
    public class Customer
    {
        private int _customerID;
        private string _fullName = "";
        private string _phone = "";
        private string? _email;
        private string? _address;

        public int CustomerID
        {
            get => _customerID;
            set => _customerID = value >= 0
                ? value
                : throw new ArgumentException("Customer ID cannot be negative.", nameof(value));
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name is required.", nameof(value));
                _fullName = value.Trim();
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (value is null)
                    throw new ArgumentException("Phone number is required.", nameof(value));

                string v = value.Trim();
                int digits = 0;
                foreach (char character in v)
                {
                    if (character >= '0' && character <= '9') digits++;
                    else if (character != ' ' && character != '+' && character != '-')
                        throw new ArgumentException("Phone number may contain only digits, spaces, +, and -.");
                }

                if (digits < 7 || digits > 15)
                    throw new ArgumentException("Phone number must contain 7 to 15 digits.");
                _phone = v;
            }
        }

        public string? Email
        {
            get => _email;
            set => _email = TrimOrNull(value);
        }

        public string? Address
        {
            get => _address;
            set => _address = TrimOrNull(value);
        }

        public Customer(string fullName, string phone, string? email = null, string? address = null)
        {
            FullName = fullName;
            Phone = phone;
            Email = email;
            Address = address;
        }

        private static string? TrimOrNull(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
