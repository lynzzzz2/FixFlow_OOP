using System;
using System.Collections.Generic;

namespace FixFlow
{
    /// <summary>Defines and validates the allowed repair-job status workflow.</summary>
    public static class RepairStatusService
    {
        private static readonly string[] StatusValues =
        {
            "Received",
            "Diagnosing",
            "In Progress",
            "Waiting for Parts",
            "Completed",
            "Released"
        };

        // A read-only view prevents callers from changing the application's status list.
        public static IReadOnlyList<string> AllStatuses { get; } = Array.AsReadOnly(StatusValues);

        private static readonly Dictionary<string, string[]> Allowed = new(StringComparer.Ordinal)
        {
            ["Received"] = new[] { "Diagnosing", "In Progress" },
            ["Diagnosing"] = new[] { "In Progress", "Waiting for Parts", "Completed" },
            ["In Progress"] = new[] { "Waiting for Parts", "Completed" },
            ["Waiting for Parts"] = new[] { "In Progress", "Completed" },
            ["Completed"] = new[] { "Released" },
            ["Released"] = Array.Empty<string>()
        };

        /// <summary>Returns true only when the exact transition is part of the workflow.</summary>
        public static bool CanChangeStatus(string? currentStatus, string? newStatus)
        {
            if (string.IsNullOrWhiteSpace(currentStatus) || string.IsNullOrWhiteSpace(newStatus))
                return false;

            currentStatus = currentStatus.Trim();
            newStatus = newStatus.Trim();

            return Allowed.TryGetValue(currentStatus, out string[]? nextStatuses) &&
                   Array.Exists(nextStatuses, status =>
                       string.Equals(status, newStatus, StringComparison.Ordinal));
        }

        /// <summary>
        /// Statuses a user may pick for a job: its current status plus the allowed next ones.
        /// "Released" is excluded because release needs a zero balance and is done on the Payments page.
        /// </summary>
        public static IReadOnlyList<string> GetSelectableStatuses(string? currentStatus)
        {
            var list = new List<string>();
            if (string.IsNullOrWhiteSpace(currentStatus)) return list;

            currentStatus = currentStatus.Trim();
            list.Add(currentStatus);

            if (Allowed.TryGetValue(currentStatus, out string[]? next))
                foreach (string status in next)
                    if (status != "Released") list.Add(status);

            return list;
        }

        /// <summary>
        /// Enforces the release rule: a job must be Completed and have exactly
        /// zero remaining balance. Negative balances are treated as invalid data.
        /// </summary>
        public static void EnsureCanRelease(string? status, decimal remainingBalance)
        {
            if (!string.Equals(status?.Trim(), "Completed", StringComparison.Ordinal))
                throw new InvalidOperationException("Only completed jobs can be released.");

            if (remainingBalance < 0m)
                throw new InvalidOperationException("Cannot release: the bill has an invalid negative balance.");

            if (remainingBalance > 0m)
                throw new InvalidOperationException("Cannot release: there is a remaining balance.");
        }
    }
}
