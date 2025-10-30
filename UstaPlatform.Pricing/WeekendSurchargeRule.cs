using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using UstaPlatform.Abstractions;
using UstaPlatform.Domain.Entities;

namespace UstaPlatform.Pricing.Rules
{
    public class WeekendSurchargeRule : IPricingRule
    {
        public string Name => "WeekendSurcharge";

        public decimal Apply(decimal currentPrice, WorkOrder workOrder)
        {
            var day = workOrder.ScheduledAt.DayOfWeek;
            if (day == DayOfWeek.Saturday || day == DayOfWeek.Sunday)
                return currentPrice * 1.25m; // +25%
            return currentPrice;
        }
    }
}
