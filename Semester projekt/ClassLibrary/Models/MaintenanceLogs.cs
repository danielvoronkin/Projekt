using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class MaintenanceLogs
    {
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public bool IsResolved { get; set; }
        public Member ReportedBy { get; set; }

        public MaintenanceLogs(DateTime date, string description, bool isResolved, Member reportedBy)
        {
            Date = date;
            Description = description;
            IsResolved = isResolved;
            ReportedBy = reportedBy;
        }
    }
}
