namespace ClassLibrary.Models
{
    public class Boat
    {
        private static int _nextId = 1;
        public int Id { get; private set; }
        public string Name { get; set; }
        public BoatType TypeOfBoat{ get; set; }
        public string Model { get; set; }
        public string Engine { get; set; }
        public double Length { get; set; }
        public double Heighth { get; set; }
        public double Width { get; set; }
        public int YearBuilt { get; set; }
        private List<MaintenanceLogs> _maintenanceLogs;
        public bool HasOpenIssues { get; set; }

        public Boat(string name, BoatType boatType, string model, string engine, double length, double heighth, double width, int yearBuilt, List<MaintenanceLogs> maintenanceLogs, bool hasOpenIssues)
        {
            Id = _nextId++;
            Name = name;
            TypeOfBoat = boatType;
            Model = model;
            Engine = engine;
            Length = length;
            Heighth = heighth;
            Width = width;
            YearBuilt = yearBuilt;
            _maintenanceLogs = maintenanceLogs;
            HasOpenIssues = hasOpenIssues;
        }

        public enum BoatType
        {
        Speedboat,
        Sailingboat,
        Kayak,
        Rowingboat
        }
    }
}
