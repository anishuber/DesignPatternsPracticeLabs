using CarLibrary.CarObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarLibrary.Data
{
    public class CarStorage
    {
        private readonly List<Car> _cars = [];
        public void Add(Car car)
        {
            _cars.Add(car);
        }
        public void Remove(Car car)
        {
            _cars.Remove(car);
        }

        public void PrintCars()
        {
            foreach (var car in _cars) Console.WriteLine(car);
        }
    }
}
