using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain.Entities
{
    

    public class WorkOrder
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Talep Talep { get; init; } = default!;
        public Usta AssignedUsta { get; set; } = default!;
        public DateTime ScheduledAt { get; set; }
        public decimal Price { get; set; }
        public (int X, int Y) Location => Talep.Requester.Location;
        public string Status { get; set; } = "Created";
    }
}

