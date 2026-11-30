using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Xml.Linq;
using BusinessObjects;

namespace DataObjects
{
    public class XmlCarDao : ICarDao
    {
        private readonly string _filePath;

        public XmlCarDao(string filePath = "fleet.xml")
        {
            _filePath = filePath;
        }

        public List<Car> GetAllCars()
        {
            if (!File.Exists(_filePath)) return new List<Car>();

            XDocument doc = XDocument.Load(_filePath);
            var cars = new List<Car>();

            foreach (XElement el in doc.Root.Elements("Car"))
            {
                string type = el.Attribute("Type")?.Value;
                Car car = CreateCarByType(type);

                car.Brand = el.Element("Brand")?.Value;
                car.Model = el.Element("Model")?.Value;
                car.Price = double.Parse(el.Element("Price").Value, CultureInfo.InvariantCulture);
                car.FuelConsumption = double.Parse(el.Element("FuelConsumption").Value, CultureInfo.InvariantCulture);
                car.MaxSpeed = int.Parse(el.Element("MaxSpeed").Value);
                car.ExtraParam = int.Parse(el.Element("ExtraParam").Value);

                cars.Add(car);
            }
            return cars;
        }

        public void SaveAllCars(List<Car> cars)
        {
            var doc = new XDocument(
                new XElement("Fleet",
                    cars.Select(c => new XElement("Car",
                        new XAttribute("Type", c.CarType),
                        new XElement("Brand", c.Brand),
                        new XElement("Model", c.Model),
                        new XElement("Price", c.Price.ToString(CultureInfo.InvariantCulture)),
                        new XElement("FuelConsumption", c.FuelConsumption.ToString(CultureInfo.InvariantCulture)),
                        new XElement("MaxSpeed", c.MaxSpeed),
                        new XElement("ExtraParam", c.ExtraParam)
                    ))
                )
            );
            doc.Save(_filePath);
        }

        private Car CreateCarByType(string type)
        {
            switch (type)
            {
                case "Sedan": return new Sedan();
                case "Minivan": return new Minivan();
                case "Electric": return new ElectricCar();
                default: throw new NotSupportedException($"Неизвестный тип: {type}");
            }
        }
    }
}
