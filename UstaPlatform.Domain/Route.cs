using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections;


namespace UstaPlatform.Domain.Collections
{
    // Route: IEnumerable<(int X,int Y)> implementasyonu.
    // Collection-initializer desteklemek için public Add(int,int) metodu var.
    public class Route : IEnumerable<(int X, int Y)>
    {
        private readonly List<(int X, int Y)> _stops = new();

        // Collection initializer ve programatik ekleme için Add metodu
        public void Add(int X, int Y) => _stops.Add((X, Y));

        public IEnumerator<(int X, int Y)> GetEnumerator() => _stops.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public int Count => _stops.Count;
    }
}
