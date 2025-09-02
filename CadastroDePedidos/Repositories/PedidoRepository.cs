using CadastroDePedidos.Entities;
using CadastroDePedidos.Settings;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDePedidos.Repositories
{
    /// <summary> 
    /// Repositório de dados para pedidos 
    /// </summary> 
    public class PedidoRepository
    {
        /// <summary> 
        /// Atributo privado somente leitura da classe AppSettings 
        /// </summary> 
        private readonly AppSettings _appSettings = new AppSettings();

        /// <summary> 
        /// Método para inserir um pedido no banco de dados 
        /// </summary> 
        public void Inserir(Pedido pedido)
        {
            //Escrevendo o comando SQL (query) que  
            //será executado no banco de dados 
            var query = @" 
                INSERT INTO PEDIDO(ID, DATAPEDIDO, VALORPEDIDO,NOMECLIENTE, DESCRICAO, STATUS) 
                VALUES(@Id, @DataPedido, @ValorPedido,  @NomeCliente, @Descricao, @Status) ";

            //Abrindo conexão com o banco de dados 
            using (var connection = new SqlConnection
                (_appSettings.ConnectionString))
            {
                //executando o comando INSERT para gravar  o pedido no banco de dados
                connection.Execute(query, pedido);
            }
        }
    }
}
