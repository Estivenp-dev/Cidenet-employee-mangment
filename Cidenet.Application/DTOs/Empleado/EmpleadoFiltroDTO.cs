using Cidenet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.Application.DTOs.Empleado
{
    // DTO para filtrar empleados
    public class EmpleadoFiltroDTO
    {

        public string? PrimerNombre { get; set; }
        public string? OtrosNombres { get; set; }
        public string? PrimerApellido { get; set; }
        public string? SegundoApellido { get; set; }

        public TipoIdentificacion? TipoIdentificacion { get; set; }
        public string? NumeroIdentificacion { get; set; }

        public Pais? Pais { get; set; }
        public string? CorreoElectronico { get; set; }
        public EmpleadoActivo ? empleadoActivo  { get; set; }
    }
}
