using System.Collections.Generic;
using System.Linq;
using UstaPlatform.Domain.Entities;

namespace UstaPlatform.Infrastructure.Matching
{
    // Basit heuristik: required specialty ile eşleşen ustalar arasından
    // en düşük CurrentLoad olanı seç; eşit yükte yüksek puan tercih edilir.
    public class UstaMatchingService
    {
        private readonly IEnumerable<Usta> _ustalar;
        public UstaMatchingService(IEnumerable<Usta> ustalar) => _ustalar = ustalar;

        public Usta? FindBest(string specialty)
        {
            return _ustalar
                .Where(u => u.Specialty.Equals(specialty, System.StringComparison.OrdinalIgnoreCase))
                .OrderBy(u => u.CurrentLoad)
                .ThenByDescending(u => u.Rating)
                .FirstOrDefault();
        }
    }
}