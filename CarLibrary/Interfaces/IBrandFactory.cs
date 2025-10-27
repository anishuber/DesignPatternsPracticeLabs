using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarLibrary.CarObjects;

namespace CarLibrary.Interfaces
{
    public interface IBrandFactory
    {
        Car CloneExisting(string carBrand);
        Car BuildFromExisting(string carBrand, Action<ICarBuilder<Car>> action);
    }
}
