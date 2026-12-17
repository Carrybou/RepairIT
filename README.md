# RepairIT

**Binôme :** Guibert Thomas / Froger Romeo

Application de gestion pour **RepairIT**, prestataire de vente et de réparation d'ordinateurs : catalogue et stock, clients, réparations, ventes et suivi de l'activité.

Projet réalisé dans le cadre du module *Environnement .NET et C# (ALTN71)* à l'EFREI. L'application est construite en **microservices ASP.NET Core** avec un front **Blazor WebAssembly** et une base **PostgreSQL** sous Docker.

> **Version actuelle : V3, ventes et tableau de bord**

---

## Sommaire

1. [Architecture](#architecture)
2. [Lancer le projet](#lancer-le-projet)
3. [API disponibles](#api-disponibles)
4. [Enregistrement d'une vente](#enregistrement-dune-vente)
5. [Cycle de vie d'une réparation](#cycle-de-vie-dune-réparation)
6. [Modèle de données](#modèle-de-données)
7. [Choix techniques](#choix-techniques)
8. [Tests](#tests)
9. [Organisation Git et rendus](#organisation-git-et-rendus)
10. [Feuille de route](#feuille-de-route)

---

## Architecture

```
RepairIT.sln
├── src/
│   ├── RepairIT.Client                   Front Blazor WebAssembly          :5000
│   ├── RepairIT.CatalogService           API catalogue des ordinateurs     :5101
│   ├── RepairIT.UserService              API gestion des utilisateurs      :5102
│   ├── RepairIT.RepairService            API réparations                   :5103
│   ├── RepairIT.SalesService             API ventes et tableau de bord     :5104
│   ├── RepairIT.AuthentificationService  API authentification (squelette)  :5105
│   ├── RepairIT.CustomerService          API gestion des clients           :5106
│   └── RepairIT.Shared                   Modèles, requêtes, règles et export partagés
├── tests/
│   ├── RepairIT.CatalogService.Tests
│   ├── RepairIT.CustomerService.Tests
│   ├── RepairIT.RepairService.Tests
│   ├── RepairIT.SalesService.Tests
│   ├── RepairIT.UserService.Tests
│   └── RepairIT.Shared.Tests
└── docker-compose.yml                    Conteneur PostgreSQL               :5432
```

Chaque microservice possède **sa propre base de données** sur le serveur PostgreSQL commun. Les services ne partagent que le projet `RepairIT.Shared` (contrats d'échange et règles utiles au front). Les microservices métier sont tous organisés en couches de la même façon :

```
Controllers/       Endpoints HTTP : traduisent les résultats en codes HTTP (200, 201, 404, 409, 422…)
Services/          Règles métier et journalisation (ILogger)
Repositories/      Accès aux données via EF Core
Data/              DbContext, initialisation de la base et migrations EF Core
Options/           Classes de configuration liées à appsettings.json
Extensions/        Enregistrement des dépendances (injection de dépendances)
ServicesExternes/  Appels HTTP vers les autres microservices (RepairService, SalesService)
```

## Lancer le projet

**Prérequis** : [SDK .NET 10](https://dotnet.microsoft.com/download) et [Docker Desktop](https://www.docker.com/products/docker-desktop/) (lancé).

| Système | Commande |
|---|---|
| Windows | double-cliquer sur `start-all.cmd` (une fenêtre par service) |
| macOS / Linux | `./start-all.sh` (`Ctrl+C` arrête tous les services, journaux dans `logs/`) |

Le script démarre d'abord le conteneur PostgreSQL (`docker compose up -d --wait postgres`), attend qu'il soit prêt, compile la solution puis lance tous les projets. Au démarrage, chaque microservice **applique ses migrations EF Core** (la base est créée si besoin) puis insère ses données de démonstration si elle est vide : 6 ordinateurs, 1 administrateur et 4 gestionnaires, 6 clients, les 9 types de réparation du sujet, 6 réparations à différents statuts et 11 ventes réparties sur les six derniers mois.

> Au tout premier démarrage, EF Core journalise une erreur de connexion (`Database.Connection[20004]`) juste avant `Applying migration` : il vérifie que la base n'existe pas encore, puis la crée. C'est attendu.

| Service | URL |
|---|---|
| Front | http://localhost:5000 |
| Catalogue (Swagger) | http://localhost:5101/swagger |
| Utilisateurs (Swagger) | http://localhost:5102/swagger |
| Réparations (Swagger) | http://localhost:5103/swagger |
| Clients (Swagger) | http://localhost:5106/swagger |
| Ventes (Swagger) | http://localhost:5104/swagger |
| Authentification (squelette) | 5105 |

**Commandes utiles**

```bash
docker compose down        # arrête PostgreSQL (les données sont conservées dans un volume)
docker compose down -v     # arrête PostgreSQL et supprime les données : la base repart de zéro au prochain lancement
```

Pour utiliser un PostgreSQL déjà installé plutôt que Docker, il suffit d'y créer l'utilisateur `repairit` (mot de passe `repairit`, droit `CREATEDB`) ou de surcharger les chaînes de connexion par variables d'environnement, par exemple `ConnectionStrings__RepairDb="Host=…;Database=…;Username=…;Password=…"`.

## API disponibles

Les données envoyées sont validées par annotations (`[Required]`, `[Range]`, `[EmailAddress]`, `[Phone]`…) : une requête invalide reçoit automatiquement une réponse `400 Bad Request` détaillant les erreurs. Les refus métier renvoient un message lisible : `422 Unprocessable Entity` quand la demande référence une donnée inexistante, `409 Conflict` quand elle contredit l'état actuel.

### Catalogue (`RepairIT.CatalogService`, port 5101)

| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/ordinateurs` | Lister le catalogue |
| `GET` | `/api/ordinateurs/{id}` | Détail d'un ordinateur |
| `POST` | `/api/ordinateurs` | Ajouter un ordinateur |
| `PUT` | `/api/ordinateurs/{id}` | Modifier un ordinateur |
| `DELETE` | `/api/ordinateurs/{id}` | Supprimer un ordinateur |

### Utilisateurs (`RepairIT.UserService`, port 5102)

| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/utilisateurs` | Lister les utilisateurs |
| `GET` | `/api/utilisateurs/{id}` | Détail d'un utilisateur |
| `POST` | `/api/utilisateurs` | Créer un utilisateur (`409` si l'email existe déjà) |

### Clients (`RepairIT.CustomerService`, port 5106)

| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clients` | Lister les clients (triés par nom puis prénom) |
| `GET` | `/api/clients/{id}` | Détail d'un client |
| `POST` | `/api/clients` | Ajouter un client |
| `PUT` | `/api/clients/{id}` | Modifier un client |
| `GET` | `/api/clients/export` | Exporter la liste des clients (`clients.csv`) |

Exemple de corps pour `POST` / `PUT` (l'email est facultatif) :

```json
{ "nom": "Dupont", "prenom": "Jean", "telephone": "06 12 34 56 78", "email": "jean.dupont@mail.fr", "adressePostale": "1 rue de Rivoli, 75001 Paris" }
```

### Réparations (`RepairIT.RepairService`, port 5103)

| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/reparations` | Lister les réparations, les plus récentes d'abord (filtres facultatifs : `statut`, `clientId`, `inclureArchivees`) |
| `GET` | `/api/reparations/{id}` | Détail d'une réparation (avec son type) |
| `POST` | `/api/reparations` | **Enregistrer** une réparation (statut `EnAttente`) |
| `PUT` | `/api/reparations/{id}/statut` | Faire avancer le statut (`{ "statut": "EnCours" }`) |
| `POST` | `/api/reparations/{id}/cloture` | **Clôturer** : statut `Termine`, date de clôture, montant final facultatif (`{ "montantFinal": 135 }`) |
| `POST` | `/api/reparations/{id}/archivage` | **Archiver** une réparation livrée ou annulée |
| `GET` | `/api/types-reparation` | Lister les types de réparation |
| `GET` | `/api/types-reparation/{id}` | Détail d'un type |
| `POST` | `/api/types-reparation` | Ajouter un type (`409` si le libellé existe déjà, sans tenir compte de la casse) |
| `PUT` | `/api/types-reparation/{id}` | Modifier le libellé ou le tarif indicatif d'un type |

Exemple d'enregistrement (sans `montant`, le tarif indicatif du type s'applique) :

```json
{ "clientId": 2, "ordinateurId": 3, "utilisateurId": 4, "typeReparationId": 4, "description": "Écran fissuré" }
```

Avant d'enregistrer, le service **vérifie auprès des autres microservices** que le client, l'ordinateur et l'utilisateur existent (trois appels HTTP lancés en parallèle). Une référence inexistante ou un service injoignable produit un `422` explicite, par exemple `Client 999 introuvable.` ou `Client 1 : vérification impossible, service indisponible.`

### Ventes et tableau de bord (`RepairIT.SalesService`, port 5104)

| Méthode | Route | Description |
|---|---|---|
| `POST` | `/api/ventes` | **Enregistrer** une vente (`201`, `422` si une référence est invalide, `409` si le stock est insuffisant) |
| `GET` | `/api/ventes` | **Historique** des ventes, les plus récentes d'abord |
| `GET` | `/api/ventes/{id}` | Détail d'une vente |
| `GET` | `/api/ventes/chiffre-affaires` | **Chiffre d'affaires** total et mois par mois |
| `GET` | `/api/ventes/chiffre-affaires/export` | Exporter le chiffre d'affaires (`chiffre-affaires.csv`) |
| `GET` | `/api/ventes/top-produits?nombre=5` | **Top des produits vendus** (en quantité, `nombre` de 1 à 50) |
| `GET` | `/api/ventes/top-produits/export` | Exporter le top des produits (`top-produits.csv`) |
| `GET` | `/api/ventes/statistiques` | **Statistiques** : nombre de ventes, quantité, CA, panier moyen, clients distincts, résultats par vendeur |
| `GET` | `/api/tableau-de-bord` | **Tableau de bord** : CA du mois en cours et des 12 derniers mois, statistiques, top 5, 10 dernières ventes |

Toutes les routes de lecture (sauf le tableau de bord) acceptent les filtres facultatifs `du`, `au` (bornes incluses, format `2026-11-30`), `clientId`, `utilisateurId` et `ordinateurId`, par exemple `/api/ventes/chiffre-affaires?du=2026-07-01&au=2026-12-31`. Quand la période est bornée des deux côtés, les mois sans vente apparaissent à 0 € dans le chiffre d'affaires.

Exemple d'enregistrement (`quantite` vaut 1 par défaut) :

```json
{ "clientId": 2, "ordinateurId": 3, "utilisateurId": 4, "quantite": 1 }
```

## Enregistrement d'une vente

1. Le SalesService vérifie le **client** (CustomerService) et le **vendeur** (UserService), et lit la fiche de l'**ordinateur** (CatalogService). Les trois appels HTTP partent en parallèle (`Task.WhenAll`).
2. Si la quantité demandée dépasse le stock, la vente est refusée (`409`, `Stock insuffisant pour « ThinkPad T14 » : 1 disponible(s), 2 demandé(s).`).
3. Le stock est **décrémenté dans le catalogue** (`PUT /api/ordinateurs/{id}`). Si le catalogue refuse ou ne répond pas, aucune vente n'est enregistrée (`422`).
4. La vente est enregistrée au **prix du catalogue** : `Montant = PrixUnitaire × Quantite`. Le nom et le prix de l'ordinateur sont copiés dans la vente, pour qu'un changement de prix ultérieur ne modifie pas l'historique ni le chiffre d'affaires.

## Cycle de vie d'une réparation

```mermaid
stateDiagram-v2
    [*] --> EnAttente : enregistrement
    EnAttente --> Diagnostic
    EnAttente --> EnCours
    Diagnostic --> EnCours
    Diagnostic --> Termine : clôture
    EnCours --> Termine : clôture
    Termine --> Livre
    EnAttente --> Annule
    Diagnostic --> Annule
    EnCours --> Annule
    Livre --> Archivee : archivage
    Annule --> Archivee : archivage
```

- La **date de clôture** est renseignée dès que le travail est fini (`Termine` ou `Annule`) et n'est plus modifiée ensuite.
- Seule une réparation **livrée ou annulée** peut être archivée. Une réparation archivée n'apparaît plus dans la liste par défaut et ne peut plus être modifiée.
- Toute autre transition est refusée (`409 Conflict`), par exemple `Une réparation « Diagnostic » ne peut pas passer à « Livré ».`

Ces règles sont centralisées dans `RepairIT.Shared/Regles/CycleDeVieReparation.cs`, pour que le front puisse n'afficher que les actions possibles.

## Modèle de données

Un serveur PostgreSQL, **une base par microservice**. Les identifiants sont générés par PostgreSQL (colonnes `IDENTITY`), les dates sont stockées en UTC (`timestamp with time zone`) et renseignées par le serveur, jamais par le client.

### Base `repairit_catalog`, table `Ordinateurs`

| Colonne | Type | Contraintes |
|---|---|---|
| `Id` | integer | clé primaire |
| `Nom` | varchar(100) | obligatoire |
| `Marque` | varchar(50) | obligatoire, indexée avec `Nom` |
| `Processeur` | varchar(100) | |
| `RamGo` | integer | 1 à 1024 |
| `StockageGo` | integer | 1 à 65536 |
| `Type` | varchar(20) | `Portable`, `Fixe`, `ToutEnUn`, `Serveur` |
| `Prix` | numeric(10,2) | 0 à 100 000 |
| `Stock` | integer | 0 à 10 000 |
| `DateAjout` | timestamptz | renseignée par le serveur |

### Base `repairit_users`, table `Utilisateurs`

| Colonne | Type | Contraintes |
|---|---|---|
| `Id` | integer | clé primaire (identifiant technique) |
| `UserKeycloak` | varchar(100) | identifiant Keycloak, valeur par défaut `non-associe` en attendant la V5 |
| `Nom` / `Prenom` | varchar(50) | obligatoires |
| `Email` | varchar(150) | obligatoire, **unique**, stocké en minuscules |
| `Role` | varchar(20) | `Gestionnaire` ou `Administrateur` |
| `DateCreation` | timestamptz | renseignée par le serveur |

Aucun mot de passe n'est stocké : l'authentification sera entièrement déléguée à Keycloak en V5.

### Base `repairit_customers`, table `Clients`

| Colonne | Type | Contraintes |
|---|---|---|
| `Id` | integer | clé primaire |
| `Nom` / `Prenom` | varchar(50) | obligatoires, indexés ensemble |
| `Telephone` | varchar(20) | obligatoire |
| `Email` | varchar(150) | facultatif, stocké en minuscules |
| `AdressePostale` | varchar(250) | obligatoire |
| `DateCreation` | timestamptz | renseignée par le serveur |

### Base `repairit_repairs`, tables `TypesReparation` et `Reparations`

| Colonne (`TypesReparation`) | Type | Contraintes |
|---|---|---|
| `Id` | integer | clé primaire |
| `Libelle` | varchar(60) | obligatoire, **unique** |
| `TarifIndicatif` | numeric(10,2) | 0 à 10 000, proposé par défaut à l'enregistrement |

| Colonne (`Reparations`) | Type | Contraintes |
|---|---|---|
| `Id` | integer | clé primaire |
| `DateDepot` | timestamptz | renseignée à l'enregistrement |
| `DateCloture` | timestamptz | renseignée au passage à `Termine` ou `Annule` |
| `DateArchivage` | timestamptz | renseignée à l'archivage (`null` tant que la réparation est active) |
| `Statut` | varchar(20) | `EnAttente`, `Diagnostic`, `EnCours`, `Termine`, `Livre`, `Annule`, indexé |
| `Montant` | numeric(10,2) | 0 à 100 000 |
| `Description` | varchar(500) | panne constatée au dépôt |
| `TypeReparationId` | integer | **clé étrangère** vers `TypesReparation` (suppression interdite si utilisé) |
| `ClientId` | integer | identifiant dans `repairit_customers`, indexé |
| `OrdinateurId` | integer | identifiant dans `repairit_catalog` |
| `UtilisateurId` | integer | identifiant dans `repairit_users` |

`ClientId`, `OrdinateurId` et `UtilisateurId` désignent des données d'autres bases : PostgreSQL ne peut pas garantir ces liens par une clé étrangère, c'est donc le RepairService qui les vérifie par HTTP à l'enregistrement.

### Base `repairit_sales`, table `Ventes`

| Colonne | Type | Contraintes |
|---|---|---|
| `Id` | integer | clé primaire |
| `DateVente` | timestamptz | renseignée à l'enregistrement, indexée (filtres par période) |
| `Quantite` | integer | 1 à 1 000 |
| `PrixUnitaire` | numeric(10,2) | prix du catalogue au moment de la vente |
| `Montant` | numeric(12,2) | `PrixUnitaire × Quantite` |
| `ClientId` | integer | identifiant dans `repairit_customers`, indexé |
| `UtilisateurId` | integer | vendeur, identifiant dans `repairit_users` |
| `OrdinateurId` | integer | identifiant dans `repairit_catalog`, indexé |
| `NomOrdinateur` | varchar(100) | nom de l'ordinateur au moment de la vente |

## Choix techniques

- **Un microservice = une base.** Les cinq bases sont hébergées sur le même conteneur PostgreSQL (un seul « pod » base de données, comme demandé), mais aucune ne lit les tables d'une autre. Les services communiquent uniquement par leurs API.
- **Migrations EF Core.** Le schéma de chaque base est décrit par une migration (`Data/Migrations`), appliquée au démarrage par `Database.MigrateAsync()` qui crée aussi la base si besoin. Pour faire évoluer un modèle : `dotnet ef migrations add <Nom> --project src/RepairIT.<Service> --output-dir Data/Migrations`.
- **Pattern Repository + Service.** Le service porte la logique métier et dépend d'une interface `I…Repository`. On peut ainsi le tester avec **Moq** sans base de données. Les requêtes de filtrage des réparations et des ventes sont composées en **LINQ** puis traduites en un seul `SELECT` SQL.
- **Statistiques calculées par la base (LINQ).** Chiffre d'affaires par mois, top produits et résultats par vendeur sont écrits en LINQ (`GroupBy`, `Sum`, `Count`, `Distinct`, `OrderByDescending`, `Take`) et traduits par EF Core en `GROUP BY` SQL : seules les lignes agrégées transitent, pas l'ensemble des ventes.
- **Asynchrone de bout en bout (async/await).** Contrôleurs, services, repositories et appels HTTP sont asynchrones. Les appels indépendants vers d'autres microservices sont lancés ensemble (`Task.WhenAll`). En revanche, les requêtes d'un même `DbContext` restent séquentielles, car il n'accepte pas d'opérations simultanées.
- **Résultat d'opération explicite.** Les opérations du RepairService et du SalesService retournent un `ResultatOperation<T>` (`Succes`, `Introuvable`, `Invalide`, `Conflit` + motif) plutôt que de lever des exceptions pour des cas métier prévus. Une seule méthode (`EnReponseHttp`) traduit ces issues en codes HTTP pour tous les contrôleurs.
- **Requêtes dédiées (DTO).** Les entrées de l'API (`ClientRequest`, `EnregistrerReparationRequest`, `EnregistrerVenteRequest`…) ne contiennent que les champs saisissables : un client de l'API ne peut pas imposer un identifiant, une date ou un statut.
- **Appels entre microservices.** Le RepairService et le SalesService utilisent un `HttpClient` typé (`AddHttpClient`, géré par `IHttpClientFactory`) dont les adresses et le délai maximal sont lus dans la section `ServicesExternes` de `appsettings.json` (*pattern Options*). Les interfaces `IVerificateurReferences` et `IReferentielsExternes` sont simulées dans les tests des services, et les implémentations HTTP sont testées avec un faux `HttpMessageHandler`.
- **Injection de dépendances.** Toutes les dépendances (DbContext, repositories, services, client HTTP, initialiseur, `TimeProvider`) sont enregistrées dans `Extensions/ServiceCollectionExtensions.cs`. `Program.cs` reste court. L'horloge est injectée via `TimeProvider`, ce qui rend les dates testables. Un test vérifie que le conteneur résout toutes les dépendances (`ValidateOnBuild`).
- **Configuration.** Chaînes de connexion PostgreSQL, adresses des autres services et `UserKeycloak` par défaut sont lus depuis `appsettings.json` et surchargeables par variables d'environnement (utile pour la dockerisation en V5).
- **Logging.** Chaque opération d'écriture est journalisée (`Information`), chaque refus ou ressource introuvable aussi (`Warning`), avec des messages structurés (`{Id}`, `{Statut}`, `{Motif}`…). Les journaux ne contiennent que l'identifiant des clients, **jamais leurs données personnelles** (RGPD).
- **Export CSV.** `RepairIT.Shared/Export/ExportCsv.cs` produit des fichiers qu'Excel en français ouvre directement : séparateur `;`, dates et nombres au format français, UTF-8 avec BOM pour les accents. Les cellules commençant par `=`, `@`, `+` ou `-` sont neutralisées pour empêcher l'**injection de formules** (un numéro `+33 …` reste intact). Le même outil sert aux exports du chiffre d'affaires et du top des produits vendus.
- **Enums sérialisés en texte** (`"EnCours"` plutôt que `2`) en JSON comme en base, pour des échanges lisibles.
- **Front sur mesure.** Le template Blazor par défaut et Bootstrap sont remplacés par un thème propre (clair/sombre, responsive). La consommation des API depuis le front arrive en V4 : en attendant, les API se testent via Swagger.

## Tests

```bash
dotnet test RepairIT.sln --settings coverage.runsettings
```

- **xUnit** pour les tests, **Moq** pour simuler les repositories, les services et les appels entre microservices.
- Les repositories et l'initialisation des bases sont testés sur le **fournisseur EF Core en mémoire** : les tests ne dépendent d'aucun serveur PostgreSQL et tournent tels quels en CI. L'unicité des index, que ce fournisseur n'applique pas, est vérifiée sur le modèle EF Core (donc sur la migration générée).
- **176 tests** couvrent les services, les repositories, les contrôleurs, le client HTTP inter-services, l'injection de dépendances, l'initialisation des bases, le cycle de vie des réparations, l'export CSV, les ventes et les statistiques.
- Couverture de lignes : **94 %** au global (CustomerService 93 %, RepairService 97 %, SalesService 98 %), pour un objectif de 50 %. `coverage.runsettings` exclut le code généré (OpenAPI, migrations EF Core) et les `Program.cs`. En V1, l'exclusion de `CompilerGeneratedAttribute` retirait aussi le corps des méthodes `async` de la mesure : elle a été supprimée pour que le pourcentage reflète réellement le code testé.
- La CI GitHub Actions (`.github/workflows/ci.yml`) restaure, compile, lance les tests et calcule la couverture à **chaque commit poussé** et à chaque Pull Request vers `production`. Le résumé de couverture s'affiche sur la page de l'exécution et le rapport HTML est téléchargeable en artefact. Aucune étape de déploiement (CD).

## Organisation Git et rendus

- `production` : dernière version rendue et corrigée.
- `main` : intégration du développement en cours.
- Chaque version est livrée par une **Pull Request vers `production`**. La PR centralise les remarques et les notes de l'enseignant.

## Feuille de route

| Version | Contenu | Échéance | État |
|---|---|---|---|
| **V1** | Squelette, CRUD ordinateurs, création des utilisateurs, EF Core, tests | 20/11/2026 | ✅ |
| **V2** | Clients et réparations, passage à PostgreSQL et aux migrations EF Core | 06/12/2026 | ✅ |
| **V3** | Ventes, tableau de bord (LINQ, async/await) | 20/12/2026 | ✅ |
| V4 | Intégration du front Blazor et Gateway | 10/01/2027 | |
| V5 | Keycloak, protection des endpoints, dockerisation | 24/01/2027 | |
