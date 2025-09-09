using ProduccionBack.Data.Interface;
using ProduccionBack.Data.Repository;
using ProduccionBack.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBack.Services.ComponentService
{
    public class ComponentService : IComponentService
    {
        private IComponentRepository _ComponenteRepository;

        public  ComponentService()
        {
            _ComponenteRepository = new ComponentRepository();
        }
        public List<Componente>? ConsultarComponentes()
        {
            return _ComponenteRepository.ObtenerComponentes();
        }
    }
}
