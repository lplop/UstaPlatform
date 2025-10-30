using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UstaPlatform.Abstractions;
using UstaPlatform.Domain.Entities;

namespace LoyaltyDiscountRule
{
    // Basit plugin örneği: eğer usta puanı yüksekse %5 indirim uygula.
    public class LoyaltyDiscountRule : IPricingRule
    {
        public string Name => "LoyaltyDiscount";

        public decimal Apply(decimal currentPrice, WorkOrder workOrder)
        {
            if (workOrder.AssignedUsta.Rating > 4.8) return currentPrice * 0.95m;
            return currentPrice;
        }
    }
}

