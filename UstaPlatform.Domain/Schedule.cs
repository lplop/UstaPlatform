using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace UstaPlatform.Domain.Collections
{
    using Entities;

    // Schedule: DateOnly indexer ile gün bazında WorkOrder listesine erişim sağlar.
    public class Schedule
    {
        private readonly Dictionary<DateOnly, List<WorkOrder>> _map = new();

        public void Add(WorkOrder wo)
        {
            var day = DateOnly.FromDateTime(wo.ScheduledAt);
            if (!_map.TryGetValue(day, out var list))
            {
                list = new List<WorkOrder>();
                _map[day] = list;
            }
            list.Add(wo);
        }

        // Indexer: schedule[DateOnly] -> IEnumerable<WorkOrder>
        public IEnumerable<WorkOrder> this[DateOnly day]
        {
            get
            {
                if (_map.TryGetValue(day, out var list)) return list;
                return Array.Empty<WorkOrder>();
            }
        }
    }
}

