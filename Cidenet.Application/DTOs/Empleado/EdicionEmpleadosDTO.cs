using Cidenet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.Application.DTOs.Empleado
{
    public class EdicionEmpleadosDTO
    {
        //Atributos del empleado que se va a editar
        [Required]
        public int Id { get; set; }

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

        public TipoIdentificacion? TipoIdentificacion { get; set; }
        [Required(ErrorMessage = "El número de identificación es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        [RegularExpression("^[a-zA-Z0-9-]+$", ErrorMessage = "El número de identificación tiene un formato inválido")]
        public string NumeroIdentificacion { get; set; }
        [Required]
        public Pais? Pais { get; set; }
        [Required]
        public Area? Area { get; set; }

        [Required(ErrorMessage = "La fecha no puede estar vacía")]
        [DataType(DataType.Date)]
        public DateTime FechaIngreso { get; set; }


    }
}
