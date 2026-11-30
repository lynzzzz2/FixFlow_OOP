using System;

namespace FixFlow
{
    public class RepairDetails
    {
        private int _detailID;
        private int _repairID;
        private string? _diagnosis;
        private string? _repairNotes;
        private decimal _laborCost;
        private decimal _partsCost;

        public int DetailID
        {
            get => _detailID;
            set => _detailID = value >= 0
                ? value
                : throw new ArgumentException("Detail ID cannot be negative.");
        }

        public int RepairID
        {
            get => _repairID;
            set => _repairID = value >= 0
                ? value
                : throw new ArgumentException("Repair ID cannot be negative.");
        }

        public string? Diagnosis
        {
            get => _diagnosis;
            set => _diagnosis = TrimOrNull(value);
        }

        public string? RepairNotes
        {
            get => _repairNotes;
            set => _repairNotes = TrimOrNull(value);
        }

        public decimal LaborCost
        {
            get => _laborCost;
            set => _laborCost = value >= 0m
                ? value
                : throw new ArgumentException("Labor cost cannot be negative.");
        }

        public decimal PartsCost
        {
            get => _partsCost;
            set => _partsCost = value >= 0m
                ? value
                : throw new ArgumentException("Parts cost cannot be negative.");
        }

        public decimal CalculateTotal() => LaborCost + PartsCost;

        // Retained for compatibility with any existing callers of the previous model API.
        public decimal TotalCost => CalculateTotal();

        private static string? TrimOrNull(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
