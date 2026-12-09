using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class MaintenanceLogs
    {
        // User story 10: hver reparation får et id, så den kan findes og fjernes igen
        private static int _nextId = 1;
        public int Id { get; private set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public bool IsResolved { get; set; }
        public Member ReportedBy { get; set; }

        public MaintenanceLogs(DateTime date, string description, bool isResolved, Member reportedBy)
        {
            // User story 12: en reparation skal have en beskrivelse
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Beskrivelsen af reparationen mangler.");
            }

            Id = _nextId++;
            Date = date;
            Description = description;
            IsResolved = isResolved;
            ReportedBy = reportedBy;
        }

        // User story 7: bruges, når vedligeholdelsesloggen skal vises
        public override string ToString()
        {
            string status = "ikke løst";
            if (IsResolved)
            {
                status = "løst";
            }
            return $"{Id}: {Date:dd-MM-yyyy} - {Description} ({status})";
        }
    }
}
