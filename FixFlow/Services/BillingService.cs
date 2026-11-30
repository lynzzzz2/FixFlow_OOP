using System;

namespace FixFlow
{
    /// <summary>
    /// Contains the application's money calculations and currency conversions.
    /// Database access belongs in the repository layer, not in this class.
    /// </summary>
    public static class BillingService
    {
        /// <summary>Returns labor plus parts cost. Zero is allowed; negative costs are not.</summary>
        public static decimal CalculateTotal(decimal laborCost, decimal partsCost)
        {
            ValidateNonNegativeMoney(laborCost, nameof(laborCost));
            ValidateNonNegativeMoney(partsCost, nameof(partsCost));

            try
            {
                return checked(laborCost + partsCost);
            }
            catch (OverflowException)
            {
                throw new ArgumentOutOfRangeException(nameof(laborCost), "The total cost is too large.");
            }
        }

        /// <summary>
        /// Returns the unpaid amount. Throws if the supplied figures are invalid
        /// or if the recorded payments exceed the bill.
        /// </summary>
        public static decimal CalculateBalance(decimal totalCost, decimal totalPaid)
        {
            ValidateNonNegativeMoney(totalCost, nameof(totalCost));
            ValidateNonNegativeMoney(totalPaid, nameof(totalPaid));

            if (totalPaid > totalCost)
            {
                throw new InvalidOperationException(
                    "The recorded payments exceed the total bill. Please review the bill and payment records.");
            }

            return totalCost - totalPaid;
        }

        /// <summary>Returns No Bill Yet, Unpaid, Partial, or Paid.</summary>
        public static string GetPaymentStatus(decimal totalCost, decimal totalPaid)
        {
            decimal balance = CalculateBalance(totalCost, totalPaid);

            if (totalCost == 0m)
                return "No Bill Yet";

            if (totalPaid == 0m)
                return "Unpaid";

            return balance == 0m ? "Paid" : "Partial";
        }

        /// <summary>
        /// Converts a peso amount to integer cents. Values are rounded to the
        /// nearest cent using MidpointRounding.AwayFromZero.
        /// </summary>
        public static long ToCents(decimal amount)
        {
            ValidateNonNegativeMoney(amount, nameof(amount));

            try
            {
                decimal roundedCents = decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);
                return checked(decimal.ToInt64(roundedCents));
            }
            catch (OverflowException)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount is too large to store as cents.");
            }
        }

        /// <summary>Converts a non-negative integer-cent amount to pesos.</summary>
        public static decimal FromCents(long cents)
        {
            if (cents < 0)
                throw new ArgumentOutOfRangeException(nameof(cents), "A money amount cannot be negative.");

            return cents / 100m;
        }

        private static void ValidateNonNegativeMoney(decimal amount, string parameterName)
        {
            if (amount < 0m)
                throw new ArgumentOutOfRangeException(parameterName, "A money amount cannot be negative.");
        }
    }
}
