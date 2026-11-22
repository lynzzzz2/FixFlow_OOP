using System;

namespace FixFlow
{
    public static class BillingService
    {
        public static decimal CalculateTotal(decimal laborCost, decimal partsCost)
        {
            if (laborCost < 0 || partsCost < 0) throw new ArgumentException("Negative values are not allowed.");
            return laborCost + partsCost;
        }

        public static decimal CalculateBalance(decimal totalCost, decimal totalPaid)
        {
            return totalCost - totalPaid;
        }

        public static string GetPaymentStatus(decimal totalCost, decimal totalPaid)
        {
            if (totalCost == 0) return "No Bill Yet";
            if (totalPaid == 0) return "Unpaid";
            if (totalPaid < totalCost) return "Partial";
            return "Paid";
        }

        public static long ToCents(decimal amount) => decimal.ToInt64(decimal.Round(amount * 100m, 0));
        public static decimal FromCents(long cents) => cents / 100m;
    }
}
