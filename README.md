# School Academy - ASP.NET Core MVC

## 📋 Description

School Academy est une application web de gestion scolaire développée avec ASP.NET Core 8.0 et Entity Framework Core. Cette application permet de gérer les enseignants, les groupes d'étudiants, les matières, les salles et les séances de cours.

## ✨ Fonctionnalités

- **Gestion des Enseignants** : Création, modification, suppression et affichage des enseignants
- **Gestion des Groupes** : Administration des groupes d'étudiants
- **Gestion des Matières** : Organisation des différentes matières enseignées
- **Gestion des Salles** : Configuration des salles de cours
- **Gestion des Séances** : Planification et suivi des séances de cours
- **Authentification** : Système d'inscription et de connexion des utilisateurs
- **Export PDF** : Génération de documents PDF pour les séances

## 🛠️ Technologies Utilisées

- **Framework** : ASP.NET Core 8.0 MVC
- **ORM** : Entity Framework Core
- **Base de données** : SQL Server
- **Frontend** : HTML, CSS, JavaScript, Bootstrap
- **Architecture** : MVC (Model-View-Controller)

## 📂 Structure du Projet

```
school/
├── Controllers/          # Contrôleurs MVC
│   ├── Compte.cs
│   ├── EnseignantsController.cs
│   ├── GroupesController.cs
│   ├── MatieresController.cs
│   ├── SallesController.cs
│   └── SeancesController.cs
├── Models/              # Modèles de données
│   ├── Enseignant.cs
│   ├── Groupe.cs
│   ├── Matiere.cs
│   ├── Salle.cs
│   ├── Seance.cs
│   └── Utilisateur.cs
├── Views/               # Vues Razor
├── Data/                # Contexte de base de données
│   └── ApplicationDbContext.cs
├── Migrations/          # Migrations Entity Framework
└── wwwroot/             # Fichiers statiques (CSS, JS, images)
```

## 🚀 Installation et Configuration

### Prérequis

- .NET 8.0 SDK ou supérieur
- SQL Server (LocalDB ou Server)
- Visual Studio 2022 ou VS Code

### Étapes d'installation

1. **Cloner le dépôt**
```bash
git clone https://github.com/DorraMn/School-Academy-ASP.Net-Core.git
cd School-Academy-ASP.Net-Core
```

2. **Configurer la chaîne de connexion**

Modifiez le fichier `appsettings.json` avec votre chaîne de connexion SQL Server :
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SchoolDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

3. **Appliquer les migrations**
```bash
dotnet ef database update
```

4. **Lancer l'application**
```bash
dotnet run
```

L'application sera accessible à l'adresse : `https://localhost:5001`

## 📸 Captures d'écran

### Inscription et Connexion
![Inscription et connexion](images/inscription%20et%20connexion.png)

### Dashboard Principal
![Dashboard](images/Interface%20Dashboard.png)

### Gestion des Enseignants
![Gestion Enseignants](images/Interface%20Gestion%20Enseignants.png)

### Suppression d'un Enseignant
![Supprimer Enseignant](images/Supprimer%20un%20enseignant.png)
![Confirmation Suppression](images/Supprimer%20un%20enseignant%202.png)

### Suppression d'un Groupe
![Supprimer Groupe](images/Supprimer%20un%20groupe.png)

### Création de Séances
![Créer Séance](images/Interface%20créer%20une%20séance.png)
![Interface Séance](images/Interface%20créer%20une%20séance%20%202.png)

## 🔑 Modèles de Données

### Enseignant
- Nom, Prénom
- Email (validé)
- Téléphone (8 chiffres)
- Adresse
- Relations : Matières enseignées

### Séance
- Date et Horaire (s1, s2, s3, s4)
- Relations : Groupe, Enseignant, Matière, Salle

### Groupe
- Informations du groupe d'étudiants

### Matière
- Détails des matières enseignées

### Salle
- Informations sur les salles de cours

## 🔒 Sécurité

- Validation des données côté serveur et client
- Gestion des sessions utilisateurs
- Protection HTTPS
- Validation des emails et numéros de téléphone

## 👨‍💻 Auteur

**DorraMn**

## 📄 Licence

Ce projet est développé à des fins éducatives.

## 🤝 Contribution

Les contributions sont les bienvenues ! N'hésitez pas à ouvrir une issue ou soumettre une pull request.

---

**Note** : Assurez-vous d'avoir configuré correctement votre base de données SQL Server avant de lancer l'application.
