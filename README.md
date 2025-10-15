# Sklad (WPF Application, .NET 9) — kompletní návod, migrace a řešení úloh

> **Důležité:** Vytváříme **WPF Application** (nikoliv „WPF App“) – šablona *WPF App* ve vaší instalaci Visual Studia nepodporuje .NET 9. V celém dokumentu proto vždy vybírejte **WPF Application** a cílujte na **.NET 9 (net9.0 / net9.0-windows)**.

Tento README vás krok‑za‑krokem provede založením řešení, přidáním projektů, instalací knihoven, tvorbou entit, konfigurací `DbContextu`, provedením **migrací EF Core** a kontrolou dat v databázi pomocí **Visual Studia**. Na konci najdete **zadání pro studenty** včetně **podrobných řešení** a okomentovaného kódu.

---

## 1) Požadavky (předpoklady)

- **Windows + Visual Studio 2022** s podporou .NET 9 a XAML (WPF).
- **.NET SDK 9** (instalováno spolu s aktualizovaným VS).
- **SQL Server Express LocalDB** (součást Visual Studia) – pracujeme s připojením `Data Source=(localdb)\MSSQLLocalDB`.
- Znalost základů C# a XAML (WPF).

> Pokud LocalDB nemáte, doinstalujte přes Visual Studio Installer (součást „Data storage and processing“).

---

## 2) Založení řešení a projektů (klikací postup)

### 2.1 Vytvoření řešení
1. **File → New → Project…**
2. Do vyhledávání napište „**WPF Application**“ a vyberte šablonu **WPF Application**.
3. **Project name:** `Sklad_cv4`  
   **Location:** zvolte složku  
   **Solution name:** `Sklad_cv4`
4. **Framework:** `net9.0-windows` (z roletky vyberte .NET 9).
5. Dokončete průvodce.

> Vytvořil se projekt **Sklad_cv4** (WPF Application pro .NET 9).

### 2.2 Přidání knihovního projektu pro data
1. V **Solution Exploreru** klikněte pravým na řešení → **Add → New Project…**.
2. Vyberte **Class Library** (C#).
3. **Project name:** `DataEntity`  
   **Framework:** `net9.0`
4. Dokončete průvodce.

> Budeme mít **2 projekty**:  
> - `Sklad_cv4` – WPF aplikaci s UI.  
> - `DataEntity` – čisté datové typy, EF Core a migrace.

### 2.3 Propojení WPF ↔ knihovna
1. V projektu **Sklad_cv4**: **Right‑click → Add → Project Reference…**.
2. Zaškrtněte **DataEntity** a potvrďte.

---

## 3) Instalace NuGet balíčků (klikací postup + proč je potřebujeme)

Balíčky instalujte přes **Right‑click na projekt → Manage NuGet Packages… → Browse**. Verze v závorkách odpovídají repu; můžete vzít nejnovější 9.x.

### 3.1 Do projektu **DataEntity** (knihovna)
- `Microsoft.EntityFrameworkCore (9.0.9)`  
  *Základ EF Core – ORM vrstva pro práci s DB.*
- `Microsoft.EntityFrameworkCore.SqlServer (9.0.9)`  
  *Provider pro SQL Server a LocalDB — bez něj se ke SQL Serveru nepřipojíme.*
- `Microsoft.EntityFrameworkCore.Design (9.0.9)`  
  *Podpora návrháře/migrací – potřebné při generování migrací.*
- `Microsoft.EntityFrameworkCore.Tools (9.0.9)`  
  *Nástroje pro **Package Manager Console** (Add‑Migration, Update‑Database).*  
- `Microsoft.EntityFrameworkCore.Proxies (9.0.9)`  
  *Podpora **lazy loading** (na navigačních vlastnostech „virtuálních“ typů).*  
- `PropertyChanged.Fody (4.1.0)`  
  *Weaver, který automaticky implementuje **INotifyPropertyChanged** – ideální pro WPF bindingy. Přidáme také soubor `FodyWeavers.xml`.*

### 3.2 Do projektu **Sklad_cv4** (WPF)
- `Microsoft.EntityFrameworkCore (9.0.9)` – pokud ze UI přistupujeme k EF (čteme/zapisujeme).
- `Microsoft.EntityFrameworkCore.SqlServer (9.0.9)` – pokud UI otevírá kontext.
- `Microsoft.EntityFrameworkCore.Tools (9.0.9)` – volitelné (zpravidla stačí v DataEntity).
- `Microsoft.EntityFrameworkCore.Proxies (9.0.9)` – budeme‑li chtít lazy loading i při dotazech v UI.
- `PropertyChanged.Fody (4.1.0)` – pro ViewModely v UI.

> **Kde to využíváme:**  
> - **EF Core** – mapuje třídy (entity) na tabulky, umožňuje LINQ dotazy a migrace.  
> - **SqlServer provider** – napojení na LocalDB.  
> - **Design/Tools** – tvoří a spouští migrace.  
> - **Proxies** – aktivuje „**UseLazyLoadingProxies()**“ v `DbContextu`.  
> - **PropertyChanged.Fody** – v entitách a ViewModelu stačí atribut `[AddINotifyPropertyChangedInterface]`, změny vlastností se samy propagují do UI.

### 3.3 Soubor `FodyWeavers.xml`
Do **kořene obou projektů** přidejte soubor **FodyWeavers.xml** s obsahem:
```xml
<Weavers xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:noNamespaceSchemaLocation="FodyWeavers.xsd">
  <PropertyChanged />
</Weavers>
```
> Bez tohoto souboru PropertyChanged.Fody neběží.

---

## 4) Doménový model (entity) a `DbContext`

### 4.1 Entita `MernaJednotka`
```csharp
using PropertyChanged;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntity.Data
{
    // 1) Fody – po překladu doplní INotifyPropertyChanged (pro WPF bindingy)
    [AddINotifyPropertyChangedInterface]
    // 2) Mapování na tabulku "MerneJednotky"
    [Table("MerneJednotky")]
    public class MernaJednotka
    {
        // 3) Primární klíč (IDENTITY)
        [Key]
        public int MernaJednotkaId { get; set; }

        // 4) NVARCHAR(50) + validace na max. délku
        [StringLength(50, ErrorMessage = "Popis maximálně na 50 znaků")]
        public string Popis { get; set; } = string.Empty;

        // 5) Navigační vlastnost (1:N) – lazy loading vyžaduje "virtual"
        public virtual ObservableCollection<Material> Materialy { get; set; } = null!;
    }
}
```
**Vysvětlení řádek po řádku:**
- `[AddINotifyPropertyChangedInterface]` – nemáme ručně implementované `INotifyPropertyChanged`; Fody to vygeneruje (každá změna property vyvolá notifikaci do UI).
- `[Table("MerneJednotky")]` – explicitní název tabulky.
- `[Key]` – EF rozpozná primární klíč. U `int` bez další konfigurace vytvoří IDENTITY.
- `[StringLength(50)]` – omezení délky sloupce i validační atribut pro UI/formuláře.
- `virtual ObservableCollection<Material>` – pro lazy‑loading kolekcí oděleně načítaných až v okamžiku přístupu.

### 4.2 Entita `Material`
```csharp
using PropertyChanged;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntity.Data
{
    [AddINotifyPropertyChangedInterface]      // (A) automatický INotifyPropertyChanged
    [Table("Materialy")]                       // (B) mapování na tabulku "Materialy"
    public class Material
    {
        [Key]                                  // (1) PK (IDENTITY)
        public int MaterialId { get; set; }

        [Required]                             // (2) NOT NULL
        [StringLength(60)]                     // (3) NVARCHAR(60)
        public string Nazev { get; set; } = string.Empty;

        public int MnozPoj { get; set; } = 0;  // (4) Pojistná zásoba (int, NOT NULL)

        public int MnozDoPal { get; set; } = 0;// (5) Doobjednávací (int, NOT NULL)

        [Column(TypeName = "date")]            // (6) SQL typ DATE (bez času)
        public DateTime Datum { get; set; } = DateTime.Now;

        public string Komentar { get; set; } = string.Empty; // (7) NOT NULL (v úloze 004 ukážeme, jak udělat nullable)

        public int MernaJednotkaId { get; set; }             // (8) Cizí klíč (FK)

        [ForeignKey(nameof(MernaJednotkaId))]                 // (9) Vztah na tabulku "MerneJednotky"
        public virtual required MernaJednotka MernaJednotka { get; set; } // (10) Navigace, "virtual" pro lazy loading
    }
}
```
**Poznámky:**
- Atributy **DataAnnotations** určují typy/omezení sloupců (a zároveň validaci pro UI).
- `virtual` aktivuje **lazy loading** (díky `UseLazyLoadingProxies()` v `DbContextu`).

### 4.3 `DbContext` – připojení a lazy loading
```csharp
using DataEntity.Data;
using Microsoft.EntityFrameworkCore;

namespace DataEntity
{
    public class SkladContext : DbContext
    {
        // 1) DbSety = tabulky
        public DbSet<Material> Materialy => Set<Material>();
        public DbSet<MernaJednotka> MerneJednotky => Set<MernaJednotka>();

        // 2) Konfigurace připojení a lazy loadingu
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder
                    .UseSqlServer(                                 // Provider pro SQL Server / LocalDB
                        "Data Source=(localdb)\MSSQLLocalDB;" +   // (a) jméno LocalDB instance
                        "Initial Catalog=Sklad2025;" +              // (b) název databáze
                        "Integrated Security=True;" +               // (c) Windows autentizace
                        "TrustServerCertificate=True")              // (d) potlačí varování s certifikátem u LocalDB
                    .UseLazyLoadingProxies();                       // Aktivace lazy loadingu (balíček Proxies)
            }
        }
    }
}
```
**Vysvětlení:**
- `DbSet<T>` mapuje na tabulku. Název tabulky jsme ovlivnili atributy `[Table(...)]`.
- Connection string cílí na **LocalDB** a databázi `Sklad2025`.
- `UseLazyLoadingProxies()` zajišťuje, že navigační vlastnosti `virtual` se načtou až při přístupu (šetří dotazy, pokud data nepotřebujete).

---

## 5) Migrace EF Core (neklikací, vědomě přes příkazovou řádku)

> **Proč neklikací:** EF Core migrace se standardně ovládají přes **Package Manager Console** (PMC) nebo `dotnet ef`. Níže uvádíme příkazy i kontext.

### 5.1 Kde spouštět příkazy
- Otevřete **Tools → NuGet Package Manager → Package Manager Console**.
- **Default project** nastavte na **DataEntity** (tam je `SkladContext`).

### 5.2 Základní příkazy (PMC)
```powershell
# 1) vytvoření první migrace
Add-Migration 001_Sklad

# 2) aplikace migrace do DB
Update-Database

# 3) další změna modelu (např. přidání sloupce) → nová migrace
Add-Migration 002_Sklad
Update-Database

# 4) návrat o jednu migraci zpět (volitelně)
Update-Database 001_Sklad
```
> Ekvivalent s `dotnet ef` (spouštějte v adresáři projektu **DataEntity**):  
> `dotnet ef migrations add 001_Sklad` → `dotnet ef database update`.

### 5.3 Co migrace vytvoří
- Ve složce `DataEntity/Migrations` vzniknou soubory `*.cs` s metodami **Up/Down** (aplikovat/vrátit změny).
- EF Core si ukládá svůj stav do tabulky `__EFMigrationsHistory` v databázi.

---

## 6) Jak se podívat do DB ve Visual Studiu (kontrola dat)

1. **View → SQL Server Object Explorer (SSOX)**.
2. Rozbalte **(localdb)\MSSQLLocalDB → Databases → Sklad2025 → Tables**.
3. Na tabulce **dbo.Materialy** nebo **dbo.MerneJednotky** klikněte **pravým → View Data** (nebo **New Query…** a spustit `SELECT * FROM dbo.Materialy;`).  
4. Uvidíte vložené řádky, typy sloupců a případně FK vztahy (v **dbo.Materialy** najdete sloupec `MernaJednotkaId`).

> Pokud databáze chybí: spuštěním `Update-Database` se vytvoří. Pokud se nenačítají data, ujistěte se, že zapisujete do **téže** DB (`Initial Catalog=Sklad2025`).

---

## 7) Jak migrace fungují a k čemu jsou (podrobně)

**K čemu jsou:** Migrace jsou **verzovací kroky schématu** databáze. Udržují DB synchronní s C# modelem, umožňují **bezpečné změny** (přidat sloupce, změnit typy, přejmenovat tabulky) i **návrat zpět**.

### 7.1 Jak EF migraci vygeneruje
1. EF porovná **aktuální C# model** (entity + `OnModelCreating`) s posledním **ModelSnapshotem**.
2. Z rozdílů vygeneruje třídu s metodami:
   - **`Up()`** — jak změny **aplikovat** (např. `CreateTable`, `AddColumn`, `AddForeignKey`, `RenameTable`, `AlterColumn`, `CreateIndex`…).
   - **`Down()`** — jak změny **vrátit** (opačné kroky).
3. Vznikají tři soubory:
   - `…_<Název>.cs` — obsahuje `Up/Down`.
   - `…_<Název>.Designer.cs` — `BuildTargetModel` (otisk cílového modelu).
   - `<Context>ModelSnapshot.cs` — aktuální „snímek“ modelu pro další porovnávání.

> **Kde to najdu:** *Solution Explorer → DataEntity → Migrations*; otevřete `.cs` soubory.

### 7.2 Jak EF ví, které migrace už proběhly
- V databázi je systémová tabulka **`__EFMigrationsHistory`**.
- `Update-Database` aplikuje **všechny neaplikované** migrace v pořadí.

### 7.3 Běžné scénáře
- **Přejmenování** (`RenameTable`/`RenameColumn`) raději než `Drop + Create` (kvůli datům).
- **Změna NULLability** (`AlterColumn`); pozor na existující data.
- **Relace** (`AddForeignKey` + `CreateIndex`).
- **Seed** (`HasData`) — generuje `INSERT`/`UPDATE` v migracích.
- **Konkurence** — `[Timestamp]` `RowVersion` a ošetření `DbUpdateConcurrencyException`.

---

## 8) Relace (vztahy) — druhy, povinnosti a co používáme

### 8.1 Druhy relací
- **1:1** — záznam A má nejvýš jeden B (vzácné).
- **1:N** — jeden A má mnoho B (**nejčastější**).
- **M:N** — mnoho A má mnoho B (spojovací tabulka).

### 8.2 Povinné vs. nepovinné
- **Required (NOT NULL FK)** — vynucený vztah; běžně **Cascade** mazání.
- **Optional (NULL FK)** — vztah volitelný; na SQL Serveru často `NO ACTION`/`SET NULL`.

### 8.3 V našem projektu
- **`MernaJednotka (1) — (N) Material`**: `Material.MernaJednotkaId` je **NOT NULL** → **required**.  
- **`Material (1) — (N) Paleta`**: `Paleta.MaterialId` je **NULL** → **optional** (paleta může existovat bez přiřazeného materiálu).

> **Kontrola ve VS:** *View → SQL Server Object Explorer → Databases → Sklad2025 → Tables → Keys → Foreign Keys*.

---

## 9) Migrace v `Sklad.zip` (pro mapování úkolů)

Z `Sklad.zip` byly detekovány následující migrace:

- `20250929094916_001`
- `20250929101630_002`
- `20251006081422_003`
- `20251006083448_004`
- `20251006093510_005`
- `20251013083420_006`

> Číselná část je **timestamp**. V našem zadání budeme pro přehlednost odkazovat na **logiku** těchto migrací jako **001 až 006**.

---

## 10) Zadání pro studenty + řešení (navázané na ZIP)

### Úkol 0 — Založení řešení a instalace balíčků
**Zadání:** Vytvořte `Sklad_cv4` (WPF Application, .NET 9) a knihovnu `DataEntity` (.NET 9). Přidejte referenci `Sklad_cv4 → DataEntity`. Nainstalujte balíčky viz kap. 3 a přidejte `FodyWeavers.xml` do obou projektů.  
**Řešení:** Postupujte přesně dle kap. 2–3.  
**Kontrola v DB:** Zatím **žádná DB** — vytvoří se po první migraci.

---

### Úkol 1 — Entita `Material` + první migrace (001)
**Zadání:** Vytvořte entitu `Material` se sloupci `MaterialId (PK)`, `Nazev (nvarchar(60) not null)`, `MnozPoj (int not null)` a přidejte `DbSet<Material>`.  
**Řešení (kód):**
```csharp
[Table("Materialy")]
public class Material
{
    [Key] public int MaterialId { get; set; }
    [Required, StringLength(60)] public string Nazev { get; set; } = string.Empty;
    public int MnozPoj { get; set; } = 0;
}
```
**Migrace:**
```powershell
Add-Migration 001
Update-Database
```
**Kontrola ve VS:** *View → SQL Server Object Explorer → (localdb)\MSSQLLocalDB → Databases → Sklad2025 → Tables → dbo.Materialy → View Data*.

---

### Úkol 2 — Rozšíření `Material` + přidání `MernaJednotka` (002)
**Zadání:** Přidejte do `Material` `MnozDoPal`, `Datum (date)`, `Komentar` a FK `MernaJednotkaId`. Vytvořte entitu `MernaJednotka` s `Popis`.  
**Řešení:** Viz kap. 4.1–4.2 (kód výše).  
**Migrace:**
```powershell
Add-Migration 002
Update-Database
```
**Kontrola ve VS:** Zkontrolujte tabulky **dbo.Materialy** a **dbo.MerneJednotky** + FK v **Keys → Foreign Keys**.

---

### Úkol 3 — Změna NULLability `Material.Komentar` (003)
**Zadání:** Porovnejte chování migrace při změně reference typu na **nullable**.
```diff
- public string Komentar {{ get; set; }} = string.Empty;
+ public string? Komentar {{ get; set; }}   // nyní může být NULL
```
**Migrace:**
```powershell
Add-Migration 003
Update-Database
```
**Co se stane:** EF vygeneruje `ALTER TABLE ... ALTER COLUMN [Komentar] nvarchar(max) NULL`.  
**Kontrola ve VS:** *dbo.Materialy → Columns* u `Komentar` musí být **NULL**.

---

### Úkol 4 — Přejmenování tabulky měrných jednotek (004)
**Cíl:** Změnit název tabulky `MernaJednotka` → `MerneJednotky` a opravit FK v `Materialy`.  
**Proč:** Přejmenování je **bezpečný refaktoring** schématu bez ztráty dat.

**Kroky a řešení:**
1. V entitě `MernaJednotka` mějte atribut:
   ```csharp
   [Table("MerneJednotky")]
   public class MernaJednotka {{ /* …viz kap. 4.1… */ }}
   ```
2. Spusťte migraci:
   ```powershell
   Add-Migration 004
   Update-Database
   ```
3. **Co je v migraci (princip):** `DropForeignKey` (starý FK), `RenameTable("MerneJednotky")`, `AddForeignKey` (nový FK s `Cascade`).  
4. **Kontrola ve VS:** *SSOX → Tables → dbo.MerneJednotky* existuje a FK z `dbo.Materialy` míří na ni. **View Data** ověří obsah.

---

### Úkol 5 — `BaseModel` + `RowVersion` a `DatumVytvoreni` (005)
**Cíl:** Přidat optimistickou kontrolu souběhu a auditní sloupec.

**Řešení (kód — každý řádek komentovaný):**
```csharp
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DataEntity
{
    // Sdílený základ pro entity; zjednoduší přidávání společných sloupců.
    public abstract class BaseModel : IDataErrorInfo
    {
        // IDataErrorInfo dovolí UI (WPF) získat text chyby pro konkrétní property.
        public string Error => string.Empty;
        public string this[string columnName] => string.Empty; // jednoduchá prázdná implementace

        [Timestamp]                // 1) Konkurence: sloupec typu rowversion
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public DateTime DatumVytvoreni { get; set; } = DateTime.Now; // 2) Audit: kdy byl záznam vytvořen
    }
}
```
**Zapojení do entit:**
```csharp
public class Material : BaseModel {{ /* ostatní vlastnosti... */ }}
public class MernaJednotka : BaseModel {{ /* ostatní vlastnosti... */ }}
```

**Migrace:**
```powershell
Add-Migration 005
Update-Database
```
**Co je v migraci (princip):** `AddColumn` `DatumVytvoreni` a `RowVersion` do `Materialy` a `MerneJednotky`.  
**Jak chytat konflikty:**
```csharp
try {{ db.SaveChanges(); }}
catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
{{
    // Řádek změnil někdo jiný – řešte konflikt (obnovit, sloučit, informovat uživatele).
}}
```
**Kontrola ve VS:** V **dbo.Materialy** i **dbo.MerneJednotky** uvidíte nové sloupce.

---

### Úkol 6 — Entita `Paleta` + vztah k `Material` (1:N, optional) (006)
**Cíl:** Přidat tabulku `Palety` s volitelným FK na `Materialy`.

**Řešení (kód s komentáři):**
```csharp
using PropertyChanged;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntity.Data
{
    [AddINotifyPropertyChangedInterface]
    [Table("Palety")]
    public class Paleta : DataEntity.BaseModel // dědí RowVersion + DatumVytvoreni
    {
        [Key]
        public int PaletaId { get; set; }      // PK

        [Required] 
        public Enums.PaletaTyp Typ { get; set; }   // enum → int v DB

        [Required]
        public Enums.PaletaStav Stav { get; set; } // enum → int v DB

        [StringLength(10)]
        public string? AdresaUlozeni { get; set; } // NULL povoleno

        [Required, Range(0, int.MaxValue)]
        public int Mnozstvi { get; set; } = 0;

        // --- Relace: optional 1:N na Material ---
        public int? MaterialId { get; set; }                // NULL → optional vztah
        [ForeignKey(nameof(MaterialId))]
        public virtual Material? Material { get; set; }     // navigace (virtual pro lazy loading)
    }
}
```

**Enumy (do např. `DataEntity/Data/Enum/Enums.cs`):**
```csharp
using System.ComponentModel;

namespace DataEntity.Data
{
    public static class Enums
    {
        public enum PaletaTyp { [Description("Malá")] Mala, [Description("Střední")] Stredni, [Description("Velká")] Velka }
        public enum PaletaStav { [Description("Zaskladněno")] Zaskladneno, [Description("Vyskladněno")] Vyskladneno, [Description("V dopravě")] Doprava }
    }
}
```

**`SkladContext` (konfigurace relace a DbSet):**
```csharp
public DbSet<Paleta> Palety => Set<Paleta>();

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Paleta>()
        .HasOne(p => p.Material)
        .WithMany(m => m.Palety)
        .HasForeignKey(p => p.MaterialId)
        .OnDelete(DeleteBehavior.ClientSetNull); // při smazání Material → NULL do Paleta.MaterialId
}
```

**Doplnění do `Material`:**
```csharp
public virtual ObservableCollection<Paleta> Palety { get; set; } = new();
```

**Migrace:**
```powershell
Add-Migration 006
Update-Database
```
**Co je v migraci (princip):** `CreateTable("Palety")` se sloupci `PaletaId`, `Typ`, `Stav`, `AdresaUlozeni` (NULL), `Mnozstvi`, `DatumVytvoreni`, `RowVersion`, `MaterialId` (NULL) + `ForeignKey` na `Materialy`.  
**Kontrola ve VS:** *SSOX → dbo.Palety → View Data*; vyzkoušejte vložit řádek s/bez `MaterialId`.

---

## 11) Nejčastější potíže a jak je vyřešit

- **Add‑Migration: „Build failed“** → nejdřív opravte překlad (Ctrl+Shift+B).  
- **„Unable to create an object of type ‘SkladContext’“** → zkontrolujte balíčky EF, připojení v `OnConfiguring`, public konstruktor.  
- **Migrace do jiného projektu** → v PMC nastavte **Default project = DataEntity**.  
- **Nevidím data** → možná koukáte do jiné DB (jiný `Initial Catalog` v connection stringu).  
- **Lazy loading nefunguje** → `Microsoft.EntityFrameworkCore.Proxies` + `UseLazyLoadingProxies()` + `virtual` na navigacích.  
- **Konflikty při ukládání** → `[Timestamp] RowVersion` + `try/catch DbUpdateConcurrencyException`.

---

## 12) Shrnutí knihoven (co dělají a kde je používáme)

- **Microsoft.EntityFrameworkCore** — ORM (`DbContext`, `DbSet`, LINQ, migrace).  
- **Microsoft.EntityFrameworkCore.SqlServer** — provider pro SQL/LocalDB (`UseSqlServer`).  
- **Microsoft.EntityFrameworkCore.Design/Tools** — generování a spouštění migrací.  
- **Microsoft.EntityFrameworkCore.Proxies** — **lazy loading** (`UseLazyLoadingProxies`, `virtual`).  
- **PropertyChanged.Fody** — automatický `INotifyPropertyChanged` pro WPF (v entitách, ViewModelech).

---

## 13) Kompletní scénář (od založení po poslední migraci)

1. Založte **WPF Application** `Sklad_cv4` (.NET 9) + **Class Library** `DataEntity` (.NET 9).  
2. Nainstalujte balíčky a přidejte `FodyWeavers.xml`.  
3. Vytvořte entity `Material`, `MernaJednotka` a `SkladContext` (LocalDB + `UseLazyLoadingProxies`).  
4. **001** — `Materialy` (základní sloupce).  
5. **002** — rozšíření `Material` + entita `MernaJednotka` + FK.  
6. **003** — `Material.Komentar` → **nullable**.  
7. **004** — přejmenování tabulky měrných jednotek na `MerneJednotky` + oprava FK.  
8. **005** — `BaseModel` s `RowVersion` a `DatumVytvoreni` pro všechny entity.  
9. **006** — `Palety` (1:N k `Material`, **optional** FK).  
10. Po každé migraci **zkontrolujte DB ve VS**: *View → SQL Server Object Explorer → Databases → Sklad2025 → Tables*.
