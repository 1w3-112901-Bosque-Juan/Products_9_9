using ProduccionBack.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBack.Services.ProductionService
{
    public interface IProduccionService
    {
        bool RegistrarProduccion(OrdenProduccion orden);

        bool DeleteProduction(int id);
        List<OrdenProduccion> ConsultarOrdenes(DateTime? fecha, string? estado);
    }
}
