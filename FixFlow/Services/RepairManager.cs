#nullable enable
using System;
using System.Collections.Generic;

namespace FixFlow
{
    public static class RepairManager
    {
        public static readonly string[] AllStatuses =
        {
            "Received", "Diagnosing", "In Progress", "Waiting for Parts", "Completed", "Released"
        };

        private static readonly Dictionary<string, string[]> Allowed = new Dictionary<string, string[]>
        {
            { "Received",          new[] { "Diagnosing", "In Progress" } },
            { "Diagnosing",        new[] { "In Progress", "Waiting for Parts", "Completed" } },
            { "In Progress",       new[] { "Waiting for Parts", "Completed" } },
            { "Waiting for Parts", new[] { "In Progress", "Completed" } },
            { "Completed",         new[] { "Released" } },
            { "Released",          new string[0] }
        };

        public static bool CanChangeStatus(string current, string next)
        {
            string[]? list;
            if (current == null || next == null) return false;
            if (!Allowed.TryGetValue(current, out list)) return false;
            return Array.IndexOf(list, next) >= 0;
        }

        public static List<string> GetAllowedNextStatuses(string current)
        {
            string[]? list;
            if (current != null && Allowed.TryGetValue(current, out list))
                return new List<string>(list);
            return new List<string>();
        }

        public static bool CanRelease(string status, decimal balance)
        {
            return status == "Completed" && balance == 0m;
        }
    }
}