using ProduccionBack.Data.Helper;
using ProduccionBack.Data.Interface;
using ProduccionBack.Entities;
using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace ProduccionBack.Data.Repository
{
    public class OrdenRepository : IOrdenRepository
    {

        public bool CrearOrden(OrdenProduccion orden)
        {
            bool aux = true;
            SqlConnection conexion = DBHelper.GetInstancia().GetConnection();
            SqlTransaction t = null;
            try
            {
                conexion.Open();
                t = conexion.BeginTransaction();
                SqlCommand cmd = new SqlCommand("SP_INSERTAR_MAESTRO", conexion, t);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p = new SqlParameter("@nro_orden", SqlDbType.Int);
                p.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(p);
                cmd.Parameters.AddWithValue("@fecha", orden.Fecha);
                cmd.Parameters.AddWithValue("@modelo", orden.Modelo);
                cmd.Parameters.AddWithValue("@estado", orden.Estado);
                cmd.Parameters.AddWithValue("@cantidad", orden.Cantidad);
                cmd.ExecuteNonQuery();

                int nroOrden = (int)p.Value;

                foreach (DetalleOrden det in orden.ListaDetalles)
                {
                    SqlCommand cmd2 = new SqlCommand("SP_INSERTAR_DETALLE", conexion, t);
                    cmd2.CommandType = CommandType.StoredProcedure;
                    cmd2.Parameters.AddWithValue("@nro_orden", nroOrden);
                    cmd2.Parameters.AddWithValue("@id", det.Id);
                    cmd2.Parameters.AddWithValue("@componente", det.Componente.Codigo);
                    cmd2.Parameters.AddWithValue("@cantidad", det.Cantidad);
                    cmd2.ExecuteNonQuery();

                }
                t.Commit();
            }
            catch (Exception ex)
            {
                if (t != null)
                {
                    aux = false;
                    t.Rollback();
                }
            }
            finally
            {
                if (conexion != null && conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }


            return aux;
        }

        public bool DeleteOrden(int id)
        {
            List<SqlParameter> p = new List<SqlParameter>() { new SqlParameter("@nro", id) };
            return DBHelper.GetInstancia().DataModifier("SP_CANCELAR_ORDEN", p);
        }

        public List<OrdenProduccion> ObtenerOrdenes(DateTime? fecha, string? estado)
        {
            var lstParams = new List<SqlParameter>();
            if (!fecha.HasValue)
                lstParams.Add(new SqlParameter("@fecha", DBNull.Value));
            else
                lstParams.Add(new SqlParameter("@fecha", fecha));

            if (string.IsNullOrEmpty(estado))
                lstParams.Add(new SqlParameter("@estado", DBNull.Value));
            else
                lstParams.Add(new SqlParameter("@estado", estado));


            DataTable tabla = DBHelper.GetInstancia().Consultar("SP_CONSULTAR_ORDENES", lstParams);
            List<OrdenProduccion> lista = new List<OrdenProduccion>();

            foreach (DataRow row in tabla.Rows)
            {
                int nro = int.Parse(row["nro_orden"].ToString());
                DateTime fec = DateTime.Parse(row["fecha"].ToString());
                string mod = row["modelo"].ToString();
                string est = row["estado"].ToString();
                int can = int.Parse(row["cantidad"].ToString());

                var orden = new OrdenProduccion()
                {
                    Nro = nro,
                    Fecha = fec,
                    Modelo = mod,
                    Estado = est,
                    Cantidad = can
                };

                lista.Add(orden);
            }

            return lista;
        }

        public bool UpdateOrden(OrdenProduccion orden)
        {
            bool result;

            SqlConnection con = DBHelper.GetInstancia().GetConnection();
            SqlTransaction transaction = con.BeginTransaction();

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SP_UPDATE_MAESTRO", con, transaction);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nro_orden", orden.Nro);
                cmd.Parameters.AddWithValue("@fecha", orden.Fecha);
                cmd.Parameters.AddWithValue("@modelo", orden.Modelo);
                cmd.Parameters.AddWithValue("@estado", orden.Estado);
                cmd.Parameters.AddWithValue("@cantidad", orden.Cantidad);

                // parámetro de salida
                SqlParameter outputParam = new SqlParameter("@updatedId", SqlDbType.Int);
                outputParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outputParam);
                cmd.ExecuteNonQuery();
                int nroOrden = (int)outputParam.Value;

                // update detail
                if (nroOrden <= 0)
                {
                    transaction.Rollback();
                    return false;
                }


                if (orden.ListaDetalles.Count > 0 && orden.ListaDetalles != null)
                {
                    SqlCommand cmdDetail = new SqlCommand("SP_UPDATE_DETALLE", con, transaction);
                    cmdDetail.CommandType = CommandType.StoredProcedure;

                    foreach (var detail in orden.ListaDetalles)
                    {
                        cmdDetail.Parameters.AddWithValue("@nro_orden", nroOrden);
                        cmdDetail.Parameters.AddWithValue("@id", detail.Id);
                        cmdDetail.Parameters.AddWithValue("@componente", detail.Componente);
                        cmdDetail.Parameters.AddWithValue("@cantidad", detail.Cantidad);
                        int affectedRow = cmdDetail.ExecuteNonQuery();
                        if (affectedRow <= 0)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }
                }

                transaction.Commit();
                return true;

            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                Console.WriteLine($"Error al actualizar la orden: {ex.Message}");
                return false;
            }
            finally
            {
                con.Close();
            }
        }
    }
}
