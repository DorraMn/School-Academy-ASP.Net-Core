using Microsoft.EntityFrameworkCore.Metadata.Internal;
namespace school.Models
{
    public class Seance
    {
     
            public int Id { get; set; }

            // Date de la séance.
            public DateTime Date { get; set; }

            // Horaire sous forme d'énumération ou de chaîne ("s1", "s2", "s3", "s4").
            public string Horaire { get; set; }

            // Références aux autres entités.
            public int GroupeId { get; set; }
            public Groupe? Groupe { get; set; }

            public int EnseignantId { get; set; }
            public Enseignant? Enseignant { get; set; }

            public int MatiereId { get; set; }
            public Matiere? Matiere { get; set; }

            public int SalleId { get; set; }
            public Salle? Salle { get; set; }
        }
    }



