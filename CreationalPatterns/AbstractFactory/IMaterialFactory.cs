using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.AbstractFactory
{
    public interface IMaterialFactory
    {
        IFloor CreateFloor();
        IWall CreateWall();
    }
}
