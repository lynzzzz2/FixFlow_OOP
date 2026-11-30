using System;

namespace FixFlow
{
    public class Payment
    {
        private int _paymentID;
        private int _repairID;
        private decimal _amountPaid;
        private DateTime _paymentDate;
        private string _paymentMethod = "";

        public int PaymentID
        {
            get => _paymentID;
            set => _paymentID = value >= 0
                ? value
                : throw new ArgumentException("Payment ID cannot be negative.");
        }

        public int RepairID
        {
            get => _repairID;
            set => _repairID = value > 0
                ? value
                : throw new ArgumentException("A repair job must be selected.");
        }

        public decimal AmountPaid
        {
            get => _amountPaid;
            set => _amountPaid = value > 0m
                ? value
                : throw new ArgumentException("Payment must be greater than zero.");
        }

        public DateTime PaymentDate
        {
            get => _paymentDate;
            set => _paymentDate = value;
        }

        public string PaymentMethod
        {
            get => _paymentMethod;
            set => _paymentMethod = NormalizePaymentMethod(value);
        }

        public Payment(int repairId, decimal amountPaid, DateTime paymentDate, string paymentMethod)
        {
            RepairID = repairId;
            AmountPaid = amountPaid;
            PaymentDate = paymentDate.Date;
            PaymentMethod = paymentMethod;
        }

        private static string NormalizePaymentMethod(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Payment method is required.");

            return value.Trim().ToLowerInvariant() switch
            {
                "cash" => "Cash",
                "gcash" => "GCash",
                "card" => "Card",
                "bank transfer" => "Bank Transfer",
                _ => throw new ArgumentException(
                    "Payment method must be Cash, GCash, Card, or Bank Transfer.")
            };
        }
    }
}
