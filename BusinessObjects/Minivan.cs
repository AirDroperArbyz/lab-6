using BusinessObjects;

public class Minivan : Car
{
    public int SeatsCount { get; set; }
    public override string CarType => "Minivan";
    public override int ExtraParam { get => SeatsCount; set => SeatsCount = value; }
    public override string GetDetails() => $"Мест: {SeatsCount}";
}