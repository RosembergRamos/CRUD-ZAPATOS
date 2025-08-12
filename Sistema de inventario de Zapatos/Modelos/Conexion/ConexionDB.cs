using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Modelos.Conexion
{
    public class ConexionDB
    {
        private static string servidor = "LAB03-DS-EQ13\\SQLEXPRESS";
        private static string dbdata = "ZapatosDB";

        public static SqlConnection conectar()
        {
            try
            {
                string cadena = $"Data Source={servidor};Initial Catalog={dbdata};Integrated Security=true";
                SqlConnection conexion = new SqlConnection(cadena);
                conexion.Open();
                return conexion;
            }
            catch (Exception ex)
            {
                return null ;
            }
        }
    }
}
