using ProduccionBack.Entities;

namespace ProduccionBack.Data.Interface
{
    public interface IOrdenRepository
    {
 
        List<OrdenProduccion> ObtenerOrdenes(DateTime? fecha,string? estado);
        bool CrearOrden(OrdenProduccion orden);
        bool UpdateOrden(OrdenProduccion orden);
        bool DeleteOrden(int id);



    }
}
