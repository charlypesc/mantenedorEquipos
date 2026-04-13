using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MantenedorEquipos.clases
{
    public class Equipo
    {
        public string NombreEquipo { get; set; } = string.Empty;
        public int CantidadJugadores { get; set; }
        public string NombreDT { get; set; } = string.Empty;
        public string TipoEquipo { get; set; } = string.Empty;
        public string CapitanEquipo { get; set; } = string.Empty;
        public bool TieneSub21 { get; set; }
    
     public Equipo(string nombreEquipo, int cantidadJugadores, string nombreDT, string tipoEquipo, string capitanEquipo, bool tieneSub21)
        {
            NombreEquipo = nombreEquipo;
            CantidadJugadores = cantidadJugadores;
            NombreDT = nombreDT;
            TipoEquipo = tipoEquipo;
            CapitanEquipo = capitanEquipo;
            TieneSub21 = tieneSub21;
        }

        // Constructor vacío
        public Equipo() { }
    }


}
