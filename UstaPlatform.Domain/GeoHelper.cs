using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain.Helpers
{
    

    public static class GeoHelper
    {
        // Basit Manhattan distance - örnek amaçlı. Gerçek rota optimizasyonu ileride eklenir.
        public static int Distance((int X, int Y) a, (int X, int Y) b)
            => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }
}

