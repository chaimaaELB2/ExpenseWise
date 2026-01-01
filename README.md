# ExpenseWise (ASP.NET Core MVC, MySQL)

Application web de gestion de dépenses personnelles (version simplifiée et fonctionnelle).

## Prérequis
- .NET 8 SDK
- XAMPP (MySQL démarré sur `localhost:3306`)
- Compte MySQL `root` (mdp vide) ou adapter `ExpenseWise.Web/appsettings.json`

## Configuration
`ExpenseWise.Web/appsettings.json` :
```
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=ExpenseWise;User=root;Password=;TreatTinyAsBoolean=true;"
}
```

## Initialisation base de données
Dans le dossier racine du projet :
```
dotnet ef database update -p ExpenseWise.Infrastructure -s ExpenseWise.Web
```
La migration `InitialCreate` crée tables Identity + Wallets + Transactions + Transferts + Budgets + Récurrences + Tags/Catégories.

## Lancer l’application
```
dotnet run --project ExpenseWise.Web
```
Puis ouvrez `https://localhost:5001` (ou l’URL affichée).  
Seed DEV (environnement Development) : catégories FR par défaut et wallet “Perso”.

## Fonctionnalités livrées (périmètre simplifié)
- Authentification Identity (inscription/connexion) en français.
- Portefeuilles : CRUD, solde courant (revenus/dépenses/transferts).
- Catégories & Tags : CRUD.
- Transactions : CRUD, filtres de base + pagination simple, tags multiples.
- Transferts : création bi-écriture (sortie/entrée) + suppression cohérente.
- Budgets : CRUD, suivi basique par période (hebdo/mensuel) et indicateur de consommation.
- Récurrences : création/édition/suppression, génération déclenchée au dashboard/login.
- Dashboard : soldes, dépenses/revenus du mois, derniers mouvements.
- Rapports : dépenses par catégorie et par jour (Chart.js).
- Import/Export CSV : export simple, import direct (colonnes : Date;Montant;Type;Portefeuille;Categorie;Libelle;Notes;Tags).

## Tests
Non fournis dans cette version simplifiée. Lancez `dotnet build` pour vérifier la compilation.

## Notes
- Culture forcée en `fr-FR`.
- Messages Identity personnalisés en français.
- UI Bootstrap 5 (Chart.js via CDN).***
