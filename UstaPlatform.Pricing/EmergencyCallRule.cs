using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UstaPlatform.Abstractions;
using UstaPlatform.Domain.Entities;

namespace UstaPlatform.Pricing.Rules
{
    public class EmergencyCallRule : IPricingRule
    {
        public string Name => "EmergencyCall";

        public decimal Apply(decimal currentPrice, WorkOrder workOrder)
        {
            // Eğer çağrı 2 saatten kısa bir süre içinde yapılacaksa %50 ek ücret
            if ((workOrder.ScheduledAt - DateTime.UtcNow).TotalHours < 2)
                return currentPrice * 1.5m;
            return currentPrice;
        }
    }
}
