#nullable enable
using System;

namespace FixFlow
{
    public abstract class Device
    {
        private int _customerId;
        private string _brand = "";
        private string _model = "";

        public int DeviceID { get; set; }

        public int CustomerID
        {
            get => _customerId;
            set
            {
                if (value <= 0) throw new ArgumentException("A customer must be selected.");
                _customerId = value;
            }
        }

        public string Brand
        {
            get => _brand;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Brand is required.");
                _brand = value.Trim();
            }
        }

        public string Model
        {
            get => _model;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Model is required.");
                _model = value.Trim();
            }
        }

        public string? SerialNumber { get; set; }
        public string? ConditionNote { get; set; }

        protected Device(int customerId, string brand, string model, string? serialNumber, string? conditionNote)
        {
            CustomerID = customerId;
            Brand = brand;
            Model = model;
            SerialNumber = serialNumber?.Trim();
            ConditionNote = conditionNote?.Trim();
        }

        public abstract string GetDeviceType();

        public virtual string GetDeviceSummary()
        {
            return GetDeviceType() + " - " + Brand + " " + Model;
        }

        protected string ConditionOrNA()
        {
            return string.IsNullOrWhiteSpace(ConditionNote) ? "N/A" : ConditionNote!;
        }

        // Builds the right subclass from the text "Laptop" or "Desktop"
        public static Device Create(string deviceType, int customerId, string brand, string model,
                                    string? serialNumber, string? conditionNote)
        {
            if (deviceType == "Laptop") return new Laptop(customerId, brand, model, serialNumber, conditionNote);
            if (deviceType == "Desktop") return new Desktop(customerId, brand, model, serialNumber, conditionNote);
            throw new ArgumentException("Device type is required.");
        }
    }

    public class Laptop : Device
    {
        public Laptop(int customerId, string brand, string model, string? serialNumber, string? batteryCondition)
            : base(customerId, brand, model, serialNumber, batteryCondition) { }

        public override string GetDeviceType() { return "Laptop"; }

        public override string GetDeviceSummary()
        {
            return base.GetDeviceSummary() + " (Battery: " + ConditionOrNA() + ")";
        }
    }

    public class Desktop : Device
    {
        public Desktop(int customerId, string brand, string model, string? serialNumber, string? powerSupplyCondition)
            : base(customerId, brand, model, serialNumber, powerSupplyCondition) { }

        public override string GetDeviceType() { return "Desktop"; }

        public override string GetDeviceSummary()
        {
            return base.GetDeviceSummary() + " (Power Supply: " + ConditionOrNA() + ")";
        }
    }
}