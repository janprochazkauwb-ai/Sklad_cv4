using DataEntity.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity
{
    public class SkladContext : DbContext
    {
        public DbSet<Material> Materialy => Set<Material>();
        public DbSet<MerneJednotky> MerneJednotky => Set<MerneJednotky>();
        //DbSet je jako „police“ v databázi, kde jsou uložené všechny materiály (Materialy) a měrné jednotky (MerneJednotky).
        //Pomocí těchto vlastností můžeš v programu snadno přidávat, hledat, upravovat nebo mazat materiály a měrné jednotky
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=(localdb)\\MSSQLLocalDB;" +
                    "Initial Catalog=Sklad2025;" +
                    "Integrated Security=True;" +
                    "TrustServerCertificate=True").UseLazyLoadingProxies();
                //•	UseSqlServer – používá databázi Microsoft SQL Server, konkrétně „Sklad2025“ na tvém počítači
                //Integrated Security = True – přihlášení do databáze probíhá automaticky, bez zadávání jména a hesla.
                //UseLazyLoadingProxies() – umožňuje programu načítat data „líně“, tedy až když je opravdu potřebuje(šetří paměť a čas).
            }
        }
        public void Seed()
        {
            if (MerneJednotky.Any())
            {
                return;
            }

            var mjKS = new MerneJednotky { Popis = "ks" };
            var mjKg = new MerneJednotky { Popis = "kg" };
            var mjM3 = new MerneJednotky { Popis = "m3" };

            var materialSroub = new Material
            {
                Nazev = "Šroub 4x50",
                MnozPoj = 100,
                MnozDoPal = 500,
                MernaJednotka = mjKS,
            };

            var materialHrebik = new Material
            {
                Nazev = "Hřebík 100mm",
                MnozPoj = 200,
                MnozDoPal = 1000,
                MernaJednotka = mjKS,
            };
        }
    }
}