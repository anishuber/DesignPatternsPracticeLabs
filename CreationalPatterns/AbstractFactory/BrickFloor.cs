using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.AbstractFactory
{
    public class BrickFloor: IFloor
    {
        public string AddPart() => "Floor was covered with bricks";
    }
}
