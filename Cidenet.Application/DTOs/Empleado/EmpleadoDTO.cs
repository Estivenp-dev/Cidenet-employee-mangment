using Cidenet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.Application.DTOs.Empleado
{
    //DTO empleado, transporte de datos entre capas, sin logica de negocio ni datos sensibles
    public class EmpleadoDTO
    {
        //Atributos del empleado que se van a transferir
        // Validaciones de datos usando Data Annotations
        [Required(ErrorMessage = "El primer nombre es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        [RegularExpression("^[A-Z]+$", ErrorMessage = "Solo letras A-Z en mayúscula")]
        public string PrimerNombre { get; set; }
        // Segundo nombre es opcional, igual validaciones
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        [RegularExpression("^[A-Z ]+$", ErrorMessage = "Solo letras A-Z y espacios")]
        public string? OtroNombre { get; set; }
        // Primer apellido obligatorio, mismas validaciones
        [Required(ErrorMessage = "El primer apellido es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        [RegularExpression("^[A-Z]+$", ErrorMessage = "Solo letras A-Z y espacios")]
        public string PrimerApellido { get; set; }
        //
        [Required(ErrorMessage = "El primer nombre es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        [RegularExpression("^[A-Z]+$", ErrorMessage = "Solo letras A-Z en mayúscula")]
        public string SegundoApellido { get; set; }

        public TipoIdentificacion TipoIdentificacion{ get; set; }
        [Required(ErrorMessage = "El número de identificación es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        [RegularExpression("^[a-zA-Z0-9-]+$", ErrorMessage = "El número de identificación tiene un formato inválido")]
        public string NumeroIdentificacion { get; set; }

        public Pais Pais { get; set; }
        public Area Area { get; set; }

        [Required (ErrorMessage = "La fecha no puede estar vacía")]
        [DataType(DataType.Date)]
        public DateTime FechaIngreso{ get; set; }


    }
}
