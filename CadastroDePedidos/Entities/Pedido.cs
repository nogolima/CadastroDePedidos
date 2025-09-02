using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDePedidos.Entities
{
    /// <summary>
    /// Modelode entidade para Pedido
    /// </summary>
    public class Pedido
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime DataPedido { get; set; } = DateTime.Now;
        public decimal ValorPedido { get; set; } = 0;
        public string NomeCliente { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public StatusPedido Status { get; set; }
    }
}
