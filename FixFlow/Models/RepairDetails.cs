#nullable enable
using System;

namespace FixFlow
{
    public class RepairDetails
    {
        private decimal _laborCost;
        private decimal _partsCost;

        public int DetailID { get; set; }
        public int RepairID { get; set; }
        public string? Diagnosis { get; set; }
        public string? RepairNotes { get; set; }

        public decimal LaborCost
        {
            get => _laborCost;
            set
            {
                if (value < 0) throw new ArgumentException("Negative values are not allowed.");
                _laborCost = value;
            }
        }

        public decimal PartsCost
        {
            get => _partsCost;
            set
            {
                if (value < 0) throw new ArgumentException("Negative values are not allowed.");
                _partsCost = value;
            }
        }

        public decimal CalculateTotal()
        {
            return LaborCost + PartsCost;
        }
    }
}