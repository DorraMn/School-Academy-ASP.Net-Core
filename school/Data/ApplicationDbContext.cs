using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using school.Models;


    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Matiere> Matieres { get; set; }
        public DbSet<Groupe> Groupes { get; set; }
        public DbSet<Salle> Salles { get; set; }
        public DbSet<Seance> Seances { get; set; }
    public DbSet<Utilisateur> Utilisateurs { get; set; }

    protected ApplicationDbContext()
        {

        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration de la relation many-to-many entre Enseignant et Matiere.
            modelBuilder.Entity<Enseignant>()
                .HasMany(e => e.Matieres)
                .WithMany(m => m.Enseignants)
                .UsingEntity<Dictionary<string, object>>(
                    "EnseignantMatiere",
                    j => j
                        .HasOne<Matiere>()
                        .WithMany()
                        .HasForeignKey("MatiereId")
                        .HasConstraintName("FK_EnseignantMatiere_MatiereId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne<Enseignant>()
                        .WithMany()
                        .HasForeignKey("EnseignantId")
                        .HasConstraintName("FK_EnseignantMatiere_EnseignantId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.HasKey("EnseignantId", "MatiereId");
                        j.ToTable("EnseignantMatieres");
                    }
                );

            // Configuration de la relation entre Seance et Groupe.
            modelBuilder.Entity<Seance>()
                .HasOne(s => s.Groupe)
                .WithMany(g => g.Seances)
                .HasForeignKey(s => s.GroupeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration de la relation entre Seance et Enseignant.
            modelBuilder.Entity<Seance>()
                .HasOne(s => s.Enseignant)
                .WithMany()
                .HasForeignKey(s => s.EnseignantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration de la relation entre Seance et Matiere.
            modelBuilder.Entity<Seance>()
                .HasOne(s => s.Matiere)
                .WithMany()
                .HasForeignKey(s => s.MatiereId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration de la relation entre Seance et Salle.
            modelBuilder.Entity<Seance>()
                .HasOne(s => s.Salle)
                .WithMany()
                .HasForeignKey(s => s.SalleId)
                .OnDelete(DeleteBehavior.Restrict);
        }





    }

