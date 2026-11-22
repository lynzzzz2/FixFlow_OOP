using System;

namespace FixFlow
{
    public abstract class Device
    {
        public int DeviceID { get; set; }
        public int CustomerID { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string? SerialNumber { get; set; }
        public string? ConditionNote { get; set; }

        protected Device(int customerId, string brand, string model, string? serialNumber, string? conditionNote)
        {
            if (customerId <= 0) throw new ArgumentException("A customer must be selected.");
            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Brand and model are required.");
            CustomerID = customerId;
            Brand = brand.Trim();
            Model = model.Trim();
            SerialNumber = serialNumber?.Trim();
            ConditionNote = conditionNote?.Trim();
        }

        public abstract string GetDeviceType();

        public virtual string GetDeviceSummary() => $"{GetDeviceType()} - {Brand} {Model}";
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
