namespace school.Models
{
    public class Matiere
    {
        public int Id { get; set; }
        public string Intitule { get; set; }

        // Une matière peut être enseignée par plusieurs enseignants.
        public ICollection<Enseignant> Enseignants { get; set; }= new List<Enseignant>();
    }
}
