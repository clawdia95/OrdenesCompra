using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using OrdenesCompras.Extensions;
using OrdenesCompras.Models;

namespace OrdenesCompras.Controllers
{
    public class OrdenDeCompraController : Controller
    {
        private const string SessionKey = "OrdenesCompras";

        
        private List<OrdenDeCompra> ObtenerListaDesdeSesion()
        {
            var lista = HttpContext.Session.GetObjectFromJson<List<OrdenDeCompra>>(SessionKey);
            if (lista == null)
            {
                lista = new List<OrdenDeCompra>();
                HttpContext.Session.SetObjectAsJson(SessionKey, lista);
            }
            return lista;
        }

        private void GuardarListaEnSesion(List<OrdenDeCompra> lista)
        {
            HttpContext.Session.SetObjectAsJson(SessionKey, lista);
        }

        
        public IActionResult Index()
        {
            var lista = ObtenerListaDesdeSesion();
            return View(lista); 
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OrdenDeCompra orden)
        {
            if (!ModelState.IsValid)
                return View(orden);

            var lista = ObtenerListaDesdeSesion();
            orden.Id = lista.Any() ? lista.Max(o => o.Id) + 1 : 1;
            lista.Add(orden);
            GuardarListaEnSesion(lista);

            TempData["Success"] = "Orden creada correctamente.";
            return RedirectToAction(nameof(Index));
        }

       
        public IActionResult Edit(int id)
        {
            var lista = ObtenerListaDesdeSesion();
            var orden = lista.FirstOrDefault(o => o.Id == id);
            if (orden == null) return NotFound();
            return View(orden);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(OrdenDeCompra orden)
        {
            if (!ModelState.IsValid)
                return View(orden);

            var lista = ObtenerListaDesdeSesion();
            var existing = lista.FirstOrDefault(o => o.Id == orden.Id);
            if (existing == null) return NotFound();

            existing.NumeroDeOrden = orden.NumeroDeOrden;
            existing.Fecha = orden.Fecha;
            existing.Proveedor = orden.Proveedor;
            existing.MontoTotal = orden.MontoTotal;

            GuardarListaEnSesion(lista);

            TempData["Success"] = "Orden actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

      
        public IActionResult Delete(int id)
        {
            var lista = ObtenerListaDesdeSesion();
            var orden = lista.FirstOrDefault(o => o.Id == id);
            if (orden == null) return NotFound();

            lista.Remove(orden);
            GuardarListaEnSesion(lista);

            TempData["Success"] = "Orden eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
