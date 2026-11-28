using BraSurr.Models;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Data;

public class SeedDataProvider
{
    
    public static Category GetOrAddCategory(AppDbContext context, string title)
    {
        var category = context.Categories.FirstOrDefault(c => c.Title == title);
        if (category == null)
        {
            category = new Category() { Title = title };
            context.Categories.Add(category);
            context.SaveChanges();
        }

        return category;
    }
    
    public static void AddSubject(AppDbContext context, string title, string body, Category category)
    {
        var subject = context.Subjects.FirstOrDefault(c => c.Title == title);
        if (subject == null)
        {
            subject = new Subject() { Title = title, BodyText = body, CategoryId = category.Id };
            context.Subjects.Add(subject);
            context.SaveChanges();
        }
    }
    
    public static void Seed(WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var ctx = scope.ServiceProvider.GetService<AppDbContext>();
            if (ctx != null)
            {
                // Skapar databasfilen och tabellerna om de inte finns än.
                ctx.Database.Migrate();

                var gardening = GetOrAddCategory(ctx, "Trädgårding");
                var food = GetOrAddCategory(ctx, "Mat" );
                var toys = GetOrAddCategory(ctx, "Leksaker");
                var cars = GetOrAddCategory(ctx, "Bilar");
                var movies = GetOrAddCategory(ctx, "Film");
                var fishing = GetOrAddCategory(ctx, "Fiske");
                var snooker = GetOrAddCategory(ctx, "Snooker");
                var nature = GetOrAddCategory(ctx, "Natur");


                AddSubject(ctx, "Äppleträd", "Hjälp mig med mina träd, ska de se ut såhär?", gardening);
                AddSubject(ctx, "Gräsmattan", "Detta är en redig matta!, med endast gödsel och 150 kubukmeter vatten om dagen.", gardening);
                AddSubject(ctx, "Strul med mina hortensior", "Är det mögel? Hur får jag bort det?", gardening);
                
                AddSubject(ctx, "Salt och peppar är guld!", "Stor rekommendation!", food);
                AddSubject(ctx, "Lego är för dyrt nu för tiden.", "Jag kan inte tro det!", toys);
                AddSubject(ctx, "Volvo, redig bil", "Så billig, så bra, så snabb.", cars);
                AddSubject(ctx, "Gudfadern", "Jag bryr mig ej.", movies);
            }
        }
    }
}