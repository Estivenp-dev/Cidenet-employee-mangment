using Cidenet.Application.DTOs.Empleado;
using Cidenet.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cidenet.Application.Excepciones;
using System.Text.RegularExpressions;
using Cidenet.Application.Interfaces;
using System.Diagnostics.Metrics;
using Cidenet.Domain.Enums;
using Cidenet.Application.Helpers;
using Cidenet.Domain.Entidades;
using Cidenet.Application.DTOs.Common;


namespace Cidenet.Application.Servicios
{
    //Implementación del servicio de empleados
    public class EmpleadoServicio:IEmpleadoServicio
    {
        //Inyección del repositorio de empleados
        private readonly IEmpleadoRepositorio _empleadoRepositorio;

        //Constructor del servicio de empleados
        public EmpleadoServicio(IEmpleadoRepositorio empleadoRepositorio)
        {
            _empleadoRepositorio = empleadoRepositorio;
        }


        //Servicio para la creacion de empleados
        public async Task<int> CrearEmpleadoAsync(EmpleadoDTO dto)
        {
            ValidacionCreacionEmpleado(dto);

            // Verificar si ya existe un empleado con el mismo tipo y número de identificación
            bool IdentificacionExiste =
                await _empleadoRepositorio.ExistsByIdentificationAsync(
                    dto.TipoIdentificacion,
                    dto.NumeroIdentificacion
                );

            if (IdentificacionExiste)
            {
                throw new NegocioException(
                    "Ya existe un empleado con el mismo tipo y número de identificación"
                );
            }

            // Generar un correo electrónico único para el empleado
            string email = await GenerarCorreoUnicoAsync(
                    dto.PrimerNombre,
                    dto.PrimerApellido,
                    dto.Pais
                    );

            // Crear la entidad Empleado
            var empleado = new Empleado(
                dto.PrimerNombre,
                dto.OtroNombre,
                dto.PrimerApellido,
                dto.SegundoApellido,
                dto.Pais,
                dto.TipoIdentificacion,
                dto.NumeroIdentificacion,
                email,
                dto.FechaIngreso,
                dto.Area

                );

            await _empleadoRepositorio.AddAsync(empleado);
            return empleado.Id;

        }

        // Servicio para obtener la lista de empleados
        public async Task<List<ListaEmpleadosDTO>> ObtenerEmpleadosAsync()
        {
            var empleados = await _empleadoRepositorio.ObtenerTodosAsync();

            return empleados.Select(e => new ListaEmpleadosDTO
            {
                Id = e.Id,
                PrimerNombre=e.PrimerNombre.Trim(),
                OtrosNombres  = e.OtroNombre ?.Trim(),
                PrimerApellido = e.PrimerApellido.Trim(),
                SegundoApellido = e.SegundoApellido.Trim(),
                TipoIdentificacion = e.TipoIdentificacion.ToString(),
                NumeroIdentificacion = e.NumeroIdentificacion,
                CorreoElectronico = e.Email,
                Pais = e.Pais.ToString(),
                Estado = e.EstadoEmpleado.ToString()
            }).ToList();
        }

        //servicio para obtener un empleado para edicion
        public async Task<EdicionEmpleadosDTO> ObtenerEmpleadoParaEdicionAsync(int id)
        {
            var empleado = await _empleadoRepositorio.ObtenerPorIdAsync(id)
                ?? throw new NegocioException("Empleado no encontrado");

            return new EdicionEmpleadosDTO
            {
                Id = empleado.Id,
                PrimerNombre = empleado.PrimerNombre,
                OtroNombre = empleado.OtroNombre,
                PrimerApellido = empleado.PrimerApellido,
                SegundoApellido = empleado.SegundoApellido,
                Pais = empleado.Pais,
                TipoIdentificacion = empleado.TipoIdentificacion,
                NumeroIdentificacion = empleado.NumeroIdentificacion,
                FechaIngreso = empleado.FechaIngreso,
                Area = empleado.Area
            };
        }

        // Servicio para editar un empleado
        public async Task EditarEmpleadoAsync(EdicionEmpleadosDTO dto)
        {
            var empleado = await _empleadoRepositorio.ObtenerPorIdAsync(dto.Id)
                ?? throw new NegocioException("Empleado no encontrado");



            bool cambiaNombreOApellido =
                empleado.PrimerNombre != dto.PrimerNombre ||
                empleado.PrimerApellido != dto.PrimerApellido;

            empleado.ActualizarDatos(
                dto.PrimerNombre,
                dto.OtroNombre,
                dto.PrimerApellido,
                dto.SegundoApellido,
                dto.Pais!.Value,
                dto.TipoIdentificacion!.Value,
                dto.NumeroIdentificacion,
                dto.FechaIngreso,
                dto.Area!.Value
            );

            if (cambiaNombreOApellido)
            {
                var nuevoCorreo = await GenerarCorreoUnicoAsync(
                    dto.PrimerNombre,
                    dto.PrimerApellido,
                    dto.Pais!.Value
                );

                empleado.ActualizarCorreo(nuevoCorreo);
            }

            await _empleadoRepositorio.UpdateAsync(empleado);
        }

        // Servicio para eliminar un empleado
        public async Task EliminarEmpleadoAsync(int id)
        {
            var empleado = await _empleadoRepositorio.ObtenerPorIdAsync(id)
                ?? throw new NegocioException("Empleado no encontrado");

            await _empleadoRepositorio.DeleteAsync(empleado);
        }

        // Servicio para obtener empleados paginados
        public async Task<ResultadoPaginasDTO<ListaEmpleadosDTO>>
    ObtenerEmpleadosPaginadosAsync(int page)
        {
            const int pageSize = 10;

            var (empleados, total) =
                await _empleadoRepositorio.ObtenerPaginadoAsync(page, pageSize);

            var dto = empleados.Select(e => new ListaEmpleadosDTO
            {
                Id = e.Id,
                PrimerNombre = e.PrimerNombre.Trim(),
                OtrosNombres = e.OtroNombre?.Trim(),
                PrimerApellido = e.PrimerApellido.Trim(),
                SegundoApellido = e.SegundoApellido.Trim(),
                TipoIdentificacion = e.TipoIdentificacion.ToString(),
                NumeroIdentificacion = e.NumeroIdentificacion,
                CorreoElectronico = e.Email,
                Pais = e.Pais.ToString(),
                Estado = e.EstadoEmpleado.ToString()
            }).ToList();

            return new ResultadoPaginasDTO<ListaEmpleadosDTO>
            {
                Items = dto,
                Pagina = page,
                TamañoPagina = pageSize,
                TotalItems = total
            };
        }

        public async Task<ResultadoPaginasDTO<ListaEmpleadosDTO>>
    ObtenerEmpleadosFiltradosAsync(
        EmpleadoFiltroDTO filtro,
        int pagina)
        {
            const int pageSize = 10;

            var (empleados, total) =
                await _empleadoRepositorio.ObtenerPaginadoFiltradoAsync(
                    filtro, pagina, pageSize);

            var dto = empleados.Select(e => new ListaEmpleadosDTO
            {
                Id = e.Id,
                PrimerNombre = e.PrimerNombre.Trim(),
                OtrosNombres = e.OtroNombre?.Trim(),
                PrimerApellido = e.PrimerApellido.Trim(),
                SegundoApellido = e.SegundoApellido.Trim(),
                TipoIdentificacion = e.TipoIdentificacion.ToString(),
                NumeroIdentificacion = e.NumeroIdentificacion,
                CorreoElectronico = e.Email,
                Pais = e.Pais.ToString(),
                Estado = e.EstadoEmpleado.ToString()
            }).ToList();

            return new ResultadoPaginasDTO<ListaEmpleadosDTO>
            {
                Items = dto,
                Pagina = pagina,
                TamañoPagina = pageSize,
                TotalItems = total
            };
        }






        //Genera un correo unico para el empleado
        private async Task<string> GenerarCorreoUnicoAsync(
            string primerNomobre,
            string primerApellido,
            Pais pais)
        {
            string baseEmail = GeneradorEmail.GeneradorBaseEmail(
                primerNomobre,
                primerApellido,
                pais
            );

            bool existe = await _empleadoRepositorio.ExistsByEmailAsync(baseEmail);

            if (!existe)
            {
                return baseEmail;
            }

            int counter = 1;
            string newEmail;

            do
            {
                newEmail = InsertarSufijo(baseEmail, counter);
                counter++;
            }
            while (await _empleadoRepositorio.ExistsByEmailAsync(newEmail));

            return newEmail;
        }
        //Inserta un sufijo numerico antes del @ en el email
        private string InsertarSufijo(string email, int suffix)
        {
            int atIndex = email.IndexOf("@");
            return email.Insert(atIndex, $".{suffix}");
        }


        //Validaciones de negocio para la creacion de un empleado
        private void ValidacionCreacionEmpleado(EmpleadoDTO dto)
        {
            //Validaciones de negocio para la creacion de un empleado
            if (string.IsNullOrWhiteSpace(dto.PrimerNombre))
            {
                throw new NegocioException("El primer nombre es obligatorio");
            }

            // Validar longitud del primer nombre
            if (dto.PrimerNombre.Length > 20)
            {
                throw new NegocioException("El primer nombre no puede exceder 20 caracteres");
            }

            // Validar que el primer nombre solo contenga letras mayúsculas A-Z
            if (!Regex.IsMatch(dto.PrimerNombre, "^[A-Z]+$"))
            {
                throw new NegocioException("El primer nombre solo permite letras A-Z en mayúscula");
            }

            // Validaciones para el segundo nombre u otros nombres
            if (!string.IsNullOrWhiteSpace(dto.OtroNombre))
            {
                if (dto.OtroNombre.Length > 50)
                {
                    throw new NegocioException("Otros nombres no puede exceder 50 caracteres");
                }

                if (!Regex.IsMatch(dto.OtroNombre, "^[A-Z ]+$"))
                {
                    throw new NegocioException("Otros nombres solo permite letras A-Z y espacios");
                }
            }
            // Validaciones para el primer apellido
            if (string.IsNullOrWhiteSpace(dto.PrimerApellido))
            {
                throw new NegocioException("El primer apellido es obligatorio");
            }
            // Validar longitud del primer apellido
            if (dto.PrimerApellido.Length > 20)
            {
                throw new NegocioException("El primer apellido no puede exceder los 20 caracteres");
            }
            // Validar que el primer apellido solo contenga letras mayúsculas A-Z
            if (!Regex.IsMatch(dto.PrimerApellido, "^[A-Z]+$"))
            {
                throw new NegocioException("El primer apellido solo permite letras A-Z en mayúscula");
            }
            // Validaciones para el segundo apellido
            if (string.IsNullOrWhiteSpace(dto.SegundoApellido))
            {
                throw new NegocioException("El segundo apellido es obligatorio");
            }
            // Validar longitud del segundo apellido
            if (dto.SegundoApellido.Length > 20)
            {
                throw new NegocioException("El segundo apellido no puede exceder los 20 caracteres");
            }
            // Validar que el segundo apellido solo contenga letras mayúsculas A-Z
            if (!Regex.IsMatch(dto.SegundoApellido, "^[A-Z]+$"))
            {
                throw new NegocioException("El segundo apellido solo permite letras A-Z en mayúscula");
            }
            // Validaciones para el número de identificación
            if (string.IsNullOrWhiteSpace(dto.NumeroIdentificacion))
            {
                throw new NegocioException("El número de identificación es obligatorio");
            }
            // Validar longitud del número de identificación
            if (dto.NumeroIdentificacion.Length > 20)
            {
                throw new NegocioException("El número de identificación no puede exceder los 20 caracteres");
            }
            // Validar formato del número de identificación (solo letras, números y guiones)
            if (!Regex.IsMatch(dto.NumeroIdentificacion, "^[a-zA-Z0-9-]+$"))
            {
                throw new NegocioException("El número de identificación tiene un formato inválido");
            }
            // Validaciones para la fecha de ingreso
            var hoy = DateTime.UtcNow.Date;
            // La fecha de ingreso no puede ser una fecha futura
            if (dto.FechaIngreso.Date > hoy)
            {
                throw new NegocioException("La fecha de ingreso no puede ser despues de hoy");
            }
            // La fecha de ingreso no puede ser anterior a un mes desde la fecha actual
            if (dto.FechaIngreso.Date < hoy.AddMonths(-1))
            {
                throw new NegocioException("La fecha de ingreso no puede ser anterior a un mes");
            }


        }




    }
}
