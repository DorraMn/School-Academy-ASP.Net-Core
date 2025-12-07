using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using school.Models;

using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;


namespace school.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var totalEnseignants = _context.Enseignants.Count();
            var totalSeances = _context.Seances.Count();
            var totalGroupes = _context.Groupes.Count();
            var totalEtudiants = totalGroupes * 15;
            var totalSalles = _context.Salles.Count();
            var enseignants = _context.Enseignants.ToList();

            // Répartition des séances par jour de la semaine
            var seancesParJour = _context.Seances
                .AsEnumerable() // Nécessaire pour utiliser Date.DayOfWeek
                .GroupBy(s => s.Date.DayOfWeek)
                .Select(g => new
                {
                    Jour = g.Key,
                    Nombre = g.Count()
                })
                .OrderBy(g => (int)g.Jour) // Pour respecter l'ordre des jours
                .ToList();

            // Traduction en français (ou personnalisation)
            var nomsJours = new Dictionary<DayOfWeek, string>
    {
        { DayOfWeek.Monday, "Lundi" },
        { DayOfWeek.Tuesday, "Mardi" },
        { DayOfWeek.Wednesday, "Mercredi" },
        { DayOfWeek.Thursday, "Jeudi" },
        { DayOfWeek.Friday, "Vendredi" },
        { DayOfWeek.Saturday, "Samedi" },
        { DayOfWeek.Sunday, "Dimanche" }
    };

            ViewBag.Jours = seancesParJour.Select(s => nomsJours[s.Jour]).ToList();
            ViewBag.Nombres = seancesParJour.Select(s => s.Nombre).ToList();

            ViewBag.TotalEnseignants = totalEnseignants;
            ViewBag.TotalSeances = totalSeances;
            ViewBag.TotalEtudiants = totalEtudiants;
            ViewBag.TotalSalles = totalSalles;
            ViewBag.Enseignants = enseignants;

            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
