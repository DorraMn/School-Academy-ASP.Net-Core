using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using school.Models;

namespace school.Controllers
{
    public class SeancesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SeancesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Seances
        public async Task<IActionResult> Index(int? groupeId, int? enseignantId)
        {
            ViewData["GroupeId"] = new SelectList(_context.Groupes, "Id", "Nom", groupeId);
            ViewData["EnseignantId"] = new SelectList(_context.Enseignants, "Id", "Nom", enseignantId);

            var seancesQuery = _context.Seances
                .Include(s => s.Enseignant)
                .Include(s => s.Groupe)
                .Include(s => s.Matiere)
                .Include(s => s.Salle)
                .AsQueryable();

            if (groupeId.HasValue)
                seancesQuery = seancesQuery.Where(s => s.GroupeId == groupeId.Value);

            if (enseignantId.HasValue)
                seancesQuery = seancesQuery.Where(s => s.EnseignantId == enseignantId.Value);

            var seances = await seancesQuery.ToListAsync();
            return View(seances);
        }

        // GET: Seances/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var seance = await _context.Seances
                .Include(s => s.Enseignant)
                .Include(s => s.Groupe)
                .Include(s => s.Matiere)
                .Include(s => s.Salle)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (seance == null) return NotFound();

            return View(seance);
        }

        // GET: Seances/Create
        public IActionResult Create(DateTime? date, string horaire, int? groupeId, int? enseignantId)
        {
            var seance = new Seance();

            if (date.HasValue)
                seance.Date = date.Value;

            if (!string.IsNullOrEmpty(horaire))
                seance.Horaire = horaire;

            if (groupeId.HasValue)
                seance.GroupeId = groupeId.Value;

            if (enseignantId.HasValue)
                seance.EnseignantId = enseignantId.Value;

            // Initialiser les ressources disponibles
            var sallesDisponibles = _context.Salles.AsQueryable();
            var enseignantsDisponibles = _context.Enseignants.AsQueryable();
            var groupesDisponibles = _context.Groupes.AsQueryable();

            if (date.HasValue && !string.IsNullOrEmpty(horaire))
            {
                var sallesOccupees = _context.Seances
                    .Where(s => s.Date == date && s.Horaire == horaire)
                    .Select(s => s.SalleId);

                var enseignantsOccupes = _context.Seances
                    .Where(s => s.Date == date && s.Horaire == horaire)
                    .Select(s => s.EnseignantId);

                var groupesOccupes = _context.Seances
                    .Where(s => s.Date == date && s.Horaire == horaire)
                    .Select(s => s.GroupeId);

                sallesDisponibles = sallesDisponibles.Where(s => !sallesOccupees.Contains(s.Id));
                enseignantsDisponibles = enseignantsDisponibles.Where(e => !enseignantsOccupes.Contains(e.Id));
                groupesDisponibles = groupesDisponibles.Where(g => !groupesOccupes.Contains(g.Id));
            }

            ViewBag.SalleId = new SelectList(sallesDisponibles.ToList(), "Id", "Num");
            ViewBag.EnseignantId = new SelectList(enseignantsDisponibles.ToList(), "Id", "Nom", seance.EnseignantId);
            ViewBag.GroupeId = new SelectList(groupesDisponibles.ToList(), "Id", "Nom", seance.GroupeId);
            ViewBag.MatiereId = new SelectList(_context.Matieres, "Id", "Intitule");

            return View(seance);
        }

        // POST: Seances/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Date,Horaire,GroupeId,EnseignantId,MatiereId,SalleId")] Seance seance)
        {
            if (ModelState.IsValid)
            {
                var existingSeanceForRoom = await _context.Seances
                    .FirstOrDefaultAsync(s => s.SalleId == seance.SalleId && s.Date == seance.Date && s.Horaire == seance.Horaire);

                if (existingSeanceForRoom != null)
                    ModelState.AddModelError("", "La salle est déjà réservée à cette date et heure.");

                var existingSeanceForGroup = await _context.Seances
                    .FirstOrDefaultAsync(s => s.GroupeId == seance.GroupeId && s.Date == seance.Date && s.Horaire == seance.Horaire);

                if (existingSeanceForGroup != null)
                    ModelState.AddModelError("", "Une séance existe déjà pour ce groupe à cette date et heure.");

                var existingSeanceForTeacher = await _context.Seances
                    .FirstOrDefaultAsync(s => s.EnseignantId == seance.EnseignantId && s.Date == seance.Date && s.Horaire == seance.Horaire);

                if (existingSeanceForTeacher != null)
                    ModelState.AddModelError("", "L'enseignant n'est pas disponible à cette date et heure.");

                if (!ModelState.IsValid)
                {
                    ViewData["EnseignantId"] = new SelectList(_context.Enseignants, "Id", "Nom", seance.EnseignantId);
                    ViewData["GroupeId"] = new SelectList(_context.Groupes, "Id", "Nom", seance.GroupeId);
                    ViewData["MatiereId"] = new SelectList(_context.Matieres, "Id", "Intitule", seance.MatiereId);
                    ViewData["SalleId"] = new SelectList(_context.Salles, "Id", "Num", seance.SalleId);
                    return View(seance);
                }

                _context.Add(seance);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "La séance a été créée avec succès.";

                return RedirectToAction("Index", new
                {
                    groupeId = seance.GroupeId,
                    enseignantId = seance.EnseignantId
                });
            }

            ViewData["EnseignantId"] = new SelectList(_context.Enseignants, "Id", "Nom", seance.EnseignantId);
            ViewData["GroupeId"] = new SelectList(_context.Groupes, "Id", "Nom", seance.GroupeId);
            ViewData["MatiereId"] = new SelectList(_context.Matieres, "Id", "Intitule", seance.MatiereId);
            ViewData["SalleId"] = new SelectList(_context.Salles, "Id", "Num", seance.SalleId);
            return View(seance);
        }

        // GET: Seances/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var seance = await _context.Seances.FindAsync(id);
            if (seance == null) return NotFound();

            ViewData["EnseignantId"] = new SelectList(_context.Enseignants, "Id", "Nom", seance.EnseignantId);
            ViewData["GroupeId"] = new SelectList(_context.Groupes, "Id", "Nom", seance.GroupeId);
            ViewData["MatiereId"] = new SelectList(_context.Matieres, "Id", "Intitule", seance.MatiereId);
            ViewData["SalleId"] = new SelectList(_context.Salles, "Id", "Num", seance.SalleId);

            return View(seance);
        }

        // POST: Seances/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Date,Horaire,GroupeId,EnseignantId,MatiereId,SalleId")] Seance seance)
        {
            if (id != seance.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(seance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SeanceExists(seance.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(seance);
        }

        // GET: Seances/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var seance = await _context.Seances
                .Include(s => s.Enseignant)
                .Include(s => s.Groupe)
                .Include(s => s.Matiere)
                .Include(s => s.Salle)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (seance == null) return NotFound();

            return View(seance);
        }

        // POST: Seances/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var seance = await _context.Seances.FindAsync(id);
            if (seance != null)
                _context.Seances.Remove(seance);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SeanceExists(int id)
        {
            return _context.Seances.Any(e => e.Id == id);
        }
    }
}
