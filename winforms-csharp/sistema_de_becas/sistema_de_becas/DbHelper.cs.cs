using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace sistema_de_becas
{
    public static class DbHelper
    {
        //cadena de conexió
        private static readonly string cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionSisBecas"].ConnectionString;

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
