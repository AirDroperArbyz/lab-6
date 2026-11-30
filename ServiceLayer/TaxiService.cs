using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using BusinessObjects;
using DataObjects;

namespace ServiceLayer
{
    public class TaxiService : ITaxiService
    {
        private readonly ICarDao _carDao;
        private List<Car> _cachedFleet;

        public TaxiService()
        {
            _carDao = new XmlCarDao("fleet.xml");
            _cachedFleet = _carDao.GetAllCars();
        }

        public List<Car> GetFleet() => _cachedFleet;

        public void AddCar(Car car)
        {
            if (!car.IsValid())
            {
                throw new ArgumentException(string.Join("\n", car.Errors));
            }

            _cachedFleet.Add(car);
            _carDao.SaveAllCars(_cachedFleet);
        }

        public double CalculateTotalCost() => _cachedFleet.Sum(c => c.Price);

        public List<Car> GetSortedByFuelConsumption() =>
            _cachedFleet.OrderBy(c => c.FuelConsumption).ToList();

        public List<Car> FindBySpeedRange(int minSpeed, int maxSpeed) =>
            _cachedFleet.Where(c => c.MaxSpeed >= minSpeed && c.MaxSpeed <= maxSpeed).ToList();
    }
}
