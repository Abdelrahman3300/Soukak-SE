using graduation.Models;

public static class DbInitializer
{
    public static void Initialize(graduationDbContext context)
    {
        context.Database.EnsureCreated();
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

        // Get location entities from DB to assign to stores
        var dbLocations = context.Locations.ToList();

        // Seed Stores
        if (!context.Stores.Any())
        {
            Stores[] stores =
                {
        new Stores
        {
            Name = "Guangzhou Senyu Trading Co., Ltd.",
            PhoneNumber = null,
            Email = null,
            Password = null,
            Description = "Guangzhou Senyu Trading Co., Ltd. is located in Guangzhou...",
            TaxNumber = null,
            LinkLocation = null,
            Locations = dbLocations.Where(l => l.City == "Nasr City").ToList()
        },
        new Stores
        {
            Name = "Quanzhou Chengzheng Trading Co., Ltd",
            PhoneNumber = null,
            Email = null,
            Password = null,
            Description = "Quanzhou Chengzheng Trading co.,ltd. was located in Fujian province...",
            TaxNumber = null,
            LinkLocation = null,
            Locations = dbLocations.Where(l => l.City == "Shubra").ToList()
        },
        new Stores
        {
            Name = "Tongxiang Jiatuo Trading Co., Ltd.",
            PhoneNumber = null,
            Email = null,
            Password = null,
            Description = "Our company establish on Year 2013, and located in Zhejiang Province...",
            TaxNumber = null,
            LinkLocation = null,
            Locations = dbLocations.Where(l => l.City == "New Cairo").ToList()
        },
        new Stores
        {
            Name = "Shantou Hongyi Industry and Trade Co., Ltd.",
            PhoneNumber = null,
            Email = null,
            Password = null,
            Description = "Shantou Hongyi Industry & Trade Co., Ltd. has been committed to...",
            TaxNumber = null,
            LinkLocation = null,
            Locations = dbLocations.Where(l => l.City == "Heliopolis").ToList()
        },
        new Stores
        {
            Name = "Dongguan Leiduomi Clothing Co., Ltd.",
            PhoneNumber = null,
            Email = null,
            Password = null,
            Description = null,
            TaxNumber = null,
            LinkLocation = null,
            Locations = dbLocations.Where(l => l.City == "Mohandessin").ToList()
        },
        new Stores
        {
            Name = "Shenzhen Xinyihong Clothing Co., Ltd.",
            PhoneNumber = null,
            Email = null,
            Password = null,
            Description = null,
            TaxNumber = null,
            LinkLocation = null,
            Locations = dbLocations.Where(l => l.City == "Maadi").ToList()
        }
    };

            context.Stores.AddRange(stores);
            context.SaveChanges();
        }
        // Seed Customers (existing code)
        if (!context.Customers.Any())
        {
            var customers = new Customers[]
            {
                new Customers { Name = "Alice", Email = "alice@example.com", PhoneNumber = "1234567890", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, User = 1 },
                new Customers { Name = "Bob", Email = "bob@example.com", PhoneNumber = "0987654321", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, User = 2 }
            };
            context.Customers.AddRange(customers);
            context.SaveChanges();
        }

        // Seed Products
        if (!context.Products.Any())
        {
            // Use the first store's Id, or 1 if you know it exists
            // Pseudocode:
            // - Get all store IDs from the database as a list.
            // - When seeding products, assign the store ID in a round-robin fashion, changing every 10 products.

            if (!context.Products.Any())
            {
                // Get all store IDs
                var storeIds = context.Stores.Select(s => s.Id).ToList();
                int storeCount = storeIds.Count;
                int storeIndex = 0;
                int productIndex = 0;

                var productTemplates = new Products[]
                {
                    new Products
    {
        Name = "OEM 3 Piece Men's Wedding Suit Fashion Men's Slim Solid Color Business Office Suit Sets Large Size Men Blazer+ Pants",
        Description = "OEM OEM Custom 2pcs Luxury Office Suit Men's Wedding Formal Wear Standard Size Suit Jacket Business Suit",
        Price = 25m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/H7ed8c0ef929b4ae586130ee090380cb6H/OEM-3-Piece-Men-s-Wedding-Suit.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
    new Products
    {
        Name = "Slim Fit Black Blue White Plus Size Sport Casual Blazer for Men Suit Casual Blazer Coat One Button Business Single Suit Jacket",
        Description = "OEM Newest Men Solid White Shirts Mens Button Down Shirts Cotton Polyester Slim Man Long Sleeve Casual Shirt",
        Price = 10m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/H338617319f2c40afbb777955cbabb1b6G/Slim-Fit-Black-Blue-White-Plus-Size.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
    new Products
    {
        Name = "OEM Business Classic Men Suits Costume Homme Formal Male Suit Jacket Wedding Groom Tuxedo Blazer Suit for Men",
        Description = "OEM Office Men's Suit Jackets Gentlemen's Formal Wear Business Professional Wedding Prom Clothing Men's Suits",
        Price = 12m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/H85edc6c9d5cd44c9866dfc99e98f8be5J/OEM-Business-Classic-Men-Suits-Costume-Homme.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
    new Products
    {
        Name = "OEM Slim Black Blue Gray Plus Size Men's Sports Casual blazer Casual blazer One Button Business Single blazer",
        Description = "OEM Men Fashion Tops Slim Fit Blazer Casual Solid Color Male Suits Single Button Long Sleeve Men Blazer Jackets",
        Price = 10m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/He5da0e846b8b401394de7c8e2da62ac1r/OEM-Slim-Black-Blue-Gray-Plus-Size.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
    new Products
    {
        Name = "OEM M-9XL Men's blazer Spring and Autumn Single-breasted Solid Color Large Size Business Casual Jacket Men's blazer Single Suit",
        Description = "Men Fashion Tops Slim Fit Blazer Casual Solid Color Male Suits Single Button Long Sleeve Men Blazer Jackets",
        Price = 10m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/H2def40342047428493922ddfd6fdeff5l/OEM-M-9XL-Men-s-blazer-Spring.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
    new Products
    {
        Name = "Manufacturer Cheap Men Suits 3 Pieces Blazer Vest Pants Set Formal Wedding Business Polyester Adults Knitted Plus Size Blazer",
        Description = "Men's 3pcs/set Suits Slim Fit Luxury Male Business Suit Jacket Men's Business Suit Wedding Dress for Men",
        Price = 17m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/H2c333e60c04d4b978cfd6be930ccb3180/Men-s-3pcs-set-Suits-Slim-Fit.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
    new Products
    {
        Name = "NEW Breathable Business Plus Size Men's Suits & Blazer 3 Piece Suit for Men",
        Description = "HBONEAS Men's 2pcs/set Suits Slim Fit Luxury Male Business Suit Jacket Men's Business Suit Wedding Dress for Men",
        Price = 17m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/H9eee0fafba984c229b2b917891c89dc44/HBONEAS-Men-s-2pcs-set-Suits-Slim.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
    new Products
    {
        Name = "Custom Design Men Suits 3 Pieces Blazer Vest Pants Set Wedding Business Men's Suits Single Breasted Formal for Men Polyester",
        Description = "Blue Slit Mens Suits 3 Piece Black Shawl Lapel Casual Tuxedos for Wedding Groomsmen Suits Men 2023 Blazer Vest Pant",
        Price = 40.99m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/H488ac9e2c87348b3a4ab28f658021ec7n/Blue-Slit-Mens-Suits-3-Piece-Black.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
    new Products
    {
        Name = "2023 Custom Blazer Homme Slim Fit Man Business Elegant Leisure 3 Pieces Tuxedo Coat for Gentleman Blazer Set Men's Suits",
        Description = "Custom Fashion Latest Design Coat Pant Suit Men Suit",
        Price = 39.90m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/He2fa6de99dec43d2830a760218569379O/2023-Custom-Blazer-Homme-Slim-Fit-Man.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
    new Products
    {
        Name = "Casual Plus Size Business Male Suit Formal Business Men Suits Wedding Wear Three Pieces Casual Office Dress",
        Description = "Autumn 2023 New Men's Two Piece Suit Slim Casual Suit One Double Breasted Wedding Dress Formal Dress",
        Price = 6m,
        ImageUrl = "https://s.alicdn.com/@sc04/kf/H5b3a54649bb44e848dae5d7d08df9a14F/Casual-Plus-Size-Business-Male-Suit-Formal.jpg_480x480.jpg?hasNWGrade=1",
        IdStore = 0
    },
                    new Products { Name = "Luxury 2pcs Office Suit", Description = "OEM OEM Custom 2pcs Luxury Office Suit Men's Wedding Formal Wear Standard Size Suit Jacket Business Suit", Price = 25m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Solid White Button Down Shirt", Description = "OEM Newest Men Solid White Shirts Mens Button Down Shirts Cotton Polyester Slim Man Long Sleeve Casual Shirt", Price = 10m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Men's Formal Suit Jacket", Description = "OEM Office Men's Suit Jackets Gentlemen's Formal Wear Business Professional Wedding Prom Clothing Men's Suits", Price = 12m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Slim Fit Blazer Jacket", Description = "OEM Men Fashion Tops Slim Fit Blazer Casual Solid Color Male Suits Single Button Long Sleeve Men Blazer Jackets", Price = 10m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Casual Slim Fit Blazer", Description = "Men Fashion Tops Slim Fit Blazer Casual Solid Color Male Suits Single Button Long Sleeve Men Blazer Jackets", Price = 10m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "3pcs Slim Fit Business Suit", Description = "Men's 3pcs/set Suits Slim Fit Luxury Male Business Suit Jacket Men's Business Suit Wedding Dress for Men", Price = 17m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "2pcs Slim Fit Business Suit", Description = "HBONEAS Men's 2pcs/set Suits Slim Fit Luxury Male Business Suit Jacket Men's Business Suit Wedding Dress for Men", Price = 17m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "3 Piece Black Shawl Tuxedo", Description = "Blue Slit Mens Suits 3 Piece Black Shawl Lapel Casual Tuxedos for Wedding Groomsmen Suits Men 2023 Blazer Vest Pant", Price = 40.99m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Latest Design Coat Pant Suit", Description = "Custom Fashion Latest Design Coat Pant Suit Men Suit", Price = 39.90m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Slim Casual Double Breasted Suit", Description = "Autumn 2023 New Men's Two Piece Suit Slim Casual Suit One Double Breasted Wedding Dress Formal Dress", Price = 6m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "3 Piece Slim Fit Suit", Description = "New Men's Suit Three Piece Casual Slim Fit Small Suit Solid Coat Pants Bridegroom Dress Men Slimfit for Men", Price = 8.5m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Double Breasted Wedding Suit", Description = "Wholesale High-Quality Wedding Suit for Men Double Breasted Three-Piece Fashion Business Suit", Price = 89m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Unisex Suits & Blazers", Description = "Touchhealthy Supply Hot Sales Men's Suits & blazer Women's Suits Men's Suits", Price = 18.80m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Bespoke Tailor Suit with Belt", Description = "Special Design Custom Bespoke Tailor Suits With Belt Check Wool Brick Red Fabric Men Coat and Pant", Price = 12.96m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Plaid 3 Piece British Suit", Description = "Autumn Winter British Latest Coat Pant Designs Blue Mens Suit Thick Slim Fit Plaid Wedding Dress Tuxedos 3 Piece Suits Woven", Price = 30m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "TR Fabric Slim Fit Suit", Description = "Wedding Suits for Men TR Fabric Slim Fit Suit Prom Groomsman Suits in Stock", Price = 23.99m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Professional Business Suit", Description = "Inteng Business Formal Wear for Men and Women Slim Professional Attire Business Suit Lawyer Uniform Personalized Office Attire", Price = 19.90m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Slim Fit Wedding Suit Set", Description = "High Quality Men's Business Suit Slim Fit Men Suits Custom Men's Wedding Suit Set", Price = 13.50m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Packable Down Puffer Vest", Description = "Custom Lightweight Waistcoat Warm Bubble Packable Sleeveless Jacket Plus Size Winter Men Duck Down Puffer Vest for Men", Price = 35m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Elastic Waist Suit Pants", Description = "28-38 Men's Spring Autumn and Summer Thin Business Casual Pants Simple Elastic Waist Suit Pants Trousers", Price = 29m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Thick Fleece Hoodie", Description = "100% Cotton Blank Thick Fleece Heavy Weight Oversized Custom Print Logo Men's Hoodies & Sweatshirts", Price = 28.99m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Zipped Hooded Sports Jacket", Description = "2024 Stylish Running Sports Men's Jackets Spring Autumn Winter Zipped Hooded Jacket Men With Pocket Men Vintage Jacket", Price = 5.90m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Thick Padded Bubble Jacket", Description = "Men'S Winter Coat Streetwear Down Jacket Warm Thick Padded Bubble Puffer Men's Jackets", Price = 16m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Geometric Polo Shirt Set", Description = "Autumn Winter Men's Long Sleeve Polo Shirt Set  Fashion Pure Color Geometric Men Long Sleeve+ Pants Man Trend Street Suit", Price = 7.25m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Men's Winter Trench Coat", Description = "Walson Whole Mens Dust Coat Mens Overcoat Winter Mens Trench Coat Long Trench Coats", Price = 28.90m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Spring 3 Piece Slim Suit", Description = "96031 High Quality Spring Design Men Suits 3 Pieces Wedding Slim Fit Blazer Pant Vest Suits Sets", Price = 43m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Plus Size 3 Piece Suit", Description = "Casual Plus Size Business Male Suit Formal Business Men Suits Wedding Wear Three Pieces Casual Office Dress", Price = 42m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Classic Gentlemen's Suit", Description = "Male Business Suit Single Breasted Body Suit Men Classic Gentlemen Wedding Suits for Men Italian Made", Price = 35.99m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Blue Double Breasted Blazer", Description = "2024 New Fashion Blue Double Breasted Best Man Suit Plus Size Business Casual Men's Blazers with Button Closure for Wedding", Price = 55m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Slim Fit Suit Set", Description = "Men's Slim Fit Suit Set One Button Jacket Vest Pants Men's Winter Jackets Wedding Slim Fit Suits for Men", Price = 38m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Contrast Collar 3 Piece Suit", Description = "Luxury 3 Piece Men's Wedding Suit Fashion Men's Slim Contrast Collar Formal Suit Men's Blazer+ Pants + Vest Sets", Price = 22.90m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Grey Stripes Blazer Suit", Description = "Latest Design Custom Fashion Grey Stripes Coat Pant Men Dress Blazer Suit Set", Price = 39m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Women's 2-Piece Knit Set", Description = "Women's Fashion 2-Piece Set Spring Summer Casual Style Above Knee Knitting Top and Shorts Digital Printed Skinny Design", Price = 8.15m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Luxury 3-Piece Summer Outfit", Description = "Q6623 2023 Trending Luxury Women's Clothing Casual Three-Piece Summer Outfits Boutique Print Bra Blouses and Shorts Sets", Price = 7.92m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Denim Patchwork 2-Piece Set", Description = "TD2798 Women's Fashion Summer Two-Piece Set Denim Patchwork Color Stand Collar Zipper Top Wide-Leg 2 Pcs Women's Fashion Set", Price = 6.31m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Tracksuit Skirt Set", Description = "HR24029 New Style Tracksuits for Women Sport Wear Two Piece Outfits Skirt Set With Panties Bodycon Worktout Gym Fitness Sets", Price = 5.37m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Lace Club 2-Piece Set", Description = "S3211867G Club Outfits for Women Sexy See Through Lace Two Piece Legging Pants Set Tube Top 2 Piece Set Women Summer", Price = 7.51m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Plus Size Tassel Tracksuit", Description = "A7449 Wholesale Clothing 2024 Fall Women Tracksuit Sets Stretchy Plus Size Women Sets Tassels Streetwear Two Piece Pants Set", Price = 10.46m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Denim Jumpsuit for Women", Description = "NY8187 American Cloth Denim Jumpsuit for Women Sexy Plus Size Romper Pocket Playsuit High Stretchy Summer Women's Denim Jumpsuit", Price = 5.89m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Cotton 2-Piece Loungewear", Description = "AL269 Custom Women's Cotton 2-Piece Set Office Short Sleeve Shirts & Wide Leg Pants Casual Loungewear Women Sets for Summer", Price = 7.02m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Lace Backless Romper", Description = "K24Q47494 New Fashion Rompers Women Jumpsuit Summer Sexy Deep V Strap Backless Lace Jumpsuit for Women Skinny Fit Jumpsuit", Price = 7.73m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Crop Top & Skirt Set", Description = "MZ88602 Wholesale Stretchy Women Summer Dress 2025 Crop Top with Bodycon Skirt Set Letter Two Piece Casual Dresses for Women", Price = 5.69m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Spring Yoga Short Set", Description = "HR24068 Custom logo 2025 Women's Clothing New Spring Solid Yoga Set Fitness Jogging Suits Plus Size Two Piece Short Set Women", Price = 11.03m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Cheetah Print Crop Set", Description = "MZ88617 Wholesale Clothes Women Streetwear Crop Top with Short Workout Sets for Women Summer Cheetah Print Two Piece Set", Price = 4.63m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Y2K Jean Shorts Skirt", Description = "51437PHD New Arrivals Summer 2025 Y2k Clothing Hot Girl Women's Skirts Sexy Jean Shorts Ripped Tassel Mini Skirt Denim Skirts", Price = 6.76m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Lace Embroidery Lingerie", Description = "S14967J Popular Wholesale Dropshipping Embroidery Underwear Women Hollow Out Night Wear Sexy Women Lingerie Lace Sexy Lingerie", Price = 4.24m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Wool Mini Shorts", Description = "YY22423 New Arrivals 2024 Boutique Clothing Summer Clothes for Women Hot Girl Wool Mini Shorts Casual Striped Women's Shorts", Price = 10m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Shining Corset Crop Top", Description = "J22TP189 New Arrival Fashion Summer Clothes Hot Girl t Shirt Gold Silver Shining Corset Top Sexy Deep v Neck Crop Tops for Women", Price = 6.57m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Sweatshirt & Legging Set", Description = "K24S51552 2024 Fall Long Sleeve Sweatshirt & High Waist Legging Training Jogging Wear Tracksuit Sets Women Two Pieces Pant Set", Price = 2.82m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Sequined Maxi Beach Dress", Description = "TS1250 New Fashion Summer Fall Long Sleeve Beach Wear Casual Dresses Hollow Out Maxi Dresses Women Sexy Sequined Beach Dress", Price = 8.01m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Ladies Long Pants Suit", Description = "AL249 New Fashion Spring Fall Clothes Ladies Long Pants Suit blazer Two Piece Set Office Women's Sets Casual Women's Suits", Price = 13.71m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Pleated Sexy Dress", Description = "High Quality Boutique American Clothing Pleated Sexy Dress Spring 2024 Women Clothes Long Sleeve Shirts Dress Casual Dresses", Price = 8.17m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "African Midi Office Dress", Description = "D289 New Collections Summer Spring Clothes Party Business African Dress Career Dresses Office Midi Dresses Women Lady Elegant", Price = 10.95m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Islamic Print Abaya Dress", Description = "MQ025 Fashion Fall Islamic Clothing Traditional Muslim Clothing Ethnic Print Modest Evening Dress Dubai Abaya Women Muslim Dress", Price = 8.88m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "African Casual Midi Dress", Description = "YY1006 Wholesale Summer Women's Clothing African Casual Dresses Plus Size Women's Dresses Ethnic Clothing Career Midi Dresses", Price = 8.83m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Letterman Winter Jacket", Description = "New Arrivals Spring 2024 American Boutique Clothing Women Short Winter Jacket Casual Embroidery Letterman Jacket Women's Jackets", Price = 6.80m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Denim Bandage Crop Set", Description = "MZ88579 Trendy 2 Pieces Summer Outfits Stretchy Jeans Short Denim Set Women Two Piece Bandage Corset Crop Top Women's Denim Sets", Price = 4.92m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Velvet Cropped Tracksuit", Description = "YD8652 New Fashion Fall 2024 Women Clothes Casual Two Piece Set Long Sleeve Cropped Zipper Jacket Tracksuits Velvet Women's Sets", Price = 12.87m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Solid Fitness Yoga Set", Description = "S062449A Manufacturers for Customs Clothes 2024 Fall Solid Women's Tracksuit Fitness Yoga Wear Two Piece Pants Set Streetwear", Price = 6.99m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Ladies Casual Tank Top", Description = "M22TP636 2024 Fashion Spring Ladies Casual tank Tops Solid Color Vests Round Neck Ordinary Long Sleeve Women's T-shirt", Price = 4.08m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Washed Ribbed Skirt Set", Description = "Women's Washed Ribbed Jacket Vest Tops Pleated Mini Skirt 3 Three Piece Outfit Ash Wash High Quality Sportswear Skirt Sets", Price = 5.31m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Washed Ribbed Tracksuit", Description = "HR24035 Good Quality 2024 Autumn 2 Piece Set Women Washed Ribbed Custom Tracksuit Crop Top Make Old Flared Two Piece Pants Set", Price = 10.96m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Hollow Out Yoga Jumpsuit", Description = "NN0171 2024 Fall/Autumn Yoga Jumpsuit One Piece Hollow Out One Piece Women Romper Outfit Fitness Seamless Sexy Women's Playsuit", Price = 13.42m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Knit See-Through Jumpsuit", Description = "NN0154 2024 Autumn/fall Women Clothing One Piece Playsuit Crop Top Hollow Bodycon Rompers Women See Through Knit Sexy Jumpsuits", Price = 7.40m, ImageUrl = "", IdStore = 0 },
                    new Products { Name = "Title-Con 2", Description = "title-con 2", Price = 0m, ImageUrl = "", IdStore = 0 }, // 
                    };

                // Assign store IDs every 10 products
                foreach (var product in productTemplates)
                {
                    product.IdStore = storeIds[storeIndex];
                    productIndex++;
                    if (productIndex % 10 == 0 && storeCount > 0)
                    {
                        storeIndex = (storeIndex + 1) % storeCount;
                    }
                }

                context.Products.AddRange(productTemplates);
                context.SaveChanges();
            }
        }
    }
}