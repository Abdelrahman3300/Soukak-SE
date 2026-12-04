<h1 align="center">Soukak-SE
</h1>

<p align="center">
  Find clothing stores and products in Egypt, all in one place.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-MVC-512BD4?logo=dotnet" />
  <img src="https://img.shields.io/badge/Blazor-Interactive-512BD4?logo=blazor" />
  <img src="https://img.shields.io/badge/SQL%20Server-Database-CC2927?logo=microsoftsqlserver" />
  <img src="https://img.shields.io/badge/Status-In%20Development-orange" />
</p>

## About

Libsy connects clothing stores with customers in Egypt. Customers search for products and stores, view store profiles, and leave reviews and comments.

Stores do not sell on the platform. They only list products and manage their profile.

## Features

- 🔍 Search for clothing products and stores
- 🏪 Store profiles with info, location, contact, and products
- ⭐ Customer reviews, ratings, and comments
- 📊 Store owner dashboard to manage profile and products
- 🌐 SEO-friendly pages (clean URLs, meta tags, sitemap)
- 🌍 Arabic and English support

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | C#, ASP.NET Core MVC |
| Frontend | Razor Views, Blazor |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Auth | ASP.NET Core Identity |

## SEO

- Clean URLs like `/stores/store-name`
- Unique title and meta description per page
- JSON-LD structured data for stores and reviews
- Auto-generated `sitemap.xml` and `robots.txt`

## Getting Started

**Prerequisites:** .NET SDK, SQL Server, Git

**1. Clone the repository**
```bash
git clone https://github.com/Abdelrahman3300/libsy.git
cd libsy
```

**2. Set the connection string** in `appsettings.json`
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=Libsy;Trusted_Connection=True;TrustServerCertificate=True"
}
```

**3. Restore and build**
```bash
dotnet restore
dotnet build
```

**4. Create the database**
```bash
dotnet ef database update
```

**5. Run the project**
```bash
dotnet run
```
Open the URL shown in the terminal (for example `https://localhost:5001`).

## Roadmap

- [ ] "Stores near me" search with map
- [ ] Verified store badge
- [ ] Product image uploads
- [ ] Reporting for fake reviews

## License

MIT
