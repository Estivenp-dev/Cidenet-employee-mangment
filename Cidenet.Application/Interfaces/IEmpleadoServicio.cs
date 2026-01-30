using Cidenet.Application.DTOs.Common;
using Cidenet.Application.DTOs.Empleado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.Application.Interfaces
{
    //Interfaz del servicio de empleados
    public interface IEmpleadoServicio
    {
        //Contrato para la creacion de empleados
        Task<int> CrearEmpleadoAsync(EmpleadoDTO dto);
        // Contrato para obtener la lista de empleados
        public Task<List<ListaEmpleadosDTO>> ObtenerEmpleadosAsync();

        //Contrato para obtener un empleado para edicion
        Task<EdicionEmpleadosDTO> ObtenerEmpleadoParaEdicionAsync(int id);
        Task EditarEmpleadoAsync(EdicionEmpleadosDTO dto);
        //Contrato para eliminar un empleado
        Task EliminarEmpleadoAsync(int id);

        // Contrato para obtener empleados paginados
        Task<ResultadoPaginasDTO<ListaEmpleadosDTO>>
        ObtenerEmpleadosPaginadosAsync(int pagina);
        // Contrato para obtener empleados paginados y filtrados
        Task<ResultadoPaginasDTO<ListaEmpleadosDTO>>
         ObtenerEmpleadosFiltradosAsync(
        EmpleadoFiltroDTO filtro,
        int pagina
    );


    }
}
