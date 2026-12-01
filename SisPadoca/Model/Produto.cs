using System;
using System.Collections.Generic;
using System.Text;

namespace SisPadoca.Model
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public string NCM { get; set; }
        public string Descricao { get; set; }
        public string CodigoBarras { get; set; }
        public string Lote { get; set; }
        public string UnidadeMedida { get; set; }
    }
}
