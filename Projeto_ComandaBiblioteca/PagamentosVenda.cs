using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_ComandaBiblioteca {
    public class PagamentosVenda {
        public int Id { get; set; }
        public int VendasId { get; set; } 
        public string ?Metodo { get; set; }
        public decimal Valor { get; set; }

        public string ExibicaoPagamento => $"Valor: {Valor:C2} - Metodo: {Metodo}";
    }
}
