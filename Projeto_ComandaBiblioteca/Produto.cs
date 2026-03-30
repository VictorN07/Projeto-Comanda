using System.ComponentModel.DataAnnotations;

namespace Projeto_ComandaBiblioteca {
    public class Produto {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public string Categoria { get; set; }

        //Apenas para usar nos ComboBox
        public string ExibicaoProduto => $"{Nome} - {Categoria} -{Preco:C2}";
    }
}
