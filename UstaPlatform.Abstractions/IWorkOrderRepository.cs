using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UstaPlatform.Domain.Entities;

namespace UstaPlatform.Abstractions
{
    // Basit repository arayüzü (DIP için)
    public interface IWorkOrderRepository
    {
        void Add(WorkOrder wo);
        IEnumerable<WorkOrder> GetByUsta(Guid ustaId);
        IEnumerable<WorkOrder> GetAll();
    }
}
