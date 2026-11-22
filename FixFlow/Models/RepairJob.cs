#nullable enable
using System;

namespace FixFlow
{
    public class RepairJob
    {
        private string _status = "Received";

        public int RepairID { get; set; }
        public int DeviceID { get; set; }
        public int TechnicianID { get; set; }
        public DateTime DateReceived { get; set; }
        public string ProblemDescription { get; set; }

        // Can only be changed through UpdateStatus()
        public string Status
        {
            get => _status;
            private set => _status = value;
        }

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

        public void UpdateStatus(string newStatus)
        {
            if (Status == "Released")
                throw new InvalidOperationException("This repair job is already released.");
            if (!RepairManager.CanChangeStatus(Status, newStatus))
                throw new InvalidOperationException("This status change is not allowed.");
            Status = newStatus;
        }

        // For repositories: rebuild a job that is already saved (any status)
        public static RepairJob FromDatabase(int repairId, int deviceId, int technicianId,
                                             DateTime dateReceived, string problem, string status)
        {
            var job = new RepairJob(deviceId, technicianId, dateReceived, problem);
            job.RepairID = repairId;
            job.Status = status;
            return job;
        }
    }
}