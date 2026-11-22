#nullable enable
using System;

namespace FixFlow
{
    public class Payment
    {
        public static readonly string[] Methods = { "Cash", "GCash", "Card", "Bank Transfer" };

        private decimal _amountPaid;
        private string _paymentMethod = "";

        public int PaymentID { get; set; }
        public int RepairID { get; set; }
        public DateTime PaymentDate { get; set; }

        public decimal AmountPaid
        {
            get => _amountPaid;
            set
            {
                if (value <= 0) throw new ArgumentException("Payment must be greater than zero.");
                _amountPaid = value;
            }
        }

        public string PaymentMethod
        {
            get => _paymentMethod;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Payment method is required.");
                _paymentMethod = value;
            }
        }

        public Payment(int repairId, decimal amountPaid, DateTime paymentDate, string paymentMethod)
        {
            if (repairId <= 0) throw new ArgumentException("Please select a repair job first.");
            RepairID = repairId;
            AmountPaid = amountPaid;
            PaymentDate = paymentDate.Date;
            PaymentMethod = paymentMethod;
        }
    }
}