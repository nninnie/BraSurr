using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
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

        // SQLite skapar inte mappar själv. På Azure ligger databasen i en egen mapp
        // (till exempel D:\home\data), så mappen skapas här om den saknas.
        var dataSource = new SqliteConnectionStringBuilder(context.Database.GetConnectionString()).DataSource;
        var folder = Path.GetDirectoryName(Path.GetFullPath(dataSource));
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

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
        await SeedDemoAccountsAsync(userManager, configuration);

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

        var chat = NewCategory("Allmänt surr", "Prata om allt och inget", "Surr", 1);
        var meta = NewCategory("Om Bra Surr", "Frågor, idéer och buggar om forumet", "Surr", 2);
        var gardening = NewCategory("Trädgård", "Odling, gräsmattor och allt som växer", "Hem och fritid", 3);
        var food = NewCategory("Mat och dryck", "Recept, restauranger och kryddor", "Hem och fritid", 4);
        var nature = NewCategory("Fiske och natur", "Friluftsliv, fiske och djur", "Hem och fritid", 5);
        var cars = NewCategory("Fordon", "Bilar, mc och motorsnack", "Teknik och kultur", 6);
        var movies = NewCategory("Film och serier", "Recensioner och tips", "Teknik och kultur", 7);
        var code = NewCategory("Programmering", "C#, .NET, webb och allt däremellan", "Teknik och kultur", 8);
        context.Categories.AddRange(chat, meta, gardening, food, nature, cars, movies, code);

        // En lång tråd, så att sidbläddringen syns.
        var music = new Subject
        {
            Title = "Vad lyssnar ni på just nu?", Category = chat, Author = cinefil, Date = now.AddDays(-2),
            BodyText = "Skriv vad som går i lurarna just nu. Jag börjar: filmmusik från Hans Zimmer."
        };
        string[] musicReplies =
        [
            "Lugn jazz medan jag kodar.", "Svensk hiphop, alltid.", "En podd om trädgårdsdesign, räknas det?",
            "Absolut räknas det!", "Gammal synthpop från 80-talet.", "Lo-fi beats när jag pluggar.",
            "Melodifestivalen, på repeat, skäms inte.", "Ljudet av min V70 som startar.", "Klassiskt. Mest Bach.",
            "Metal på gymmet, jazz hemma.", "Samma låt i tre timmar. Det är fokus.", "Ljudbok om rymden.",
            "Visor av Cornelis.", "Regnljud från en app.", "Film-soundtracks, precis som trådstartaren.",
            "Inget alls, jag gillar tystnad.", "Någon som har tips på bra podd om C#?"
        ];
        var musicAuthors = new[] { lisa, gronaFingrar, kockjohan, v70fan, cinefil };
        for (var i = 0; i < musicReplies.Length; i++)
        {
            context.Replies.Add(new Reply
            {
                Subject = music, Author = musicAuthors[i % musicAuthors.Length],
                Date = now.AddDays(-2).AddHours(i * 2 + 1), BodyText = musicReplies[i]
            });
        }
        context.Replies.Add(new Reply
        {
            Subject = music, Author = v70fan, Date = now.AddMinutes(-30),
            BodyText = "[citat=kockjohan]Ljudet av min V70 som startar.[/citat]\nÄntligen någon som förstår! Bästa ljudet som finns."
        });

        var welcome = new Subject
        {
            Title = "Välkommen till Bra Surr!", Category = meta, Author = gronaFingrar, Date = now.AddDays(-10),
            BodyText = "Här kan du ställa frågor om forumet. Var schyssta mot varandra, så blir det bra surr."
        };
        var csharp = new Subject
        {
            Title = "Bästa sättet att lära sig C#?", Category = code, Author = kockjohan, Date = now.AddDays(-1),
            BodyText = "Jag vill lära mig C# och .NET. Ska jag börja med konsolappar eller direkt med webben?"
        };
        context.Subjects.AddRange(music, welcome, csharp);
        context.Replies.Add(new Reply
        {
            Subject = csharp, Author = lisa, Date = now.AddHours(-20),
            BodyText = "Börja med konsolappar och objektorientering. Sedan ASP.NET Core MVC, så förstår du vad som händer."
        });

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

        // Senaste aktivitet = tiden för det senaste svaret, eller när tråden startades.
        foreach (var subject in await context.Subjects.Include(s => s.Replies).ToListAsync())
        {
            subject.LastActivity = subject.Replies.Count > 0 ? subject.Replies.Max(r => r.Date) : subject.Date;
        }
        await context.SaveChangesAsync();
    }

    private static Category NewCategory(string title, string description, string section, int sortOrder)
    {
        return new Category { Title = title, Description = description, Section = section, SortOrder = sortOrder };
    }

    // Admin skapas bara om användarnamn och lösenord finns i inställningarna (user secrets eller Azure).
    private static async Task SeedAdminAsync(UserManager<AppUser> userManager, IConfiguration configuration)
    {
        var userName = configuration["Admin:UserName"];
        var password = configuration["Admin:Password"];

        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
        {
            return;
        }

        await CreateLoginUserAsync(userManager, userName, password, Roles.Admin);
    }

    // Två demokonton som alla besökare får använda: en vanlig medlem och en moderator.
    // De skapas bara om Demo:Password finns i inställningarna. Lösenordet visas på inloggningssidan.
    public const string DemoUserName = "demo";
    public const string DemoModeratorName = "demo_mod";

    private static async Task SeedDemoAccountsAsync(UserManager<AppUser> userManager, IConfiguration configuration)
    {
        var password = configuration["Demo:Password"];
        if (string.IsNullOrEmpty(password))
        {
            return;
        }

        var demo = await CreateLoginUserAsync(userManager, DemoUserName, password, null);
        var demoModerator = await CreateLoginUserAsync(userManager, DemoModeratorName, password, Roles.Moderator);

        // Lösenordet är offentligt, så kontona ska inte kunna låsas av någon som skriver fel lösenord.
        foreach (var user in new[] { demo, demoModerator })
        {
            if (user != null)
            {
                await userManager.SetLockoutEnabledAsync(user, false);
            }
        }
    }

    // Skapar en användare som kan logga in, om den inte redan finns.
    private static async Task<AppUser?> CreateLoginUserAsync(UserManager<AppUser> userManager, string userName,
        string password, string? role)
    {
        var existing = await userManager.FindByNameAsync(userName);
        if (existing != null)
        {
            return existing;
        }

        var user = new AppUser { UserName = userName };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return null;
        }

        if (role != null)
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user;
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
