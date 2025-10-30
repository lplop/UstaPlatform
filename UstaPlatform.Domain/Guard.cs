using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain.Helpers
{
    

    /// <summary>
    /// Basit guard/validation yardımcı sınıfı.
    /// Static olmasının sebebi: global, state'siz yardımcılar.
    /// </summary>
    public static class Guard
    {
        public static T NotNull<T>(T value, string name) where T : class
        {
            if (value is null) throw new ArgumentNullException(name);
            return value;
        }

        public static void Positive(decimal val, string name)
        {
            if (val <= 0) throw new ArgumentOutOfRangeException(name);
        }
    }
}
