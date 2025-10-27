using CarLibrary.Enums;
using CarLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarLibrary.CarObjects
{
    public class Vehicle : Car, IPrototype<Vehicle>
    {
        public WheelDrive WheelDrive { get; set; }
        public VehicleClass Class { get; set; }
        public string Color { get; set; } = string.Empty;

        public Vehicle Clone()
        {
            Vehicle clonedVehicle = (Vehicle)this.MemberwiseClone();
            return clonedVehicle;
        }
        public override string ToString()
        {
            return base.ToString() + $";\nDrive type: {this.WheelDrive} Car class: {this.Class} Color: {this.Color}";
        }
    }
}
