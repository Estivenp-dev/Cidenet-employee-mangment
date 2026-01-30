using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cidenet.Domain.Entidades;

namespace Cidenet.Infraestructure.Persistencia.Context
{
    //Clase contexto de la base de datos
    public class CidenetDbContext : DbContext
    {
        //Constructor que recibe las opciones de configuración del contexto
        public CidenetDbContext(DbContextOptions<CidenetDbContext> options)
            : base(options)
        {
        }
        //Propiedad DbSet para la entidad Empleado
        public DbSet<Empleado> Empleados => Set<Empleado>();

        //se empieza a mapear las entidades
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CidenetDbContext).Assembly);
        }


    }
}
