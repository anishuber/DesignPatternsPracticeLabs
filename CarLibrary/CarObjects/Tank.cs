using CarLibrary.Enums;
using CarLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CarLibrary.CarObjects
{
    public class Tank: Car, IPrototype<Tank>
    {
        public double ProjectileCaliber { get; init; }
        public int ShotsPerMinute { get; init; }
        public int CrewSize { get; init; }

        public Tank Clone()
        {
            Tank clonedTank = (Tank)this.MemberwiseClone();
            return clonedTank;
        }
        public override string ToString()
        {
             return base.ToString() + $";\nCaliber: {this.ProjectileCaliber}  RPM (shooting speed): {this.ShotsPerMinute} per minute  Crew Size: {this.CrewSize}";
        }
    }
}
