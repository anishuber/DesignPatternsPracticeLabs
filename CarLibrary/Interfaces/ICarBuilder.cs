using CarLibrary.CarObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarLibrary.Interfaces
{
    public interface ICarBuilder<out T>
    {
        T Build();
    }
}
