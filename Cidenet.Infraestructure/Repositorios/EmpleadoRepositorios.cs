using Cidenet.Application.Interfaces;
using Cidenet.Infraestructure.Persistencia.Context;
using Cidenet.Domain.Entidades;
using Cidenet.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Cidenet.Application.DTOs.Empleado;

namespace Cidenet.Infrastructure.repositorios
{
    public class EmpleadoRepositorio : IEmpleadoRepositorio
    {
        private readonly CidenetDbContext _context;

        public EmpleadoRepositorio(CidenetDbContext context)
        {
            _context = context;
        }

        //servicio que verifica si existe un empleado por tipo y número de identificación
        public async Task<bool> ExistsByIdentificationAsync(
            TipoIdentificacion tipo,
             string numero)
        {
            return await _context.Empleados.AnyAsync(e =>
                e.TipoIdentificacion == tipo &&
                e.NumeroIdentificacion == numero
            );
        }

        // servicio que verifica si existe un empleado por email
        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Empleados.AnyAsync(e =>
                e.Email== email
            );
        }

        // servicio que agrega un empleado de manera asincrona
        public async Task AddAsync(Empleado empleado)
        {
            await _context.Empleados.AddAsync(empleado);
            await _context.SaveChangesAsync();
        }

        //servicio que obtiene un empleado por id
        public async Task<Empleado?> GetByIdAsync(int id)
        {
            return await _context.Empleados
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        // servicio que actualiza un empleado de manera asincrona
        public async Task UpdateAsync(Empleado empleado)
        {
            _context.Empleados.Update(empleado);
            await _context.SaveChangesAsync();
        }

        //servicio que elimina un empleado de manera asincrona
        public async Task DeleteAsync(Empleado empleado)
        {
            _context.Empleados.Remove(empleado);
            await _context.SaveChangesAsync();
        }

        // servicio que lista todos los empleados
        public async Task<List<Empleado>> ObtenerTodosAsync()
        {
            return await _context.Empleados
                .OrderBy(e => e.PrimerApellido)
                .ThenBy(e => e.PrimerNombre)
                .ToListAsync();
        }

        // servicio para obtener empleado por id
        public async Task<Empleado?> ObtenerPorIdAsync(int id)
        {
            return await _context.Empleados.FindAsync(id);
        }
        // servicio para obtener empleados paginados
        public async Task<(List<Empleado> empleados, int total)>
            ObtenerPaginadoAsync(int pagina, int tamañoPagina)
        {
            var query = _context.Empleados.AsQueryable();

            int total = await query.CountAsync();

            var empleados = await query
                .OrderBy(e => e.PrimerApellido)
                .ThenBy(e => e.PrimerNombre)
                .Skip((pagina - 1) * tamañoPagina)
                .Take(tamañoPagina)
                .ToListAsync();

            return (empleados, total);
        }

        // servicio para obtener empleados paginados y filtrados
        public async Task<(List<Empleado> empleados, int total)>
        ObtenerPaginadoFiltradoAsync(
        EmpleadoFiltroDTO filtro,
        int page,
        int pageSize)
        {
            var query = _context.Empleados.AsQueryable();

            // Aplicar filtros
            if (!string.IsNullOrWhiteSpace(filtro.PrimerNombre))
                query = query.Where(e =>
                    e.PrimerNombre.Contains(filtro.PrimerNombre));

            if (!string.IsNullOrWhiteSpace(filtro.OtrosNombres))
                query = query.Where(e =>
                    e.OtroNombre != null &&
                    e.OtroNombre.Contains(filtro.OtrosNombres));

            if (!string.IsNullOrWhiteSpace(filtro.PrimerApellido))
                query = query.Where(e =>
                    e.PrimerApellido.Contains(filtro.PrimerApellido));

            if (!string.IsNullOrWhiteSpace(filtro.SegundoApellido))
                query = query.Where(e =>
                    e.SegundoApellido.Contains(filtro.SegundoApellido));

            if (filtro.TipoIdentificacion.HasValue)
                query = query.Where(e =>
                    e.TipoIdentificacion == filtro.TipoIdentificacion.Value);

            if (!string.IsNullOrWhiteSpace(filtro.NumeroIdentificacion))
                query = query.Where(e =>
                    e.NumeroIdentificacion.Contains(filtro.NumeroIdentificacion));

            if (filtro.Pais.HasValue)
                query = query.Where(e =>
                    e.Pais == filtro.Pais.Value);

            if (!string.IsNullOrWhiteSpace(filtro.CorreoElectronico))
                query = query.Where(e =>
                    e.Email.Contains(filtro.CorreoElectronico));

            if (filtro.empleadoActivo.HasValue)
                query = query.Where(e =>
                    e.EstadoEmpleado == filtro.empleadoActivo.Value);

            int total = await query.CountAsync();

            var empleados = await query
                .OrderBy(e => e.PrimerApellido)
                .ThenBy(e => e.PrimerNombre)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (empleados, total);
        }









    }
}
