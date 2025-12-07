using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using school.Models;

public class Compte : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<Utilisateur> _passwordHasher;

    public Compte(ApplicationDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Utilisateur>();
    }

    // Affichage de la page de connexion/inscription
    public IActionResult Index()
    {
        return View(new Utilisateur());
    }

    // Inscription d'un nouvel utilisateur
    [HttpPost]
    public IActionResult Register(Utilisateur utilisateur)
    {
        if (ModelState.IsValid)
        {
            var existingUser = _context.Utilisateurs.FirstOrDefault(u => u.Email == utilisateur.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                return View("Index", utilisateur);
            }

            // Hash the password before saving
            utilisateur.Password = _passwordHasher.HashPassword(utilisateur, utilisateur.Password);

            _context.Utilisateurs.Add(utilisateur);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Inscription réussie. Vous pouvez maintenant vous connecter.";
            return RedirectToAction("Index");
        }

        return View("Index", utilisateur);
    }

    // Connexion
    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError(string.Empty, "Veuillez remplir tous les champs.");
            return View("Index", new Utilisateur());
        }

        var user = _context.Utilisateurs.FirstOrDefault(u => u.Email == email);
        if (user != null)
        {
            // Verify the hashed password
            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(user, user.Password, password);
            if (passwordVerificationResult == PasswordVerificationResult.Success)
            {
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                TempData["SuccessMessage"] = "Connexion réussie.";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                TempData["ErrorMessage"] = "Mot de passe incorrect.";
            }
        }
        else
        {
            TempData["ErrorMessage"] = "Aucun utilisateur trouvé avec cet email.";
        }

        return View("Index", new Utilisateur());
    }

    // Déconnexion
    [HttpPost]
    public IActionResult Logout()
    {
        // Clear the session
        HttpContext.Session.Clear();

        // Optionally, you can redirect to the login page or home page after logout
        TempData["SuccessMessage"] = "Déconnexion réussie.";
        return RedirectToAction("Index");
    }
}
