
using BusinessObjects;

public class ElectricCar : Car
{
    public int RangeKm { get; set; }
    public override string CarType => "Electric";
    public override int ExtraParam { get => RangeKm; set => RangeKm = value; }
    public override string GetDetails() => $"Запас хода: {RangeKm} км";
}

