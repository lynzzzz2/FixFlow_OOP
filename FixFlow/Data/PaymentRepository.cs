using System;
using System.Collections.Generic;
using System.Data;

namespace FixFlow
{
    // All SQL for the Payments table. AmountPaid is stored as INTEGER cents.
    public class PaymentRepository
    {
        // Saves a payment. Rejects it if the job has no bill yet or if the
        // payment is larger than the remaining balance.
        public int Add(Payment payment)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var transaction = connection.BeginTransaction();

            var (total, paid) = DatabaseHelper.GetBillCents(connection, payment.RepairID, transaction);
            long amount = BillingService.ToCents(payment.AmountPaid);

            if (total == 0)
                throw new InvalidOperationException(
                    "This repair job has no bill yet. Enter the labor and parts cost first.");

            if (paid + amount > total)
                throw new InvalidOperationException(
                    $"Payment is too high. Remaining balance is {BillingService.FromCents(total - paid):N2}.");

            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"INSERT INTO Payments (RepairID, AmountPaid, PaymentDate, PaymentMethod)
                                    VALUES (@repair, @amount, @date, @method);
                                    SELECT SCOPE_IDENTITY();";
            command.Parameters.AddWithValue("@repair", payment.RepairID);
            command.Parameters.AddWithValue("@amount", amount);
            command.Parameters.AddWithValue("@date", DatabaseHelper.ToDbDate(payment.PaymentDate));
            command.Parameters.AddWithValue("@method", payment.PaymentMethod);
            payment.PaymentID = Convert.ToInt32(command.ExecuteScalar());

            transaction.Commit();
            return payment.PaymentID;
        }

        public List<Payment> GetByRepair(int repairId)
        {
            var items = new List<Payment>();
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT PaymentID, RepairID, AmountPaid, PaymentDate, PaymentMethod
                                    FROM Payments WHERE RepairID = @id
                                    ORDER BY PaymentDate, PaymentID;";
            command.Parameters.AddWithValue("@id", repairId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var payment = new Payment(
                    reader.GetInt32(1),
                    BillingService.FromCents(reader.GetInt64(2)),
                    reader.GetDateTime(3),
                    reader.GetString(4));
                payment.PaymentID = reader.GetInt32(0);
                items.Add(payment);
            }
            return items;
        }

        public decimal GetTotalPaid(int repairId)
        {
            using var connection = DatabaseHelper.GetConnection();
            var (_, paid) = DatabaseHelper.GetBillCents(connection, repairId);
            return BillingService.FromCents(paid);
        }

        // Total bill, total paid, and remaining balance of one job (for the payment screen).
        public (decimal Total, decimal Paid, decimal Balance) GetBillSummary(int repairId)
        {
            using var connection = DatabaseHelper.GetConnection();
            var (total, paid) = DatabaseHelper.GetBillCents(connection, repairId);
            decimal t = BillingService.FromCents(total);
            decimal p = BillingService.FromCents(paid);
            return (t, p, BillingService.CalculateBalance(t, p));
        }

        // Ready-to-bind table of all payments with customer and device info.
        public DataTable GetTable(string? keyword = null)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT p.PaymentID, p.RepairID,
                       c.FullName AS Customer,
                       dv.Brand + ' ' + dv.Model AS Device,
                       ROUND(p.AmountPaid / 100.0, 2) AS Amount,
                       CONVERT(varchar(10), p.PaymentDate, 23) AS [Date],
                       p.PaymentMethod AS [Method]
                FROM Payments p
                JOIN RepairJobs r ON r.RepairID = p.RepairID
                JOIN Devices dv   ON dv.DeviceID = r.DeviceID
                JOIN Customers c  ON c.CustomerID = dv.CustomerID
                WHERE c.FullName LIKE @kw OR dv.Brand LIKE @kw OR dv.Model LIKE @kw
                   OR p.PaymentMethod LIKE @kw OR CAST(p.RepairID AS NVARCHAR(20)) LIKE @kw
                ORDER BY p.PaymentID DESC;";
            command.Parameters.AddWithValue("@kw", DatabaseHelper.Like(keyword));

            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }
    }
}
