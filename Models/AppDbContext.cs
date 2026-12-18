using Microsoft.EntityFrameworkCore;

namespace Uppfinnaren.Models;

public class AppDbContext : DbContext
{
    //EnsureCreated ser till att allting skapas i OnModelCreating
    public AppDbContext(DbContextOptions<AppDbContext> options) : base (options)
    {
        this.Database.EnsureCreated();
    }
    //Vilka klasser som jag vill hantera i min Databas
    public DbSet<Creation> Creations { get; set; } = null!;
    public DbSet<CreationCategory> CreationCategories { get; set; } = null!;

    //Skapar all data här 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CreationCategory>().HasData(
            
            new CreationCategory { CreationCategoryID = 1, Name = "Köksverktyg", CategoryImage = "/img/Kök_Img.jpg"},
            new CreationCategory { CreationCategoryID = 2, Name = "Utomhus", CategoryImage = "/img/Ute_Img.jpg" },
            new CreationCategory { CreationCategoryID = 3, Name = "Smått o gott", CategoryImage = "/img/SmåttOGott_Img.jpg" },
            new CreationCategory { CreationCategoryID = 4, Name = "Möbler", CategoryImage = "/img/Möbler_Img.jpg" },
            new CreationCategory { CreationCategoryID = 5, Name = "För Barn", CategoryImage = "/img/Barn_Img.jpg" }

        );

        modelBuilder.Entity<Creation>().HasData(
            new Creation {CreationCategoryID = 1, Title = "Fruktskål", Material = "Bok", Description = "En fruktskål", CreationID = 1, ImageUrl = "/img/kök/fruktskål.jpg" },
            new Creation { CreationCategoryID = 1, Title = "Bestick", Material = "Div. restmaterial", Description = "Roliga bestick gjorde från restmaterial. Välj roliga ansikten eller vanliga traditionella träbestick. ", CreationID = 2, ImageUrl = "/img/kök/bestick.jpg" },
            new Creation { CreationCategoryID = 1, Title = "Kavlar", Material = "Björk", Description = "Kavlar med fina mönster. Gör bakningen ännu roligare, eller kanske lek med playdoh med barnen!", CreationID = 3, ImageUrl = "/img/kök/kavlar.jpg" },
            new Creation { CreationCategoryID = 1, Title = "Mortel", Material = "Ek", Description = "Fin mortel.", CreationID = 4, ImageUrl = "/img/kök/mortel.jpg" },
            new Creation { CreationCategoryID = 2, Title = "Blomlåda", Material = "Björk", Description = "En rolig hästformad blomlåda för en mer lekfull trädgård.", CreationID = 5, ImageUrl = "/img/ute/blomlåda_häst.jpg" },
            new Creation { CreationCategoryID = 2, Title = "Fågelholk", Material = "Ek", Description = "Busig fågelholk med färgglada dekorationer.", CreationID = 6, ImageUrl = "/img/ute/fågelholk.jpg" },
            new Creation { CreationCategoryID = 2, Title = "Vindspel", Material = "Div. restmaterial", Description = "Sitt och njut och lyssna på när vinden spelar sin musik på detta söta vindspel med fiskar.", CreationID = 7, ImageUrl = "/img/ute/vindspel_fisk.jpg" },
            new Creation { CreationCategoryID = 2, Title = "Fågelbord", Material = "Ek", Description = "Ett enkelt och rustikt fågelbord för alla de små hungriga fåglarna där ute.", CreationID = 8, ImageUrl = "/img/ute/fågelbord.jpg" },
            new Creation { CreationCategoryID = 3, Title = "Fisk", Material = "Div. restmaterial", Description = "Roliga unika små fiska gjorda av restmaterial från andra projekt. Ingen fisk är den andra lik.", CreationID = 9, ImageUrl = "/img/småttogott/fisk.jpg" },
            new Creation { CreationCategoryID = 3, Title = "Hus", Material = "Div. restmaterial", Description = "Hus i olika färger och former. Gjorde i restmaterial från andra projekt. Vill du ha ett som ser ut som ditt egna hus så är det bara att beställa.", CreationID = 10, ImageUrl = "/img/småttogott/minihus.jpg" },
            new Creation { CreationCategoryID = 3, Title = "Gran", Material = "Kastanj", Description = "Trevlig liten gran gjord i kastanj med naturliga former och svepande mönster.", CreationID = 11, ImageUrl = "/img/småttogott/gran.jpg" },
            new Creation { CreationCategoryID = 3, Title = "Tomte", Material = "Div. restmaterial", Description = "Pynta och gör fint där hemma inför julen med en söt liten tomte!", CreationID = 12, ImageUrl = "/img/småttogott/tomte.jpg" },
            new Creation { CreationCategoryID = 4, Title = "Hörnhylla", Material = "Tik", Description = "Du kanske inte får sätta Baby där, men denna rustika hylla kan du lätt montera i ett hörn i huset.", CreationID = 13, ImageUrl = "/img/möbler/hylla_hörn.jpg" },
            new Creation { CreationCategoryID = 4, Title = "Gul stol", Material = "Ek", Description = "Härlig och glad stol för dig som vill skapa lite mer liv i hemmet.", CreationID = 14, ImageUrl = "/img/möbler/gul_stol.jpg" },
            new Creation { CreationCategoryID = 4, Title = "Litet bord", Material = "Ek", Description = "Litet rustikt bord i stammens naturliga form. Ta in en del av skogen i hemmet!", CreationID = 15, ImageUrl = "/img/möbler/bord_naturell.jpg" },
            new Creation { CreationCategoryID = 4, Title = "Gungstol", Material = "Kastanj", Description = "Härlig rustik gungstol. Starta musiken, luta dig tillbaka och gunga i takt till dina favoritlåtar i denna klassiska gungstol.", CreationID = 16, ImageUrl = "/img/möbler/gungstol.jpg" },
            new Creation { CreationCategoryID = 5, Title = "Läroblock", Material = "Kastanj", Description = "Färg, form och siffror - allt som de minsta behöver lära sig. Roliga block med härliga färger så även de ovilliga är med och leker och lär.", CreationID = 17, ImageUrl = "/img/barn/läroblock.jpg" },
            new Creation { CreationCategoryID = 5, Title = "Tåg", Material = "Ek", Description = "Klassiskt litet tåg att åka runt med i världen - eller i alla fall i vardagsrummet!", CreationID = 18, ImageUrl = "/img/barn/tåg.jpg" },
            new Creation { CreationCategoryID = 5, Title = "Dinosaurier", Material = "Div. restmaterial", Description = "När du får dessa dinosaurier i handen kan du inte hjälpa att sätta dig på knä och ryta med de små barnen. Välj mellan allt från Triceratops till T-Rex.", CreationID = 19, ImageUrl = "/img/barn/dinosaurier.jpg" },
            new Creation { CreationCategoryID = 5, Title = "Gunghäst", Material = "Ek", Description = "Man är aldrig för liten för en gungstol, men det är väl ändå roligare när den är formad som en häst?", CreationID = 20, ImageUrl = "/img/barn/gunghäst.jpg" }



        );
    }
}

