using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain.Entities
{
        

    // Usta (Master) - hizmet veren uzman
    public class Usta
    {
        // init-only: oluşturulduktan sonra değiştirilemez (ID sabit kalmalı)
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Name { get; init; } = string.Empty;
        public string Specialty { get; init; } = string.Empty;

        // Puan ve yük güncellenebilir (runtime)
        public double Rating { get; set; }
        public int CurrentLoad { get; set; }
    }
}
