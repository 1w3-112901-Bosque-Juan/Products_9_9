using ProduccionBack.Entities;
using System.Data;
using System.Data.SqlClient;

namespace ProduccionBack.Data.Helper
{
    public class DBHelper
    {
        private static DBHelper instancia = null;
        private SqlConnection conexion;

        private DBHelper()
        {
            conexion = new SqlConnection(Properties.Resources.Produccion);
        }

        public static DBHelper GetInstancia()
        {
            if (instancia == null)
                instancia = new DBHelper();

            return instancia;
        }

        public SqlConnection GetConnection()
        {
            return conexion;
        }


        public DataTable Consultar(string nombreSP, List<SqlParameter>? parameters = null)
        {
            conexion.Open();
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandType = CommandType.StoredProcedure;
            comando.CommandText = nombreSP;

            if (parameters != null)
            {
                foreach (var param in parameters)
                    comando.Parameters.AddWithValue(param.ParameterName, param.Value);
            }

            DataTable tabla = new DataTable();
            tabla.Load(comando.ExecuteReader());
            conexion.Close();
            return tabla;
        }
        public bool DataModifier(string SP, List<SqlParameter>? parameters = null)
        {
            bool result = false;
            conexion.Open();
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandType = CommandType.StoredProcedure;
            comando.CommandText = SP;
            if (parameters != null && parameters.Count > 0)
            {
                foreach (var parameter in parameters)
                {
                    comando.Parameters.AddWithValue(parameter.ParameterName, parameter.Value);
                }
            }
            int affectedRow = comando.ExecuteNonQuery();
            if (affectedRow <= 0)
            {
                result = false;
            }
            else if (affectedRow > 0)
            {
                {
                    result = true;
                }
            }
            return result;
        }
    }
}
