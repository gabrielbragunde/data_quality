using System;

namespace DataQuality.Core.Entity
{
    public class PosicaoRendaFixaTerceiros
    {
        public int Id { get; set; }
        public string Documento { get; set; }
        public string Papel { get; set; }
        public string Emissor { get; set; }
        public string Indexador { get; set; }
        public decimal PrecoCurva { get; set; }
        public decimal? PrecoMercado { get; set; }
        public DateTime Vencimento { get; set; }
        public DateTime DataCompra { get; set; }
        public DateTime DataCriacao { get; set; }
        public bool Ativo { get; set; }
    }
}
