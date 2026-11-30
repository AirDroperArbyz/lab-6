using System.Collections.Generic;
using BusinessObjects;

namespace ServiceLayer
{
    public interface ITaxiService
    {
        List<Car> GetFleet();
        void AddCar(Car car);
        double CalculateTotalCost();
        List<Car> GetSortedByFuelConsumption();
        List<Car> FindBySpeedRange(int minSpeed, int maxSpeed);
    }
}
