using System.Collections.Generic;
using BusinessObjects;

namespace DataObjects
{
    public interface ICarDao
    {
        List<Car> GetAllCars();
        void SaveAllCars(List<Car> cars);
    }
}
