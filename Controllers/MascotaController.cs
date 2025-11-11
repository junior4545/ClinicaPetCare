using Microsoft.AspNetCore.Mvc;
using ClinicaPetCare.Models;
using System.Collections.Generic;
using System.Linq;

namespace ClinicaPetCare.Controllers
{
    public class MascotaController : Controller
    {
        private static List<Mascota> mascotas = new List<Mascota>();

        public IActionResult Index()
        {
            return View(mascotas);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Mascota m)
        {
            if (!ModelState.IsValid)
            {
                return View(m);
            }

            m.Id = mascotas.Count > 0 ? mascotas.Max(x => x.Id) + 1 : 1;
            mascotas.Add(m);
            return RedirectToAction("Index");
        }

        public IActionResult Editar(int id)
        {
            var mascota = mascotas.FirstOrDefault(x => x.Id == id);
            if (mascota == null) return NotFound();
            return View(mascota);
        }

        [HttpPost]
        public IActionResult Editar(Mascota m)
        {
            if (!ModelState.IsValid)
            {
                return View(m);
            }

            var mascota = mascotas.FirstOrDefault(x => x.Id == m.Id);
            if (mascota != null)
            {
                mascota.Nombre = m.Nombre;
                mascota.Especie = m.Especie;
                mascota.Sexo = m.Sexo;
                mascota.Raza = m.Raza;
                mascota.Edad = m.Edad;
                mascota.NombreDueno = m.NombreDueno;
                mascota.Telefono = m.Telefono;
                mascota.FechaIngreso = m.FechaIngreso;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Detalles(int id)
        {
            var mascota = mascotas.FirstOrDefault(x => x.Id == id);
            if (mascota == null) return NotFound();
            return View(mascota);
        }

        public IActionResult Eliminar(int id)
        {
            var mascota = mascotas.FirstOrDefault(x => x.Id == id);
            if (mascota != null) mascotas.Remove(mascota);
            return RedirectToAction("Index");
        }
    }
}
