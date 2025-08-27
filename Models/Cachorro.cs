using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CachorroSQL
{
    public class Cachorro
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public Raca Raca { get; set; }
        public object Data { get; internal set; }
        public override string ToString()
        {
            return $"Id: {Id} | Nome: {Nome} | Raça: {Raca}";
        }

    }
}