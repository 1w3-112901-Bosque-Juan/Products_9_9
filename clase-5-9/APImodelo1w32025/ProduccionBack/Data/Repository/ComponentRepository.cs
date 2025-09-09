using ProduccionBack.Data.Helper;
using ProduccionBack.Data.Interface;
using ProduccionBack.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBack.Data.Repository
{
    public class ComponentRepository : IComponentRepository
    {
        public List<Componente>? ObtenerComponentes()
        {
            DataTable tabla = DBHelper.GetInstancia().Consultar("SP_CONSULTAR_COMPONENTES");
            List<Componente> lista = new List<Componente>();

            foreach (DataRow row in tabla.Rows)
            {
                int cod = int.Parse(row["codigo"].ToString());
                string? nombre = row["nombre"].ToString();
                Componente component = new Componente(cod, nombre);
                lista.Add(component);
            }

            return lista;
        }
    }
}
