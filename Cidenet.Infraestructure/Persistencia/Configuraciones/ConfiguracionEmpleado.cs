using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cidenet.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cidenet.Infraestructure.Persistencia.Configuraciones
{
    //Aquí se mapea la entidad empleados, con la configuracion de sus propiedades, restricciones y validaciones

    //Clase de configuración para la entidad Empleado
    public class ConfiguracionEmpleado: IEntityTypeConfiguration<Empleado>
    {
        //Método para configurar la entidad Empleado
        public void Configure(EntityTypeBuilder<Empleado> builder)
        {
            //Mapeo de la tabla Empleados
            builder.ToTable("Empleados");

            //Definición de la clave primaria
            builder.HasKey(e => e.Id);

            //Configuración de las propiedades
            builder.Property(e => e.PrimerNombre)
                .IsRequired()
                .HasMaxLength(20);
            
            builder.Property(e => e.PrimerApellido)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(e => e.SegundoApellido)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(e => e.OtroNombre)
                .HasMaxLength(50);

            builder.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(300);

            //Índice único para la propiedad Email
            builder.HasIndex(e => e.Email)
                .IsUnique();

            builder.Property(e => e.NumeroIdentificacion)
                .IsRequired()
                .HasMaxLength(20);

            //Índice único compuesto para TipoIdentificacion y NumeroIdentificacion, no pueden existir 2 empleados con la misma identificacion
            builder.HasIndex(e => new { e.TipoIdentificacion, e.NumeroIdentificacion})
                .IsUnique();

            //Configuración de las propiedades enumeradas con conversión a entero
            builder.Property(e => e.Pais)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(e => e.TipoIdentificacion)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(e => e.EstadoEmpleado)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(e => e.Area)
                .IsRequired()
                .HasConversion<int>();

            //Configuración de las propiedades de fecha
            builder.Property(e => e.FechaIngreso)
                .IsRequired();

            builder.Property(e => e.CreadoEn)
                .IsRequired();

            builder.Property(e => e.EditadoEn);



        }
    }
}
