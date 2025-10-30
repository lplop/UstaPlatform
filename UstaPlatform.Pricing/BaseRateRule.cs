using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UstaPlatform.Abstractions;
using UstaPlatform.Domain.Entities;

namespace UstaPlatform.Pricing.Rules
{
    // Örnek kural: base rate'i etkilemez, sadece isimlendirme örneği
    public class BaseRateRule : IPricingRule
    {
        public string Name => "BaseRate";

        public decimal Apply(decimal currentPrice, WorkOrder workOrder) => currentPrice;
    }
}