namespace FixFlow
{
    public class RepairDetails
    {
        public int DetailID { get; set; }
        public int RepairID { get; set; }
        public string? Diagnosis { get; set; }
        public string? RepairNotes { get; set; }
        public decimal LaborCost { get; set; }
        public decimal PartsCost { get; set; }

        public decimal TotalCost => LaborCost + PartsCost;
    }
}
