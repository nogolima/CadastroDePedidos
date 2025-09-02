using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDePedidos.Settings
{
    /// <summary>
    /// Classe para retornar configurações globais do projeto
    /// </summary>
   public class AppSettings
   {
        ///<summary>
        ///string de conexão do banco de dados
        ///</summary>
        public string ConnectionString { get; } = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDPedidos;Integrated Security=True;";

    }
}
