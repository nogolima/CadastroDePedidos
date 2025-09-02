using CadastroDePedidos.Entities;
using CadastroDePedidos.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDePedidos.Controllers
{    /// <summary> 
    /// Classe para realizar os fluxos de trabalho com pedido. 
    /// </summary> 
    public class PedidoController
{
    /// <summary> 
    /// Método para realizar o cadastro de um pedido. 
    /// </summary> 
    public void CadastrarPedido()
    {
        Console.WriteLine("\n*** CADASTRO DE PEDIDOS: ***\n");

        var pedido = new Pedido();

        Console.Write("NOME DO CLIENTE........: ");
        pedido.NomeCliente = Console.ReadLine() ?? string.Empty;

        Console.Write("VALOR DO PEDIDO........: ");
        pedido.ValorPedido = decimal.Parse(Console.ReadLine() ?? "0");

        Console.Write("DESCRIÇÂO DO PEDIDO....: ");
        pedido.Descricao = Console.ReadLine() ?? string.Empty;

        Console.WriteLine("STATUS DO PEDIDO:");
        Console.WriteLine("\t(1) RECEBIDO");
        Console.WriteLine("\t(2) PROCESSANDO");
        Console.WriteLine("\t(3) PAGO");
        Console.WriteLine("\t(4) ENTREGUE");
        Console.WriteLine("\t(5) CANCELADO");

        Console.Write("INFORME O STATUS.......: ");
        pedido.Status = (StatusPedido)int.Parse
        (Console.ReadLine() ?? "0");

        //Enviando o pedido para gravação no banco de dados. 
        var pedidoRepository = new PedidoRepository();
        pedidoRepository.Inserir(pedido);

        Console.WriteLine("\nPEDIDO CADASTRADO COM SUCESSO!");
    }
   }
}
