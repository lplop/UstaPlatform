using System;
using System.Collections.Generic;
using System.Linq;
using UstaPlatform.Abstractions;
using UstaPlatform.Domain.Entities;

namespace UstaPlatform.Infrastructure.Repositories
{
    // Basit bellek içi repository; DIP: IWorkOrderRepository arayüzüne bağımlı kod kullanır.
    public class InMemoryWorkOrderRepository : IWorkOrderRepository
    {
        private readonly List<WorkOrder> _list = new();

        public void Add(WorkOrder wo) => _list.Add(wo);

        public IEnumerable<WorkOrder> GetAll() => _list.AsReadOnly();

        public IEnumerable<WorkOrder> GetByUsta(Guid ustaId) => _list.Where(x => x.AssignedUsta?.Id == ustaId);
    }
}