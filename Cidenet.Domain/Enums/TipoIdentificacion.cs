using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.Domain.Enums
{
    /*Enums para aplicar responsabilidad única, mejorar legibilidad, facilitar mantenimiento 
     y evitar conflictos en control de versiones*/

    public enum TipoIdentificacion
    {
        CedulaCiudadania = 1,
        CedulaExtranjeria = 2,
        Pasaporte = 3,
        PermisoEspecial = 4

    }
}
