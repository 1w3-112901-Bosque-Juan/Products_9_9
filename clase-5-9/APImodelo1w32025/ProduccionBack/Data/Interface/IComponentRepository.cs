using ProduccionBack.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBack.Data.Interface
{
    public interface IComponentRepository
    {
        List<Componente>? ObtenerComponentes();
    }
}
