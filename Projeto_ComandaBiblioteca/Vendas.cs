
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projeto_ComandaBiblioteca {
    public class Vendas {
        public int Id { get; set; }
        public DateTime HorarioVenda { get; set; }
        public List<ItemVenda> Itens { get; set; } = new();
        public List<PagamentosVenda> MetodosDePagamento { get; set; } = new();
        public decimal ValorTotal { get; set; }

    }
}
