using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain.Helpers
{
    using System.Globalization;

    public static class MoneyFormatter
    {
        public static string Format(decimal amount, string currency = "₺")
        {
            // Kültüre bağlı olmadan 2 ondalık gösterim
            return string.Concat(currency, amount.ToString("N2", CultureInfo.InvariantCulture));
        }
    }
}
