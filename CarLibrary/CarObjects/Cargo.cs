using CarLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarLibrary.CarObjects
{
    public class Cargo : Car, IPrototype<Cargo>
    {
        public double Tonnage { get; set; }
        public double TankVolume { get; set; }
        public int AxlesAmount { get; set; }

        public Cargo Clone()
        {
            Cargo clonedCargo = (Cargo)this.MemberwiseClone();
            return clonedCargo;
        }
        public override string ToString()
        {
            return base.ToString() + $";\nTonnage: {this.Tonnage} Tank volume: {this.TankVolume} Axles amount: {this.AxlesAmount}";
        }
    }
}
