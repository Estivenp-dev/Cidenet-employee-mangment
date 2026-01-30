using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cidenet.Domain.Entidades;
using Cidenet.Domain.Enums;
using Cidenet.Application.DTOs.Empleado;

namespace Cidenet.Application.Interfaces
{
    //Repositorio de empleados
    public interface IEmpleadoRepositorio
    {
        //Contrato que verifica si existe un empleado por tipo y numero de identificacion
        Task<bool> ExistsByIdentificationAsync(
           TipoIdentificacion tipo,
           string numeroIdentificacion
       );

        //contrato que Verifica si existe un empleado por email
        Task<bool> ExistsByEmailAsync(string email);

        //contrato que Agrega un empleado de manera asincrona
        Task AddAsync(Empleado empleado);

       //contrato para listar un ibjeto de tipo empleado
        Task<Empleado?> GetByIdAsync(int id);
       //contrato para actualizar empleado
        Task UpdateAsync(Empleado empleado);
        //contrato para eliminar empleado
        Task DeleteAsync(Empleado empleado);
        //contrato para obtener todos los empleados
        Task<List<Empleado>> ObtenerTodosAsync();

        // contrato para obtener empleado por id
        Task<Empleado?> ObtenerPorIdAsync(int id);

        // contrato para obtener empleados paginados
        Task<(List<Empleado> empleados, int total)>
        ObtenerPaginadoAsync(int pagina, int tamañopagina);

        // contrato para obtener empleados paginados y filtrados
        Task<(List<Empleado> empleados, int total)>
            ObtenerPaginadoFiltradoAsync(
            EmpleadoFiltroDTO filtro,
            int page,
            int pageSize
    );







    }
}
