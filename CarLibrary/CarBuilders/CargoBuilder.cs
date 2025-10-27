using CarLibrary.CarObjects;
using CarLibrary.Enums;
using CarLibrary.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarLibrary.CarBuilders
{
    public class CargoBuilder : ICarBuilder<Cargo>
    {
        private string _brand = "Original";
        private double _weight, _length, _maxSpeed, _tonnage, _tankVolume;
        private int _axleAmount = 2;

        public CargoBuilder SetBrand(string brand) { _brand = brand; return this; }
        public CargoBuilder SetWeight(double weight) { _weight = weight; return this; }
        public CargoBuilder SetLength(double length) { _length = length; return this; }
        public CargoBuilder SetMaxSpeed(double maxSpeed) { _maxSpeed = maxSpeed; return this; }
        public CargoBuilder SetTonnage(double tonnage) { _tonnage = tonnage; return this; }
        public CargoBuilder SetTankVolume(double tankVolume) { _tankVolume = tankVolume; return this; }
        public CargoBuilder SetAxles(int axleAmount) { _axleAmount = axleAmount; return this; }

        public Cargo Build() => new()
        {
            Brand = _brand,
            Weight = _weight,
            Length = _length,
            MaxSpeed = _maxSpeed,
            Tonnage = _tonnage,
            TankVolume = _tankVolume,
            AxlesAmount = _axleAmount,
        };
    }
}
