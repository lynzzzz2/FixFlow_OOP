using System;

namespace FixFlow
{
    public class RepairJob
    {
        public int RepairID { get; set; }
        public int DeviceID { get; set; }
        public int TechnicianID { get; set; }
        public DateTime DateReceived { get; set; }
        public string ProblemDescription { get; set; }
        public string Status { get; set; }

        public RepairJob(int deviceId, int technicianId, DateTime dateReceived, string problemDescription)
        {
            if (deviceId <= 0) throw new ArgumentException("A device must be selected.");
            if (technicianId <= 0) throw new ArgumentException("Please select a technician.");
            if (dateReceived.Date > DateTime.Today) throw new ArgumentException("Date received cannot be in the future.");
            if (string.IsNullOrWhiteSpace(problemDescription)) throw new ArgumentException("Problem description is required.");

            DeviceID = deviceId;
            TechnicianID = technicianId;
            DateReceived = dateReceived.Date;
            ProblemDescription = problemDescription.Trim();
            Status = "Received";
        }

        // Used by the repository to restore the status saved in the database
        public void LoadPersistedStatus(string status)
        {
            Status = status;
        }
    }
}
