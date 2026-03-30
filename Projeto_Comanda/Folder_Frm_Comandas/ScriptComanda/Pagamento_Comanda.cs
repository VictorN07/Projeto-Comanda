using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Comanda.Folder_Frm_Comandas.ScriptComanda {
    internal class Pagamento_Comanda {
        public int Id { get; set; }
        public int VendaId { get; set; }
        public decimal Valor { get; set; }
        public string Metodo { get; set; }
        
    }
}
