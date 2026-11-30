using System;

namespace FixFlow
{
    public abstract class Device
    {
        private int _deviceID;
        private int _customerID;
        private string _brand = "";
        private string _model = "";
        private string? _serialNumber;
        private string? _conditionNote;

        public int DeviceID
        {
            get => _deviceID;
            set => _deviceID = value >= 0
                ? value
                : throw new ArgumentException("Device ID cannot be negative.");
        }

        public int CustomerID
        {
            get => _customerID;
            set => _customerID = value > 0
                ? value
                : throw new ArgumentException("A customer must be selected.");
        }

        public string Brand
        {
            get => _brand;
            set => _brand = RequiredText(value, nameof(Brand));
        }

        public string Model
        {
            get => _model;
            set => _model = RequiredText(value, nameof(Model));
        }

        public string? SerialNumber
        {
            get => _serialNumber;
            set => _serialNumber = TrimOrNull(value);
        }

        public string? ConditionNote
        {
            get => _conditionNote;
            set => _conditionNote = TrimOrNull(value);
        }

        protected Device(int customerId, string brand, string model, string? serialNumber, string? conditionNote)
        {
            CustomerID = customerId;
            Brand = brand;
            Model = model;
            SerialNumber = serialNumber;
            ConditionNote = conditionNote;
        }

        public abstract string GetDeviceType();

        public virtual string GetDeviceSummary() => $"{GetDeviceType()} - {Brand} {Model}";

        private static string RequiredText(string? value, string propertyName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{propertyName} is required.", propertyName);
            return value.Trim();
        }

        private static string? TrimOrNull(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public class Laptop : Device
    {
        public Laptop(int customerId, string brand, string model, string? serialNumber, string? batteryCondition)
            : base(customerId, brand, model, serialNumber, batteryCondition) { }

        public override string GetDeviceType() => "Laptop";
        public override string GetDeviceSummary() => base.GetDeviceSummary() + $" (Battery: {ConditionNote})";
    }

    public class Desktop : Device
    {
        public Desktop(int customerId, string brand, string model, string? serialNumber, string? powerSupplyCondition)
            : base(customerId, brand, model, serialNumber, powerSupplyCondition) { }

        public override string GetDeviceType() => "Desktop";
        public override string GetDeviceSummary() => base.GetDeviceSummary() + $" (Power Supply: {ConditionNote})";
    }
}
