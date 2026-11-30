using System;

namespace FixFlow
{
    public class RepairJob
    {
        private int _repairID;
        private int _deviceID;
        private int _technicianID;
        private DateTime _dateReceived;
        private string _problemDescription = "";
        private string _status = "Received";

        public int RepairID
        {
            get => _repairID;
            set => _repairID = value >= 0
                ? value
                : throw new ArgumentException("Repair ID cannot be negative.");
        }

        public int DeviceID
        {
            get => _deviceID;
            set => _deviceID = value > 0
                ? value
                : throw new ArgumentException("A device must be selected.");
        }

        public int TechnicianID
        {
            get => _technicianID;
            set => _technicianID = value > 0
                ? value
                : throw new ArgumentException("A technician must be selected.");
        }

        public DateTime DateReceived
        {
            get => _dateReceived;
            set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentException("Date received cannot be in the future.");
                _dateReceived = value.Date;
            }
        }

        public string ProblemDescription
        {
            get => _problemDescription;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Problem description is required.");
                _problemDescription = value.Trim();
            }
        }

        public string Status => _status;

        public RepairJob(int deviceId, int technicianId, DateTime dateReceived, string problemDescription)
        {
            DeviceID = deviceId;
            TechnicianID = technicianId;
            DateReceived = dateReceived;
            ProblemDescription = problemDescription;
        }

        public void UpdateStatus(string newStatus)
        {
            if (!RepairStatusService.CanChangeStatus(_status, newStatus))
            {
                throw new ArgumentException(
                    $"A job that is '{_status}' cannot be changed to '{newStatus}'.",
                    nameof(newStatus));
            }

            _status = newStatus;
        }

        // The repository uses this only when materializing a status already stored in the database.
        internal void LoadPersistedStatus(string status)
        {
            if (!Array.Exists(RepairStatusService.AllStatuses, item => item == status))
                throw new ArgumentException("The stored repair status is invalid.", nameof(status));
            _status = status;
        }

        // Used by the repository to restore the status saved in the database
        public void LoadPersistedStatus(string status)
        {
            Status = status;
        }

        // Used by the repository to restore the status saved in the database
        public void LoadPersistedStatus(string status)
        {
            Status = status;
        }
    }
}