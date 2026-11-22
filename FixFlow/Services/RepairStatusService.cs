using System;
using System.Collections.Generic;

namespace FixFlow
{
    public static class RepairStatusService
    {
        public static readonly string[] AllStatuses =
        {
            "Received", "Diagnosing", "In Progress", "Waiting for Parts", "Completed", "Released"
        };

        private static readonly Dictionary<string, string[]> Allowed = new()
        {
            ["Received"] = new[] { "Diagnosing", "In Progress" },
            ["Diagnosing"] = new[] { "In Progress", "Waiting for Parts", "Completed" },
            ["In Progress"] = new[] { "Waiting for Parts", "Completed" },
            ["Waiting for Parts"] = new[] { "In Progress", "Completed" },
            ["Completed"] = new[] { "Released" },
            ["Released"] = Array.Empty<string>()
        };

        public static bool CanChangeStatus(string currentStatus, string newStatus)
        {
            return Allowed.TryGetValue(currentStatus, out var next) &&
                   Array.Exists(next, s => s == newStatus);
        }

        public static void EnsureCanRelease(string status, decimal remainingBalance)
        {
            if (status != "Completed") throw new InvalidOperationException("Only completed jobs can be released.");
            if (remainingBalance != 0m) throw new InvalidOperationException("Cannot release: there is a remaining balance.");
        }
    }
}
