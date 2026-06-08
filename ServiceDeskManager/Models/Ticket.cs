using System;

namespace ServiceDeskManager.Models
{
 
    /// Represents a single service ticket in the system.
    public class Ticket
    {
        public int Id { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ClosedDate { get; set; }

        public string RequesterName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public string AssignedTo { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}