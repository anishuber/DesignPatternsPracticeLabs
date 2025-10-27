using CarLibrary.Data;
using CarLibrary.CarBuilders;
using CarLibrary.CarObjects;
using CarLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CarLibrary.Factories
{
    public class BrandFactory : IBrandFactory
    {
        public Car CloneExisting(string carBrand)
        {
            CarExamples.Examples.TryGetValue(carBrand, out var car);
            return car switch
            {
                Vehicle v => v.Clone(),
                Cargo c => c.Clone(),
                Tank t => t.Clone(),
                _ => throw new NotSupportedException(),
            };
        }

        public Car BuildFromExisting(string carBrand, Action<ICarBuilder<Car>> makeChanges)
        {
            var car = CloneExisting(carBrand);
            ICarBuilder<Car> builder = car switch
            {
                Vehicle => new VehicleBuilder()
                .SetBrand(car.Brand)
                .SetWeight(car.Weight)
                .SetLength(car.Length)
                .SetMaxSpeed(car.MaxSpeed),

                Cargo => new CargoBuilder()
                .SetBrand(car.Brand)
                .SetWeight(car.Weight)
                .SetLength(car.Length)
                .SetMaxSpeed(car.MaxSpeed),

                Tank => new TankBuilder()
                .SetBrand(car.Brand)
                .SetWeight(car.Weight)
                .SetLength(car.Length)
                .SetMaxSpeed(car.MaxSpeed),
                _ => throw new NotSupportedException(),
            };

            makeChanges?.Invoke(builder);
            return builder.Build();
        }
    }
}
