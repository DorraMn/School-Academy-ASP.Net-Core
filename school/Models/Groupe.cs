namespace school.Models
{
    public class Groupe
    {
        public int Id { get; set; }
        public string Nom { get; set; }

        // Un groupe participe à plusieurs séances.
        public ICollection<Seance> Seances { get; set; } = new List<Seance>();
    }
}
