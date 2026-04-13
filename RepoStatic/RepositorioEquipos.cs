using MantenedorEquipos.clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MantenedorEquipos.RepoStatic
{
    //esta se reemplaza por las llamada a ef, solo funciona para las vista en runtime
    public static class RepositorioEquipos
    {
        public static List<Equipo> ListaEquipos { get; set; } = new List<Equipo>();
    }
}
