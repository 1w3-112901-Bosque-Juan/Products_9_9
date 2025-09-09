using ProduccionBack.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBack.Services.ComponentService
{
    public interface IComponentService
    {
        List<Componente> ConsultarComponentes();

    }
}
