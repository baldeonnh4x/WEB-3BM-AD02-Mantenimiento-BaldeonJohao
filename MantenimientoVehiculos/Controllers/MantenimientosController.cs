using MantenimientoVehiculos.Models;
using MantenimientoVehiculos.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MantenimientoVehiculos.Controllers;

public class MantenimientosController : Controller
{
    private readonly IMantenimientoService _service;

    public MantenimientosController(IMantenimientoService service)
    {
        _service = service;
    }

    // GET: /Mantenimientos
    public IActionResult Index()
    {
        var lista = _service.ObtenerTodos();
        return View(lista);
    }

    // GET: /Mantenimientos/Create
    [HttpGet]
    public IActionResult Create()
    {
        CargarCombos();
        return View(new Mantenimiento { Fecha = DateTime.Today, Hora = DateTime.Now.TimeOfDay, Estado = "Pendiente" });
    }

    // POST: /Mantenimientos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Mantenimiento model)
    {
        var (ok, mensaje) = _service.Crear(model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, mensaje);
            CargarCombos(model.IdVehiculo, model.IdTipoMantenimiento);
            return View(model);
        }
        TempData["Exito"] = mensaje;
        return RedirectToAction(nameof(Index));
    }

    // GET: /Mantenimientos/Edit/5
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var m = _service.ObtenerPorId(id);
        if (m is null) return NotFound();
        CargarCombos(m.IdVehiculo, m.IdTipoMantenimiento);
        return View(m);
    }

    // POST: /Mantenimientos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Mantenimiento model)
    {
        var (ok, mensaje) = _service.Actualizar(model);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, mensaje);
            CargarCombos(model.IdVehiculo, model.IdTipoMantenimiento);
            return View(model);
        }
        TempData["Exito"] = mensaje;
        return RedirectToAction(nameof(Index));
    }

    // POST: /Mantenimientos/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var (ok, mensaje) = _service.Eliminar(id);
        TempData[ok ? "Exito" : "Error"] = mensaje;
        return RedirectToAction(nameof(Index));
    }

    // Método auxiliar para llenar los combos desde la BD
    private void CargarCombos(int? idVehiculo = null, int? idTipo = null)
    {
        var vehiculos = _service.ObtenerVehiculos()
            .Select(v => new { v.Id, Texto = $"{v.Placa} - {v.Marca} {v.Modelo}" });
        ViewBag.Vehiculos = new SelectList(vehiculos, "Id", "Texto", idVehiculo);

        var tipos = _service.ObtenerTipos()
            .Select(t => new { t.Id, t.Nombre });
        ViewBag.Tipos = new SelectList(tipos, "Id", "Nombre", idTipo);

        ViewBag.Estados = new SelectList(new[]
        { "Pendiente", "En Proceso", "Finalizado", "Cancelado" });
    }
}