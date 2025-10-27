using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.AbstractFactory
{
    public class BrickWall : IWall
    {
        public string AddPart() => "There is now another brick in the wall";
    }
}
