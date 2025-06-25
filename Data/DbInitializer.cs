using graduation.Models;
using Microsoft.EntityFrameworkCore;

public static class DbInitializer
{
    public static void Initialize(graduationDbContext context)
    {/*
        context.Database.EnsureCreated();
        // Remove all Stores
        context.Stores.RemoveRange(context.Stores);
        // Remove all Products
        context.Products.RemoveRange(context.Products);
        // Remove all Categories
        context.Categories.RemoveRange(context.Categories);
        // Remove all Customers
        context.Customers.RemoveRange(context.Customers);
        // Remove all Locations
        context.Locations.RemoveRange(context.Locations);

        context.SaveChanges();

      
        
        context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('[Stores]', RESEED, 0)");
        context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('[Products]', RESEED, 0)");
        */
        // Seed Locations
        var locationNames = new[] { "Nasr City", "Shubra", "New Cairo", "Heliopolis", "Mohandessin", "Maadi" };
        var locations = locationNames
            .Select(loc => new Locations { City = loc, Ward = null })
            .ToList();

        // Only add locations if not already present
        foreach (var loc in locations)
        {
            if (!context.Locations.Any(l => l.City == loc.City))
                context.Locations.Add(loc);
        }
        context.SaveChanges();

        // Seed Categories
        if (!context.Categories.Any())
        {
            var categories = new Categories[]
            {
                new Categories { Name = "Suits", IsActive = true },
                new Categories { Name = "Blazers", IsActive = true },
                new Categories { Name = "Accessories", IsActive = true },
                new Categories { Name = "Winter Jackets", IsActive = true },
                new Categories { Name = "Casual Wear", IsActive = true }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();
        }
        // Get location entities from DB to assign to stores
        var dbLocations = context.Locations.ToList();
        // After getting dbLocations, get all categories to assign to stores
        var dbCategories = context.Categories.ToList();
        // Seed Stores
        if (!context.Stores.Any())
        {
            Stores[] stores =
            {
                new Stores
                {
                    Name = "Guangzhou Senyu Trading Co., Ltd.",
                    PhoneNumber = "+20 100 123 4567",
                    Email = "senyu@guangzhoutrading.cn",
                    Password = "SenyuPass123",
                    Description = "Guangzhou Senyu Trading Co., Ltd. is located in Guangzhou and specializes in high-quality exports.",
                    TaxNumber = "TX7845120",
                    LinkLocation = "https://goo.gl/maps/example1",
                    LogoUrl = "https://sc02.alicdn.com/kf/Hc317ce72af4540ac8b18c5232d46f9f7i.jpg",
                    Locations = dbLocations.Where(l => l.City == "Nasr City").ToList(),
                    Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                },
                new Stores
                {
                    Name = "Quanzhou Chengzheng Trading Co., Ltd",
                    PhoneNumber = "+20 111 456 7890",
                    Email = "contact@chengzhengtrading.cn",
                    Password = "Cheng2024!",
                    Description = "Quanzhou Chengzheng Trading Co., Ltd. is a key player in Fujian province’s wholesale garment industry.",
                    TaxNumber = "TX4561237",
                    LinkLocation = "https://goo.gl/maps/example2",
                    LogoUrl = "https://sc02.alicdn.com/kf/He2f93eba0f9a49068026994f2720d71e6.png",
                    Locations = dbLocations.Where(l => l.City == "Shubra").ToList(),
                    Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }

                },
                new Stores
                {
                    Name = "Tongxiang Jiatuo Trading Co., Ltd.",
                    PhoneNumber = "+20 122 987 6543",
                    Email = "info@jiatuotrade.cn",
                    Password = "JiatuoSecure789",
                    Description = "Our company was established in 2013 and is located in Zhejiang Province, known for textile excellence.",
                    TaxNumber = "TX1122334",
                    LinkLocation = "https://goo.gl/maps/example3",
                    LogoUrl = "https://sc02.alicdn.com/kf/H6006956f61ec48c7b4f868a2fa561d68Q.png",
                    Locations = dbLocations.Where(l => l.City == "New Cairo").ToList(),
                    Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    
                },
                new Stores
                {
                    Name = "Shantou Hongyi Industry and Trade Co., Ltd.",
                    PhoneNumber = "+20 155 345 6789",
                    Email = "support@hongyitrade.cn",
                    Password = "HongyiTrade2023",
                    Description = "Shantou Hongyi has been committed to quality in toys and garments since its inception.",
                    TaxNumber = "TX9988776",
                    LinkLocation = "https://goo.gl/maps/example4",
                    LogoUrl = "https://sc02.alicdn.com/kf/H0c463a2ea209480caa1b711a9cae356by.jpg",
                    Locations = dbLocations.Where(l => l.City == "Heliopolis").ToList(),
                    Category = new List < Categories > { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                },
                new Stores
                {
                    Name = "Dongguan Leiduomi Clothing Co., Ltd.",
                    PhoneNumber = "+20 199 876 1234",
                    Email = "sales@leiduomiclothes.cn",
                    Password = "Leiduomi@321",
                    Description = "Dongguan Leiduomi Clothing Co., Ltd. manufactures fashion-forward pieces for all ages.",
                    TaxNumber = "TX5544332",
                    LinkLocation = "https://goo.gl/maps/example5",
                    LogoUrl = "https://sc02.alicdn.com/kf/Hab46e4f1e3b149ab956a4921968e0f54A.jpg",
                    Locations = dbLocations.Where(l => l.City == "Mohandessin").ToList(),
                    Category = new List < Categories > { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                },
                new Stores
                {
                    Name = "Shenzhen Xinyihong Clothing Co., Ltd.",
                    PhoneNumber = "+20 188 654 3210",
                    Email = "hello@xinyihong.cn",
                    Password = "Xinyi456Pass",
                    Description = "Shenzhen Xinyihong is known for its premium clothing line and rapid delivery logistics.",
                    TaxNumber = "TX7766554",
                    LinkLocation = "https://goo.gl/maps/example6",
                    LogoUrl = "https://sc02.alicdn.com/kf/H331af1c6baa343b6bbc850dbfc2390cc7.png",
                    Locations = dbLocations.Where(l => l.City == "Maadi").ToList(),
                    Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }

                }
            };
            //
            context.Stores.AddRange(stores);
            context.SaveChanges();
        }

        // Seed Customers
        if (!context.Customers.Any())
        {
            var customers = new Customers[]
            {
                new Customers { Name = "Alice", Email = "alice@example.com", PhoneNumber = "1234567890", Password="S333333",CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, User = 1 },
                new Customers { Name = "Bob", Email = "bob@example.com", PhoneNumber = "0987654321", Password="S333333", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, User = 2 }
            };
            context.Customers.AddRange(customers);
            context.SaveChanges();
        }

        

        // Seed Products
        if (!context.Products.Any())
        {
            // Get all store IDs
            var storeIds = context.Stores.Select(s => s.Id).ToList();
            int storeCount = storeIds.Count;
           

            if (!context.Products.Any())
            {
                // Ensure categories are loaded

                var productTemplates = new Products[]
                {
                    new Products
                    {
                        Name = "OEM 3 Piece Men's Wedding Suit Fashion Men's Slim Solid Color Business Office Suit Sets Large Size Men Blazer+ Pants",
                        Description = "OEM OEM Custom 2pcs Luxury Office Suit Men's Wedding Formal Wear Standard Size Suit Jacket Business Suit",
                        Price = 2500m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H7ed8c0ef929b4ae586130ee090380cb6H/OEM-3-Piece-Men-s-Wedding-Suit.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Slim Fit Black Blue White Plus Size Sport Casual Blazer for Men Suit Casual Blazer Coat One Button Business Single Suit Jacket",
                        Description = "OEM Newest Men Solid White Shirts Mens Button Down Shirts Cotton Polyester Slim Man Long Sleeve Casual Shirt",
                        Price = 1000m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H338617319f2c40afbb777955cbabb1b6G/Slim-Fit-Black-Blue-White-Plus-Size.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "OEM Business Classic Men Suits Costume Homme Formal Male Suit Jacket Wedding Groom Tuxedo Blazer Suit for Men",
                        Description = "OEM Office Men's Suit Jackets Gentlemen's Formal Wear Business Professional Wedding Prom Clothing Men's Suits",
                        Price = 1290m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H85edc6c9d5cd44c9866dfc99e98f8be5J/OEM-Business-Classic-Men-Suits-Costume-Homme.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "OEM Slim Black Blue Gray Plus Size Men's Sports Casual blazer Casual blazer One Button Business Single blazer",
                        Description = "OEM Men Fashion Tops Slim Fit Blazer Casual Solid Color Male Suits Single Button Long Sleeve Men Blazer Jackets",
                        Price = 10000m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/He5da0e846b8b401394de7c8e2da62ac1r/OEM-Slim-Black-Blue-Gray-Plus-Size.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "OEM M-9XL Men's blazer Spring and Autumn Single-breasted Solid Color Large Size Business Casual Jacket Men's blazer Single Suit",
                        Description = "Men Fashion Tops Slim Fit Blazer Casual Solid Color Male Suits Single Button Long Sleeve Men Blazer Jackets",
                        Price = 1000m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H2def40342047428493922ddfd6fdeff5l/OEM-M-9XL-Men-s-blazer-Spring.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Manufacturer Cheap Men Suits 3 Pieces Blazer Vest Pants Set Formal Wedding Business Polyester Adults Knitted Plus Size Blazer",
                        Description = "Men's 3pcs/set Suits Slim Fit Luxury Male Business Suit Jacket Men's Business Suit Wedding Dress for Men",
                        Price = 1722m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H2c333e60c04d4b978cfd6be930ccb3180/Men-s-3pcs-set-Suits-Slim-Fit.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "NEW Breathable Business Plus Size Men's Suits & Blazer 3 Piece Suit for Men",
                        Description = "HBONEAS Men's 2pcs/set Suits Slim Fit Luxury Male Business Suit Jacket Men's Business Suit Wedding Dress for Men",
                        Price = 1799m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H9eee0fafba984c229b2b917891c89dc44/HBONEAS-Men-s-2pcs-set-Suits-Slim.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Custom Design Men Suits 3 Pieces Blazer Vest Pants Set Wedding Business Men's Suits Single Breasted Formal for Men Polyester",
                        Description = "Blue Slit Mens Suits 3 Piece Black Shawl Lapel Casual Tuxedos for Wedding Groomsmen Suits Men 2023 Blazer Vest Pant",
                        Price = 40.99m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H488ac9e2c87348b3a4ab28f658021ec7n/Blue-Slit-Mens-Suits-3-Piece-Black.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "2023 Custom Blazer Homme Slim Fit Man Business Elegant Leisure 3 Pieces Tuxedo Coat for Gentleman Blazer Set Men's Suits",
                        Description = "Custom Fashion Latest Design Coat Pant Suit Men Suit",
                        Price = 3941.90m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/He2fa6de99dec43d2830a760218569379O/2023-Custom-Blazer-Homme-Slim-Fit-Man.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Casual Plus Size Business Male Suit Formal Business Men Suits Wedding Wear Three Pieces Casual Office Dress",
                        Description = "Autumn 2023 New Men's Two Piece Suit Slim Casual Suit One Double Breasted Wedding Dress Formal Dress",
                        Price = 936m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H5b3a54649bb44e848dae5d7d08df9a14F/Casual-Plus-Size-Business-Male-Suit-Formal.jpg_480x480.jpg?hasNWGrade=1",
                        IdStore = 0,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Classic Fit 2-Piece Suit",
                        Description = "A timeless classic fit suit for business and formal occasions.",
                        Price = 2100m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H1a2b3c4d5e6f7g8h9i0j1k2l3m4n5o6p7/Mens-Classic-Fit-2-Piece-Suit.jpg_480x480.jpg",
                        IdStore = 1,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Modern Slim Blazer",
                        Description = "Modern slim fit blazer, perfect for both office and casual wear.",
                        Price = 1150m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H2b3c4d5e6f7g8h9i0j1k2l3m4n5o6p7q/Mens-Modern-Slim-Blazer.jpg_480x480.jpg",
                        IdStore = 2,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Wool Winter Jacket",
                        Description = "Warm wool jacket for winter, stylish and comfortable.",
                        Price = 3200m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H3c4d5e6f7g8h9i0j1k2l3m4n5o6p7q8r/Mens-Wool-Winter-Jacket.jpg_480x480.jpg",
                        IdStore = 3,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Casual Cotton Shirt",
                        Description = "Breathable cotton shirt for everyday casual wear.",
                        Price = 450m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H4d5e6f7g8h9i0j1k2l3m4n5o6p7q8r9s/Mens-Casual-Cotton-Shirt.jpg_480x480.jpg",
                        IdStore = 4,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Premium Silk Tie",
                        Description = "Elegant silk tie, available in multiple colors.",
                        Price = 220m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H5e6f7g8h9i0j1k2l3m4n5o6p7q8r9s0t/Mens-Premium-Silk-Tie.jpg_480x480.jpg",
                        IdStore = 5,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Leather Belt",
                        Description = "Genuine leather belt with classic buckle.",
                        Price = 350m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H6f7g8h9i0j1k2l3m4n5o6p7q8r9s0t1u/Mens-Leather-Belt.jpg_480x480.jpg",
                        IdStore = 6,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Formal Black Shoes",
                        Description = "Polished black shoes for formal events.",
                        Price = 1800m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H7g8h9i0j1k2l3m4n5o6p7q8r9s0t1u2v/Mens-Formal-Black-Shoes.jpg_480x480.jpg",
                        IdStore = 7,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Summer Linen Pants",
                        Description = "Lightweight linen pants for summer comfort.",
                        Price = 900m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H8h9i0j1k2l3m4n5o6p7q8r9s0t1u2v3w/Mens-Summer-Linen-Pants.jpg_480x480.jpg",
                        IdStore = 8,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Sports Watch",
                        Description = "Durable sports watch with water resistance.",
                        Price = 650m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H9i0j1k2l3m4n5o6p7q8r9s0t1u2v3w4x/Mens-Sports-Watch.jpg_480x480.jpg",
                        IdStore = 9,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Classic Fedora Hat",
                        Description = "Classic fedora hat for a stylish look.",
                        Price = 300m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H0j1k2l3m4n5o6p7q8r9s0t1u2v3w4x5y/Mens-Classic-Fedora-Hat.jpg_480x480.jpg",
                        IdStore = 1,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Patterned Socks (5 Pack)",
                        Description = "Colorful patterned socks, pack of 5.",
                        Price = 120m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H1k2l3m4n5o6p7q8r9s0t1u2v3w4x5y6z/Mens-Patterned-Socks.jpg_480x480.jpg",
                        IdStore = 2,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    },
                    new Products
                    {
                        Name = "Men's Waterproof Raincoat",
                        Description = "Lightweight and waterproof raincoat for all seasons.",
                        Price = 980m,
                        ImageUrl = "https://s.alicdn.com/@sc04/kf/H2l3m4n5o6p7q8r9s0t1u2v3w4x5y6z7a/Mens-Waterproof-Raincoat.jpg_480x480.jpg",
                        IdStore = 3,
                        Category = new List<Categories> { dbCategories[Random.Shared.Next(dbCategories.Count)] }
                    }
                };

                context.Products.AddRange(productTemplates);
                context.SaveChanges();
            }
            

           

  
        }
    }
}