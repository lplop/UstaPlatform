using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UstaPlatform.Domain.Entities;

namespace UstaPlatform.Abstractions
{
    // Plugin kontratı: her kural currentPrice ve WorkOrder alır, yeni fiyat döner.
    public interface IPricingRule
    {
        string Name { get; }
        decimal Apply(decimal currentPrice, WorkOrder workOrder);
    }
}