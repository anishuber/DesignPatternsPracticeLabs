using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.AbstractFactory
{
    public class BrickFactory : IMaterialFactory
    {
        public IFloor CreateFloor() => new BrickFloor();
        public IWall CreateWall() => new BrickWall();
    }
}
