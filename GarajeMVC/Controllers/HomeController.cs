using System.Diagnostics;
using GarajeMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GarajeMVC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var miGaraje = new Garaje(
                numeroGaraje: 1,
                descripcion: "Maryi Julissa Pavon Corea",
                capacidad:10,
                espaciosOcupados: 0
            );

            miGaraje.IngresarAuto(new Auto(1, "Toyota", "ABC-123"));
            miGaraje.IngresarAuto(new Auto(2, "Honda", "XYZ-789"));
            miGaraje.IngresarAuto(new Auto(3, "Nissan", "HND-9012"));

            return View(miGaraje);
        }
    }
}