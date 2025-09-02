using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDePedidos.Entities
{
    /// <summary>
    /// Lista de opções de status do pedido
    /// </summary>
    public enum StatusPedido
    {
        Recebido = 1,
        Processando = 2,
        Pago = 3,
        Entregue = 4,
        Cancelado = 5
    }
}
