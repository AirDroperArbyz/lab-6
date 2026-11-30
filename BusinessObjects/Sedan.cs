namespace BusinessObjects
{

    public class Sedan : Car
    {
        public int TrunkVolume { get; set; }
        public override string CarType => "Sedan";
        public override int ExtraParam { get => TrunkVolume; set => TrunkVolume = value; }
        public override string GetDetails() => $"Багажник: {TrunkVolume} л";
    }
}

