using Cidenet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.Domain.Entidades
{/*Se hacen los metodos de modoificacion aqui para que solo el dominio pueda cambiarlos, igual que los atributos del objeto empleados.
  Asegurando integridad en el sistema, cumplimiento de reglas del negocio, mantenibilidad y escalabilidad*/


    //Clase empleado
    public class Empleado
    {
        //Atributos del empleado
        public int Id { get; private set; }

        public string PrimerNombre { get; private set; } = null!;
        public string? OtroNombre { get; private set; }
        public string PrimerApellido { get; private set; } = null!;
        public string SegundoApellido { get; private set; } = null!;

        public Pais Pais { get; private set; }
        public TipoIdentificacion TipoIdentificacion { get; private set; }
        public string NumeroIdentificacion { get; private set; } = null!;

        public string Email { get; private set; } = null!;

        public DateTime FechaIngreso { get; private set; }
        public Area Area { get; private set; }

        public EmpleadoActivo EstadoEmpleado { get; private set; }

        public DateTime CreadoEn { get; private set; }
        public DateTime? EditadoEn { get; private set; }

        protected Empleado() { } //Constructor para el entity EF Core


        //Constructor modelo empleado
        public Empleado(
               //Asignacion de parametros
               string primerNombre,
               string? otroNombre,
               string primerApellido,
               string segundoApellido,
               Pais pais,
               TipoIdentificacion tipoIdentificacion,
               string numeroIdentificacion,
               string email,
               DateTime fechaIngreso,
               Area area)
        {
            //Asignacion de atributos
            PrimerNombre = primerNombre;
            OtroNombre = otroNombre;
            PrimerApellido = primerApellido;
            SegundoApellido = segundoApellido;
            Pais = pais;
            TipoIdentificacion = tipoIdentificacion;
            NumeroIdentificacion= numeroIdentificacion;
            Email = email;
            FechaIngreso = fechaIngreso;
            Area = area;

            EstadoEmpleado = EmpleadoActivo.Activo;
            CreadoEn = DateTime.UtcNow;
        }

        public void ActualizarDatos(
            string primerNombre,
            string? otroNombre,
            string primerApellido,
            string segundoApellido,
            Pais pais,
            TipoIdentificacion tipoIdentificacion,
            string numeroIdentificacion,
            DateTime fechaIngreso,
            Area area)
        {
            PrimerNombre = primerNombre;
            OtroNombre = string.IsNullOrWhiteSpace(otroNombre) ? null : otroNombre;
            PrimerApellido = primerApellido;
            SegundoApellido = segundoApellido;
            Pais = pais;
            TipoIdentificacion = tipoIdentificacion;
            NumeroIdentificacion = numeroIdentificacion;
            FechaIngreso = fechaIngreso;
            Area = area;
        }

        public void ActualizarCorreo(string nuevoCorreo)
        {
          Email = nuevoCorreo;
        }





    }
}
