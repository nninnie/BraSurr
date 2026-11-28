# 💬 Bra Surr - Ninnie Dahlström

**Live:** https://brasurr-ninnie-bkf7g5ecevacb8f3.swedencentral-01.azurewebsites.net · **Kod:** https://github.com/nninnie/BraSurr · **Portfolio:** https://nninnie.se

> **Testa direkt:** logga in med `demo` (medlem) eller `demo_mod` (moderator). Lösenordet står på inloggningssidan.
> Första sidladdningen kan ta en halv minut, eftersom gratisplanen i Azure somnar när ingen använder den.

<p align="center">
  <img src="docs/bra-surr-start.png" alt="Startsidan i Bra Surr med kategorier i sektioner" width="1100"/>
</p>

Ett svenskt diskussionsforum i stil med Flashback, byggt med **ASP.NET Core MVC**, **Entity Framework Core** och **SQLite**.
Medlemmar kan starta trådar, svara, citera varandra, söka och anmäla inlägg. Moderatorer kan fästa, låsa och radera.

---

## 🌱 Bakgrund

Bra Surr började som **BlixtSchack** i kursen **Agil systemutveckling** på YH Akademin. Kursen handlade om att arbeta agilt i grupp, med sprintar, working agreement och retrospektiv. Målet var inte att bli klara med appen, så vi hann bygga grunden.

Efter kursen byggde jag färdigt forumet själv tillsammans med **Claude** (AI). Syftet var att lära mig arbeta med en AI-assistent i ett riktigt projekt: vad den kan göra, hur man styr den och hur man granskar det den gör. Det här har jag gjort:

- bytt namn och gett forumet en egen design i mörkt tema,
- täppt till säkerhetshål och rättat buggar,
- byggt det som saknades för ett riktigt forum: medlemmar, citat, sök, sidor och moderering,
- skrivit tester för det viktigaste.

Varje del är gjord i en egen branch, och jag har gått igenom och godkänt varje steg.

---

## ✨ Funktionalitet

### 🗂️ Kategorier och trådar
- Startsidan visar kategorierna i sektioner, med antal trådar, antal inlägg och senaste inlägg
- En glödande prick visar kategorier där något har skrivits det senaste dygnet
- Trådlistan kan sorteras på senaste aktivitet, nyaste, flest svar eller A–Ö
- Fästa trådar ligger alltid överst

### 💬 Inlägg och citat
- Inläggen numreras #1, #2, #3 som på Flashback, och varje inlägg har en egen länk
- Bredvid inlägget syns författare, roll, år för registrering och antal inlägg
- **Citera** lägger `[citat=namn]text[/citat]` i svarsrutan, och citatet visas som en ruta med lila kant
- Citat i citat fungerar, och gamla citat tas bort när man citerar igen
- All text HTML-kodas innan citaten byts ut, så ingen kan skriva in egen HTML eller script

<p align="center">
  <img src="docs/bra-surr-trad.png" alt="En tråd med numrerade inlägg och ett citat" width="1100"/>
</p>

### 👤 Medlemmar
- Registrering och inloggning med **ASP.NET Core Identity** (lösenordshash, låsning efter för många försök)
- Man måste vara inloggad för att skriva
- Profilsida med medlemsdatum, antal inlägg och senaste trådar

### 🔎 Sök
- Söker i trådrubriker, trådstarter och svar
- Varje träff visar ett utdrag och länkar till rätt sida och inlägg

### 🛡️ Moderering
- Rollerna **Admin** och **Moderator**
- Moderatorer kan fästa, låsa och radera trådar och radera svar
- Medlemmar kan anmäla inlägg, och anmälningarna samlas på sidan **Moderering**
- Admin kan skapa och radera kategorier och göra medlemmar till moderatorer
- Ordfilter och spärr mot att samma text skickas flera gånger inom tio minuter

### 🌙 Design
- Eget mörkt tema utan ramverk: svart, blått, lila och en glödlinje, samma färgfamilj som [nninnie.se](https://nninnie.se)
- Täta forumtabeller som på Flashback
- Mobilanpassat, med sökrutan på egen rad och författaren ovanför texten

---

## 🧱 Arkitektur

Projektet följer **MVC** (Model – View – Controller).

| Mapp | Innehåll |
|---|---|
| `Models/` | Databasmodellerna `Category`, `Subject` (tråd), `Reply` (svar), `Report` (anmälan) och `AppUser`, plus vymodeller |
| `Controllers/` | En controller per del: kategorier, trådar, svar, sök, konto, medlemmar, moderering och felsidor |
| `Views/` | Razor-vyer. `_Layout.cshtml` är ramen och `_Pager.cshtml` är sidbläddringen |
| `Data/` | `AppDbContext` (EF Core + Identity) och `SeedDataProvider` med exempeldata |
| `Utils/` | Små hjälpklasser: citat (`PostFormatter`), sidor (`Paging`), sök (`SearchText`), tid och roller |
| `Migrations/` | Databasens historik. Databasen skapas automatiskt vid start |
| `wwwroot/` | `css/site.css` och favicon |

### 🔐 Säkerhet
- **Antiforgery-token** på alla formulär, så att andra webbplatser inte kan skicka formulär i användarens namn
- Allt som ändrar något går via **POST** och kräver rätt roll (`[Authorize(Roles = ...)]`)
- Admin-lösenordet ligger i **user secrets**, inte i koden
- Inloggningen skickar bara vidare till lokala adresser (`Url.IsLocalUrl`)
- Sökordet escapas, så att `%` och `_` inte blir jokertecken

---

## ♿ Tillgänglighet

- `lang="sv"` och semantisk HTML (`header`, `main`, `nav`, `article`, `aside`, `footer`)
- Skip-link till innehållet
- Synlig fokusmarkering med `:focus-visible`
- Etiketter (`label`) på alla fält, också de som bara skärmläsare ser
- Anmälningsrutan öppnas med `<details>`, utan JavaScript

---

## 🧪 Tester

28 tester med **MSTest**:

- **Säkerhet:** varje åtgärd kräver rätt roll och POST
- **Citat:** HTML kodas, citat blir rutor, citat i citat och radbrytningar
- **Sök:** sökmönster och utdrag
- **Sidor:** antal sidor och sidnummer utanför intervallet
- **Kategorier:** skapa en kategori i en databas i minnet

```
dotnet test
```

---

## 🧰 Tekniker

- C# och .NET 10
- ASP.NET Core MVC med Razor
- Entity Framework Core med SQLite
- ASP.NET Core Identity
- MSTest
- HTML och CSS (utan ramverk)

---

## 📁 Projektstruktur

```
BraSurr/
├── BraSurr/                 # webbappen
│   ├── Controllers/
│   ├── Data/                # AppDbContext och exempeldata
│   ├── Migrations/
│   ├── Models/
│   ├── Utils/
│   ├── Views/
│   ├── wwwroot/             # site.css och favicon
│   └── Program.cs           # tjänster, Identity och routing
├── BraSurr.Tests/           # MSTest
├── docs/                    # skärmbilder till README
└── BraSurr.sln
```

---

## 🛠️ Kör lokalt

Du behöver [.NET 10 SDK](https://dotnet.microsoft.com/download).

1. Klona projektet
2. Starta appen:
   ```
   cd BraSurr
   dotnet run
   ```
3. Öppna http://localhost:5181

Databasen `brasurr.db` skapas automatiskt med exempeldata första gången.

**Admin (valfritt):** spara ett användarnamn och lösenord i user secrets innan du startar. Admin skapas då vid start.

```
cd BraSurr
dotnet user-secrets init
dotnet user-secrets set "Admin:UserName" "ditt-namn"
dotnet user-secrets set "Admin:Password" "ditt-lösenord"
```

**Demokonton (valfritt):** sätt ett lösenord för `demo` och `demo_mod`, så visas de på inloggningssidan.

```
dotnet user-secrets set "Demo:Password" "demo1234"
```

---

## ☁️ Publicerad på Azure

Live-demon ligger på **Azure App Service** (Windows, gratisplanen F1, Sweden Central) och publiceras från Visual Studio med **Publish**.

Inställningarna ligger i Azure under **Settings → Environment variables**, inte i koden. `__` (två understreck) betyder samma sak som `:` i `appsettings.json`.

| Inställning | Värde | Varför |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | `Data Source=D:\home\data\brasurr.db` | Databasen ligger utanför appens mapp och skrivs inte över vid nästa publicering |
| `WEBSITE_TIME_ZONE` | `W. Europe Standard Time` | Svensk tid i stället för UTC |
| `Admin__UserName` / `Admin__Password` | hemligt | Adminkontot skapas vid start |
| `Demo__Password` | offentligt | Demokontona `demo` och `demo_mod` skapas och visas på inloggningssidan |

Så gick publiceringen till:

1. Högerklicka på projektet **BraSurr** → **Publish** → **Azure** → **Azure App Service (Windows)**
2. **Create new**: ny resursgrupp och en hosting-plan med storleken **Free (F1)**
3. Lägg in inställningarna ovan i Azure-portalen och klicka **Apply** → **Confirm**
4. Klicka **Publish** i Visual Studio

SQLite skapar inte mappar själv, så appen skapar mappen för databasen vid start. Sedan skapas tabellerna med migreringarna och fylls med exempeldata.

---

## 🧩 Arbetssätt och lärdomar

- **En branch per funktion** och **Conventional Commits** på svenska (`fix:`, `feat:`, `design:`, `docs:`)
- **Små steg:** säkerhet först, sedan medlemmar, forumvy, sök, moderering och sist design
- **Designa först:** skisser som bilder innan något byggdes

Lärdomar:

- Säkerhet måste finnas från början. Det räcker inte att dölja en knapp, metoden i controllern måste också vara skyddad
- `section` och `page` är reserverade ord i Razor
- Att HTML-koda först och sedan byta ut citat är enklare och säkrare än att rensa HTML efteråt
- AI är ett bra verktyg när jag förstår och godkänner varje steg
- I Azure måste man kolla storleken på hosting-planen. Standardvalet S1 kostar pengar, men Free (F1) räcker för en demo
- Inställningarna i Azure sparas först när man klickar **Apply** längst ner och **Confirm**

---

## ✍️ Utvecklat av
**Ninnie Dahlström** · [nninnie.se](https://nninnie.se) · [GitHub](https://github.com/nninnie) · [LinkedIn](https://linkedin.com/in/ninnie-dahlstrom)

Grundkoden (BlixtSchack) skrevs i grupp under kursen Agil systemutveckling på YH Akademin.
