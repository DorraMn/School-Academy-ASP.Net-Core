using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace school.Migrations
{
    /// <inheritdoc />
    public partial class mig4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnseignantMatiere_Enseignants_EnseignantsId",
                table: "EnseignantMatiere");

            migrationBuilder.DropForeignKey(
                name: "FK_EnseignantMatiere_Matieres_MatieresId",
                table: "EnseignantMatiere");

            migrationBuilder.DropForeignKey(
                name: "FK_Seances_Enseignants_EnseignantId",
                table: "Seances");

            migrationBuilder.DropForeignKey(
                name: "FK_Seances_Groupes_GroupeId",
                table: "Seances");

            migrationBuilder.DropForeignKey(
                name: "FK_Seances_Matieres_MatiereId",
                table: "Seances");

            migrationBuilder.DropForeignKey(
                name: "FK_Seances_Salles_SalleId",
                table: "Seances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnseignantMatiere",
                table: "EnseignantMatiere");

            migrationBuilder.RenameTable(
                name: "EnseignantMatiere",
                newName: "EnseignantMatieres");

            migrationBuilder.RenameColumn(
                name: "MatieresId",
                table: "EnseignantMatieres",
                newName: "MatiereId");

            migrationBuilder.RenameColumn(
                name: "EnseignantsId",
                table: "EnseignantMatieres",
                newName: "EnseignantId");

            migrationBuilder.RenameIndex(
                name: "IX_EnseignantMatiere_MatieresId",
                table: "EnseignantMatieres",
                newName: "IX_EnseignantMatieres_MatiereId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnseignantMatieres",
                table: "EnseignantMatieres",
                columns: new[] { "EnseignantId", "MatiereId" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnseignantMatiere_EnseignantId",
                table: "EnseignantMatieres",
                column: "EnseignantId",
                principalTable: "Enseignants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EnseignantMatiere_MatiereId",
                table: "EnseignantMatieres",
                column: "MatiereId",
                principalTable: "Matieres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Seances_Enseignants_EnseignantId",
                table: "Seances",
                column: "EnseignantId",
                principalTable: "Enseignants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Seances_Groupes_GroupeId",
                table: "Seances",
                column: "GroupeId",
                principalTable: "Groupes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Seances_Matieres_MatiereId",
                table: "Seances",
                column: "MatiereId",
                principalTable: "Matieres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Seances_Salles_SalleId",
                table: "Seances",
                column: "SalleId",
                principalTable: "Salles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnseignantMatiere_EnseignantId",
                table: "EnseignantMatieres");

            migrationBuilder.DropForeignKey(
                name: "FK_EnseignantMatiere_MatiereId",
                table: "EnseignantMatieres");

            migrationBuilder.DropForeignKey(
                name: "FK_Seances_Enseignants_EnseignantId",
                table: "Seances");

            migrationBuilder.DropForeignKey(
                name: "FK_Seances_Groupes_GroupeId",
                table: "Seances");

            migrationBuilder.DropForeignKey(
                name: "FK_Seances_Matieres_MatiereId",
                table: "Seances");

            migrationBuilder.DropForeignKey(
                name: "FK_Seances_Salles_SalleId",
                table: "Seances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnseignantMatieres",
                table: "EnseignantMatieres");

            migrationBuilder.RenameTable(
                name: "EnseignantMatieres",
                newName: "EnseignantMatiere");

            migrationBuilder.RenameColumn(
                name: "MatiereId",
                table: "EnseignantMatiere",
                newName: "MatieresId");

            migrationBuilder.RenameColumn(
                name: "EnseignantId",
                table: "EnseignantMatiere",
                newName: "EnseignantsId");

            migrationBuilder.RenameIndex(
                name: "IX_EnseignantMatieres_MatiereId",
                table: "EnseignantMatiere",
                newName: "IX_EnseignantMatiere_MatieresId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnseignantMatiere",
                table: "EnseignantMatiere",
                columns: new[] { "EnseignantsId", "MatieresId" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnseignantMatiere_Enseignants_EnseignantsId",
                table: "EnseignantMatiere",
                column: "EnseignantsId",
                principalTable: "Enseignants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EnseignantMatiere_Matieres_MatieresId",
                table: "EnseignantMatiere",
                column: "MatieresId",
                principalTable: "Matieres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Seances_Enseignants_EnseignantId",
                table: "Seances",
                column: "EnseignantId",
                principalTable: "Enseignants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Seances_Groupes_GroupeId",
                table: "Seances",
                column: "GroupeId",
                principalTable: "Groupes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Seances_Matieres_MatiereId",
                table: "Seances",
                column: "MatiereId",
                principalTable: "Matieres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Seances_Salles_SalleId",
                table: "Seances",
                column: "SalleId",
                principalTable: "Salles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
