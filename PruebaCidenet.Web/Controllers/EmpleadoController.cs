using Microsoft.AspNetCore.Mvc;
using Cidenet.Application.Interfaces;
using Cidenet.Application.DTOs.Empleado;
using Cidenet.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace PruebaCidenet.Web.Controllers
{
    public class EmpleadoController : Controller
    {
        // Inyección del servicio de empleados
        private readonly IEmpleadoServicio _empleadoServicio;
        // Constructor del controlador de empleados
        public EmpleadoController(IEmpleadoServicio empleadoServicio)
        {
            _empleadoServicio = empleadoServicio;
        }

        // Pantalla principal (consulta de empleados)
        public async Task<IActionResult> Index(
            EmpleadoFiltroDTO filtro,
            int page = 1)
        {
            CargarListas(); // para combos

            var result = await _empleadoServicio
                .ObtenerEmpleadosFiltradosAsync(filtro, page);

            ViewBag.Filtro = filtro;

            return View(result);
        }


        // GET: Empleado/Create
        public IActionResult Create()
        {
            CargarListas();
            return View();
        }
        // POST: Empleado/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmpleadoDTO dto)
        {

            if (!ModelState.IsValid)
            {
                Console.WriteLine("MODELSTATE INVALIDO");
                CargarListas();
                return View(dto);
            }

            try
            {
                await _empleadoServicio.CrearEmpleadoAsync(dto);
                Console.WriteLine("SERVICIO EJECUTADO");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                CargarListas();
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        // Cargar listas para vistas
        private void CargarListas()
        {
            ViewBag.Paises = Enum.GetValues(typeof(Pais))
                .Cast<Pais>()
                .Select(p => new SelectListItem
                {
                    Value = ((int)p).ToString(),
                    Text = p.ToString()
                })
                .ToList();

            ViewBag.TiposIdentificacion = Enum.GetValues(typeof(TipoIdentificacion))
                .Cast<TipoIdentificacion>()
                .Select(t => new SelectListItem
                {
                    Value = ((int)t).ToString(),
                    Text = t.ToString()
                })
                .ToList();

            ViewBag.Areas = Enum.GetValues(typeof(Area))
                .Cast<Area>()
                .Select(a => new SelectListItem
                {
                    Value = ((int)a).ToString(),
                    Text = a.ToString()
                })
                .ToList();
        }

        // GET: Empleado/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _empleadoServicio.ObtenerEmpleadoParaEdicionAsync(id);
            CargarListas();
            return View("EdicionEmpleado", dto);
        }
        // POST: Empleado/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EdicionEmpleadosDTO dto)
        {
            if (!ModelState.IsValid)
            {
                CargarListas();
                return View(dto);
            }

            try
            {
                await _empleadoServicio.EditarEmpleadoAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                CargarListas();
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }
        // GET: Empleado/Delete/
        public async Task<IActionResult> Delete(int id)
        {
            var empleado = await _empleadoServicio.ObtenerEmpleadoParaEdicionAsync(id);
            return View(empleado);
        }
        // POST: Empleado/Delete/
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _empleadoServicio.EliminarEmpleadoAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }





    }
}
