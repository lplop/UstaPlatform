using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain.Entities
{
    

    public class Talep
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Citizen Requester { get; init; } = default!;
        public string Description { get; init; } = string.Empty;
        public DateTime RequestedAt { get; init; } = DateTime.UtcNow;
        public DateTime PreferredStart { get; init; }
        public string RequiredSpecialty { get; init; } = string.Empty;
    }
}
