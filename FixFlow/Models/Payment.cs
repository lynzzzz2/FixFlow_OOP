using System;

namespace FixFlow
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int RepairID { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }

        public Payment(int repairId, decimal amountPaid, DateTime paymentDate, string paymentMethod)
        {
            if (repairId <= 0) throw new ArgumentException("Please select a repair job first.");
            if (amountPaid <= 0) throw new ArgumentException("Payment must be greater than zero.");
            if (string.IsNullOrWhiteSpace(paymentMethod)) throw new ArgumentException("Payment method is required.");
            RepairID = repairId;
            AmountPaid = amountPaid;
            PaymentDate = paymentDate.Date;
            PaymentMethod = paymentMethod;
        }
    }
}
