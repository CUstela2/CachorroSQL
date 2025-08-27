using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CachorroSQL
{
    public class Consulta
    {
        public int IdConsulta { get; set; }
        public int IdCachorro { get; set; }
        public DateOnly Data { get; set; }
        public override string ToString()
        {
            return $"Consulta {IdConsulta} - Cachorro: {IdCachorro} - Data: {Data}";
        }
    }

}