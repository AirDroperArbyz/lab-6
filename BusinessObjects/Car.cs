namespace BusinessObjects
{
    public abstract class Car : BusinessObject
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public double Price { get; set; }
        public double FuelConsumption { get; set; }
        public int MaxSpeed { get; set; }

        public abstract string CarType { get; }
        public abstract int ExtraParam { get; set; }
        public abstract string GetDetails();

        protected override void Validate()
        {
            if (string.IsNullOrWhiteSpace(Brand)) AddError("Марка не может быть пустой.");
            if (string.IsNullOrWhiteSpace(Model)) AddError("Модель не может быть пустой.");
            if (Price <= 0) AddError("Цена должна быть больше 0.");
            if (FuelConsumption <= 0) AddError("Расход топлива должен быть больше 0.");
            if (MaxSpeed <= 0) AddError("Максимальная скорость должна быть больше 0.");
        }
    }
}
