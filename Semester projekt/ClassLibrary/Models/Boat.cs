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
            _maintenanceLogs = maintenanceLogs ?? new List<MaintenanceLogs>();
            HasOpenIssues = hasOpenIssues;
        }

        // User story 7: giver en kopi af vedligeholdelsesloggen, så man kan se den
        public List<MaintenanceLogs> GetMaintenanceLogs()
        {
            return _maintenanceLogs.ToList();
        }

        // User story 10: tilføj en reparation, men ikke én, der allerede står i loggen
        public void AddMaintenanceLog(MaintenanceLogs log)
        {
            foreach (MaintenanceLogs existing in _maintenanceLogs)
            {
                if (existing.Description.ToLower() == log.Description.ToLower() && existing.Date.Date == log.Date.Date)
                {
                    throw new ArgumentException("Reparationen findes allerede i loggen.");
                }
            }
            _maintenanceLogs.Add(log);
        }

        // User story 10: fjern en reparation, men kun én, der findes
        public void RemoveMaintenanceLog(int logId)
        {
            for (int i = 0; i < _maintenanceLogs.Count; i++)
            {
                if (_maintenanceLogs[i].Id == logId)
                {
                    _maintenanceLogs.RemoveAt(i);
                    return;
                }
            }
            throw new ArgumentException($"Der findes ingen reparation med id {logId}.");
        }

        // User story 5: bruges, når listen over både skal vises
        public override string ToString()
        {
            return $"{Id}: {Name} ({TypeOfBoat}), model: {Model}, motor: {Engine}";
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
