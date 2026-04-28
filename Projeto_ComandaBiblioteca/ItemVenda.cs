using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_ComandaBiblioteca {
    public class ItemVenda {
        public int Id { get; set; }
        public int VendasId { get; set; }
        public int ProdutoId { get; set; }
        public decimal ValorUnitario { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorSomado { get; set; } //Valorunitario * quantidade
    }
}
