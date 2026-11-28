using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Data;

// Fyller en tom databas med roller, demo-användare, kategorier, trådar och svar.
public static class SeedDataProvider
{
    public static async Task SeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        // Skapar databasfilen och tabellerna om de inte finns än.
        await context.Database.MigrateAsync();

        foreach (var role in new[] { Roles.Admin, Roles.Moderator })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await SeedAdminAsync(userManager, configuration);

        // Exempelinnehållet läggs bara in när databasen är tom.
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var lisa = await CreateDemoUserAsync(userManager, "lisa_k", 400);
        var gronaFingrar = await CreateDemoUserAsync(userManager, "grona_fingrar", 700, Roles.Moderator);
        var kockjohan = await CreateDemoUserAsync(userManager, "kockjohan", 200);
        var v70fan = await CreateDemoUserAsync(userManager, "v70fan", 90);
        var cinefil = await CreateDemoUserAsync(userManager, "cinefil", 30);

        var now = DateTime.Now;

        var gardening = new Category { Title = "Trädgård" };
        var food = new Category { Title = "Mat och dryck" };
        var cars = new Category { Title = "Fordon" };
        var movies = new Category { Title = "Film och serier" };
        var nature = new Category { Title = "Fiske och natur" };
        context.Categories.AddRange(gardening, food, cars, movies, nature);

        var hortensior = new Subject
        {
            Title = "Strul med mina hortensior", Category = gardening, Author = lisa, Date = now.AddHours(-5),
            BodyText = "Bladen har fått vita fläckar. Är det mögel? Hur får jag bort det utan gift?"
        };
        var appletrad = new Subject
        {
            Title = "När ska man beskära äppelträd?", Category = gardening, Author = gronaFingrar, Date = now.AddDays(-3),
            BodyText = "Jag brukar beskära i mars, men grannen säger att man ska göra det på sommaren. Vem har rätt?"
        };
        var salt = new Subject
        {
            Title = "Salt och peppar är guld!", Category = food, Author = kockjohan, Date = now.AddDays(-1),
            BodyText = "Man behöver inte krångla till det. Bra salt och nymald peppar räcker långt."
        };
        var volvo = new Subject
        {
            Title = "Volvo, redig bil", Category = cars, Author = v70fan, Date = now.AddDays(-2),
            BodyText = "Min V70 har gått 52 000 mil och startar fortfarande varje morgon. Någon som slår det?"
        };
        var gudfadern = new Subject
        {
            Title = "Gudfadern – överskattad?", Category = movies, Author = cinefil, Date = now.AddDays(-4),
            BodyText = "Jag såg den för första gången i helgen. Bra, men den bästa filmen någonsin? Tveksamt."
        };
        var gaddsjo = new Subject
        {
            Title = "Bästa gäddsjön i Värmland", Category = nature, Author = lisa, Date = now.AddDays(-6),
            BodyText = "Ska till Värmland i sommar. Tips på sjöar med mycket gädda?"
        };
        context.Subjects.AddRange(hortensior, appletrad, salt, volvo, gudfadern, gaddsjo);

        context.Replies.AddRange(
            new Reply
            {
                Subject = hortensior, Author = gronaFingrar, Date = now.AddHours(-4),
                BodyText = "Låter som mjöldagg. Spraya med mjölk och vatten, 1 del mjölk på 9 delar vatten, en gång i veckan."
            },
            new Reply
            {
                Subject = hortensior, Author = lisa, Date = now.AddHours(-3),
                BodyText = "Tack! Jag testar i kväll och återkommer."
            },
            new Reply
            {
                Subject = appletrad, Author = lisa, Date = now.AddDays(-2),
                BodyText = "Vinterbeskärning ger mer tillväxt och sommarbeskärning lugnar trädet. Båda har rätt!"
            },
            new Reply
            {
                Subject = volvo, Author = cinefil, Date = now.AddDays(-1),
                BodyText = "Min 240 har gått 70 000 mil. Den rostar mer än den rullar, men den rullar."
            },
            new Reply
            {
                Subject = gudfadern, Author = kockjohan, Date = now.AddDays(-3),
                BodyText = "Del två är bättre. Kom ihåg att du hörde det här först."
            });

        await context.SaveChangesAsync();
    }

    // Admin skapas bara om användarnamn och lösenord finns i inställningarna (user secrets).
    private static async Task SeedAdminAsync(UserManager<AppUser> userManager, IConfiguration configuration)
    {
        var userName = configuration["Admin:UserName"];
        var password = configuration["Admin:Password"];

        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
        {
            return;
        }

        if (await userManager.FindByNameAsync(userName) != null)
        {
            return;
        }

        var admin = new AppUser { UserName = userName };
        var result = await userManager.CreateAsync(admin, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }

    // Demo-användarna får inget lösenord, så det går inte att logga in som dem.
    private static async Task<AppUser> CreateDemoUserAsync(UserManager<AppUser> userManager, string userName,
        int daysAgo, string? role = null)
    {
        var user = new AppUser { UserName = userName, Joined = DateTime.Now.AddDays(-daysAgo) };
        await userManager.CreateAsync(user);

        if (role != null)
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user;
    }
}
