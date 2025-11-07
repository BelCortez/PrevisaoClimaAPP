using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrevisaoClima.Models
{
    public class Clima
    {
        public string Dia { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public string Condicao { get; set; }
    }
}
