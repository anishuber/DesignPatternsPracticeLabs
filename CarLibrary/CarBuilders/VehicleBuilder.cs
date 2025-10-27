using CarLibrary.CarObjects;
using CarLibrary.Enums;
using CarLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarLibrary.CarBuilders
{
    public class VehicleBuilder : ICarBuilder<Vehicle>
    {
        private double _weight, _length, _maxSpeed;
        private WheelDrive _wheelDrive = WheelDrive.Front;
        private VehicleClass _class = VehicleClass.Sedan;
        private string _brand = "Original", _color = "Black";


        public VehicleBuilder SetBrand(string brand) { _brand = brand; return this; }
        public VehicleBuilder SetWeight(double weight) { _weight = weight; return this; }
        public VehicleBuilder SetLength(double length) { _length = length; return this; }
        public VehicleBuilder SetMaxSpeed(double maxSpeed) { _maxSpeed = maxSpeed; return this; }
        public VehicleBuilder SetDrive(WheelDrive wheelDrive) { _wheelDrive = wheelDrive; return this; }
        public VehicleBuilder SetClass(VehicleClass vehicleClass) { _class = vehicleClass; return this; }
        public VehicleBuilder SetColor(string color) { _color = color; return this; }

        public Vehicle Build() => new()
        {
            Brand = _brand,
            Weight = _weight,
            Length = _length,
            MaxSpeed = _maxSpeed,
            WheelDrive = _wheelDrive,
            Class = _class,
            Color = _color
        };
    }
}
