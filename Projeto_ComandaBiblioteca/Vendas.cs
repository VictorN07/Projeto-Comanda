
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projeto_ComandaBiblioteca {
    public class Vendas {
        public int Id { get; set; }
        public DateTime HorarioVenda { get; set; }
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
        public List<PagamentosVenda> MetodosDePagamento { get; set; } =  new List<PagamentosVenda>();
        public decimal ValorTotal { get; set; }

    }
}
