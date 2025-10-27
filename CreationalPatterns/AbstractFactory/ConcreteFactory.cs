using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.AbstractFactory
{
    public class ConcreteFactory : IMaterialFactory
    {
        public IFloor CreateFloor() => new ConcreteFloor();
        public IWall CreateWall() => new ConcreteWall();
    }
}
