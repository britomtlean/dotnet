using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

//Classe para representar a tabela da Database

namespace Web_API.Models
{
    public class Contato
    {

        public int id { get; set; }
        public string nome { get; set; }
        public string numero { get; set; }
        public DateTime dataCriacao { get; set; } = DateTime.Now;
    }
}
