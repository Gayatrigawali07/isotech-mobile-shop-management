using IsoTech.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IsoTech.Web.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        ApplicationDbContext context,
        IConfiguration configuration,
        ILogger? logger = null)
    {
        try
        {
            await context.Database.MigrateAsync();
        }
        catch
        {
            await context.Database.EnsureCreatedAsync();
        }

        if (!await context.Roles.AnyAsync())
        {
            context.Roles.AddRange(
                new Role { RoleName = "Admin", Description = "Full system administrator" },
                new Role { RoleName = "InventoryManager", Description = "Manages stock, suppliers, and low-stock alerts" },
                new Role { RoleName = "BillingStaff", Description = "Manages POS billing, customers, GST, and invoices" }
            );
            await context.SaveChangesAsync();
        }

        var adminRole = await context.Roles.FirstAsync(r => r.RoleName == "Admin");
        var invRole = await context.Roles.FirstAsync(r => r.RoleName == "InventoryManager");
        var billRole = await context.Roles.FirstAsync(r => r.RoleName == "BillingStaff");

        if (!await context.Users.AnyAsync())
        {
            var seedStaff = new[]
            {
                new
                {
                    Username = "admin",
                    Email = "admin@isotech.in",
                    ConfigKey = "SeedUsers:AdminPassword",
                    EnvVar = "ISOTECH_ADMIN_PASSWORD",
                    FullName = "Aarav Deshmukh",
                    RoleId = adminRole.RoleId,
                    EmployeeCode = "ISO-EMP-001",
                    Phone = "+91 98765 43210",
                    Designation = "Store Administrator",
                    Salary = 65000m,
                    Address = "FC Road, Shivajinagar, Pune"
                },
                new
                {
                    Username = "inventory",
                    Email = "inventory@isotech.in",
                    ConfigKey = "SeedUsers:InventoryPassword",
                    EnvVar = "ISOTECH_INVENTORY_PASSWORD",
                    FullName = "Priya Kulkarni",
                    RoleId = invRole.RoleId,
                    EmployeeCode = "ISO-EMP-002",
                    Phone = "+91 98765 43211",
                    Designation = "Inventory Manager",
                    Salary = 42000m,
                    Address = "Kothrud, Pune"
                },
                new
                {
                    Username = "billing",
                    Email = "billing@isotech.in",
                    ConfigKey = "SeedUsers:BillingPassword",
                    EnvVar = "ISOTECH_BILLING_PASSWORD",
                    FullName = "Rohan Patil",
                    RoleId = billRole.RoleId,
                    EmployeeCode = "ISO-EMP-003",
                    Phone = "+91 98765 43212",
                    Designation = "Senior Billing Executive",
                    Salary = 35000m,
                    Address = "Deccan Gymkhana, Pune"
                }
            };

            foreach (var staff in seedStaff)
            {
                var password = configuration[staff.ConfigKey]
                    ?? Environment.GetEnvironmentVariable(staff.EnvVar);

                if (string.IsNullOrWhiteSpace(password))
                {
                    logger?.LogWarning(
                        "Skipping seed user '{Username}' because '{ConfigKey}' (or env var '{EnvVar}') is not configured.",
                        staff.Username, staff.ConfigKey, staff.EnvVar);
                    continue;
                }

                var user = new User
                {
                    Username = staff.Username,
                    Email = staff.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                    FullName = staff.FullName,
                    RoleId = staff.RoleId,
                    IsActive = true
                };

                context.Users.Add(user);
                await context.SaveChangesAsync();

                context.Employees.Add(new Employee
                {
                    UserId = user.UserId,
                    EmployeeCode = staff.EmployeeCode,
                    FullName = staff.FullName,
                    Email = staff.Email,
                    Phone = staff.Phone,
                    Designation = staff.Designation,
                    Salary = staff.Salary,
                    Address = staff.Address,
                    IsActive = true
                });
                await context.SaveChangesAsync();
            }
        }

        if (!await context.GSTSettings.AnyAsync())
        {
            context.GSTSettings.Add(new GSTSetting
            {
                SettingName = "Standard Mobile & Electronics GST (18%)",
                CGSTRate = 9.00m,
                SGSTRate = 9.00m,
                IGSTRate = 18.00m,
                IsActive = true,
                UpdatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }

        var defaultCategories = new List<Category>
        {
            new Category { Name = "Smartphones", Slug = "smartphones", Description = "Flagship and 5G smartphones", ImageUrl = "/images/categories/smartphones.jpg", DisplayOrder = 1, IsActive = true },
            new Category { Name = "iPhones", Slug = "iphones", Description = "Apple iPhone lineup", ImageUrl = "/images/products/iphone-16-pro-max.jpg", DisplayOrder = 2, IsActive = true },
            new Category { Name = "Laptops", Slug = "laptops", Description = "Ultrabooks & MacBooks", ImageUrl = "/images/categories/laptops.jpg", DisplayOrder = 3, IsActive = true },
            new Category { Name = "Android Phones", Slug = "android-phones", Description = "Samsung, OnePlus, Nothing & Xiaomi", ImageUrl = "/images/categories/android-phones.jpg", DisplayOrder = 4, IsActive = true },
            new Category { Name = "Headphones", Slug = "headphones", Description = "ANC headphones & earbuds", ImageUrl = "/images/categories/headphones.jpg", DisplayOrder = 5, IsActive = true },
            new Category { Name = "Smart Watches", Slug = "smart-watches", Description = "Apple Watch, Amazfit & boAt", ImageUrl = "/images/products/apple-watch-series-10.jpg", DisplayOrder = 6, IsActive = true },
            new Category { Name = "Chargers & Power", Slug = "chargers-power", Description = "GaN fast chargers & power banks", ImageUrl = "/images/products/isotech-65w-charger.jpg", DisplayOrder = 7, IsActive = true },
            new Category { Name = "Cases & Screen Guards", Slug = "cases-screen-guards", Description = "MagSafe cases & tempered glass", ImageUrl = "/images/products/leather-case.jpg", DisplayOrder = 8, IsActive = true },
            new Category { Name = "Tablets", Slug = "tablets", Description = "iPad Air & Galaxy Tab lineup", ImageUrl = "/images/products/tablet-ipad-air-m2.jpg", DisplayOrder = 9, IsActive = true },
            new Category { Name = "Speakers", Slug = "speakers", Description = "Portable Bluetooth & Hi-Fi speakers", ImageUrl = "/images/products/speaker-jbl-flip6.jpg", DisplayOrder = 10, IsActive = true }
        };
        foreach (var cat in defaultCategories)
        {
            if (!await context.Categories.AnyAsync(c => c.Slug == cat.Slug))
            {
                context.Categories.Add(cat);
            }
        }
        await context.SaveChangesAsync();

        if (!await context.Suppliers.AnyAsync())
        {
            context.Suppliers.AddRange(
                new Supplier { CompanyName = "Ingram Micro India Pvt Ltd", ContactPerson = "Vikram Mehta", Phone = "022-40019900", Email = "orders@ingrammicro.in", Address = "Mumbai, Maharashtra", GSTNumber = "27AAACI1234F1Z5", IsActive = true },
                new Supplier { CompanyName = "Redington India Distribution", ContactPerson = "Suresh Nair", Phone = "020-66014400", Email = "supply@redington.in", Address = "Pune, Maharashtra", GSTNumber = "27AAACR5678G1Z2", IsActive = true }
            );
            await context.SaveChangesAsync();
        }

        {
            var catSmartphones = await context.Categories.FirstAsync(c => c.Slug == "smartphones");
            var catIphones = await context.Categories.FirstAsync(c => c.Slug == "iphones");
            var catLaptops = await context.Categories.FirstAsync(c => c.Slug == "laptops");
            var catAndroid = await context.Categories.FirstAsync(c => c.Slug == "android-phones");
            var catHeadphones = await context.Categories.FirstAsync(c => c.Slug == "headphones");
            var catWatches = await context.Categories.FirstAsync(c => c.Slug == "smart-watches");
            var catChargers = await context.Categories.FirstAsync(c => c.Slug == "chargers-power");
            var catCases = await context.Categories.FirstAsync(c => c.Slug == "cases-screen-guards");
            var catTablets = await context.Categories.FirstAsync(c => c.Slug == "tablets");
            var catSpeakers = await context.Categories.FirstAsync(c => c.Slug == "speakers");
            var sup1 = await context.Suppliers.FirstAsync();

            var products = new List<Product>
            {
                // Best Sellers This Week (8 items)
                new Product { Name = "iPhone 16 Pro Max (256GB, Natural Titanium)", Brand = "APPLE", Model = "A3296", SKU = "ISO-APL-16PM", ShortDescription = "Grade-5 titanium design, A18 Pro chip, 48MP Fusion camera", Description = "6.9-inch Super Retina XDR display, A18 Pro chip, 48MP Fusion camera with 5x Telephoto, USB-C.", CategoryId = catIphones.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 122000, OriginalPrice = 144900, SellingPrice = 134900, AvailableQuantity = 17, MinimumStockLevel = 5, ImageUrl = "/images/products/iphone-16-pro-max.jpg", SectionTag = "BestSeller", IsFeatured = true },
                new Product { Name = "iPhone 15 (128GB, Blue)", Brand = "APPLE", Model = "A3090", SKU = "ISO-APL-15BL", ShortDescription = "Dynamic Island, 48MP Main camera with 2x Telephoto", Description = "6.1-inch Super Retina XDR display, A16 Bionic chip, Dynamic Island, USB-C.", CategoryId = catIphones.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 62000, OriginalPrice = 79900, SellingPrice = 69900, AvailableQuantity = 14, MinimumStockLevel = 5, ImageUrl = "/images/products/iphone-15.jpg", SectionTag = "BestSeller", IsFeatured = true },
                new Product { Name = "Samsung Galaxy S24 Ultra 5G (256GB, Titanium Blue)", Brand = "SAMSUNG", Model = "SM-S928B", SKU = "ISO-SAM-S24U", ShortDescription = "Built-in S Pen, Galaxy AI, 200MP quad-telephoto camera", Description = "6.8-inch QHD+ Dynamic AMOLED 2X, Snapdragon 8 Gen 3, 200MP AI camera, S Pen.", CategoryId = catAndroid.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 104000, OriginalPrice = 129999, SellingPrice = 114999, AvailableQuantity = 12, MinimumStockLevel = 5, ImageUrl = "/images/products/samsung-s24-ultra.jpg", SectionTag = "BestSeller", IsFeatured = true },
                new Product { Name = "OnePlus 13 5G (16GB RAM, 512GB, Midnight Ocean)", Brand = "ONEPLUS", Model = "CPH2653", SKU = "ISO-ONP-13", ShortDescription = "Hasselblad 5th-Gen camera for mobile, 100W SUPERVOOC", Description = "Snapdragon 8 Elite, 6000mAh Silicon NanoStack battery, 100W SUPERVOOC fast charging.", CategoryId = catAndroid.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 63000, OriginalPrice = 76999, SellingPrice = 69999, AvailableQuantity = 20, MinimumStockLevel = 5, ImageUrl = "/images/products/oneplus-13.jpg", SectionTag = "BestSeller", IsFeatured = true },
                new Product { Name = "Apple AirPods Pro (2nd Gen, USB-C)", Brand = "APPLE", Model = "MTJV3HN/A", SKU = "ISO-APL-APP2", ShortDescription = "Up to 2x more Active Noise Cancellation, Adaptive Audio", Description = "H2 chip, Personalized Spatial Audio, MagSafe Charging Case (USB-C), IP54 dust and sweat resistant.", CategoryId = catHeadphones.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 18500, OriginalPrice = 24900, SellingPrice = 21900, AvailableQuantity = 25, MinimumStockLevel = 5, ImageUrl = "/images/products/airpods-pro-2.jpg", SectionTag = "BestSeller", IsFeatured = true },
                new Product { Name = "Sony WH-1000XM5 Wireless ANC Headphones", Brand = "SONY", Model = "WH1000XM5", SKU = "ISO-SNY-XM5", ShortDescription = "Industry-leading noise cancellation with 8 microphones", Description = "30-hour battery life, multipoint connection, crystal clear hands-free calling.", CategoryId = catHeadphones.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 24000, OriginalPrice = 34990, SellingPrice = 27990, AvailableQuantity = 3, MinimumStockLevel = 5, ImageUrl = "/images/products/sony-wh1000xm5.jpg", SectionTag = "BestSeller", IsFeatured = true },
                new Product { Name = "Apple Watch Ultra 2 (49mm Titanium)", Brand = "APPLE", Model = "MREG3HN/A", SKU = "ISO-APL-AWU2", ShortDescription = "Rugged titanium case, 3000-nit Retina display, dual-frequency GPS", Description = "S9 SiP, up to 36 hours battery life, 100m water resistance, Action button.", CategoryId = catWatches.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 75000, OriginalPrice = 89900, SellingPrice = 82900, AvailableQuantity = 9, MinimumStockLevel = 4, ImageUrl = "/images/products/apple-watch-ultra-2.jpg", SectionTag = "BestSeller", IsFeatured = true },
                new Product { Name = "IsoTech Pro 65W GaN Dual USB-C Fast Charger", Brand = "ISOTECH", Model = "ISO-GAN-65", SKU = "ISO-ACC-65W", ShortDescription = "Compact GaN III fast wall charger with 2x USB-C PD 3.0", Description = "65W Power Delivery PPS fast charging for smartphones, tablets, and laptops.", CategoryId = catChargers.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 1400, OriginalPrice = 3499, SellingPrice = 2499, AvailableQuantity = 38, MinimumStockLevel = 10, ImageUrl = "/images/products/isotech-65w-charger.jpg", SectionTag = "BestSeller", IsFeatured = true },

                // Featured Smartphones (4 items)
                new Product { Name = "Apple iPhone 17 Pro (256GB)", Brand = "APPLE", Model = "A3501", SKU = "ISO-APL-17P", ShortDescription = "A19 Pro chip with 48MP triple Fusion camera and vapor chamber", Description = "ProMotion 120Hz OLED display, A19 Pro chip, ProRAW video, Ceramic Shield.", CategoryId = catSmartphones.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 118000, OriginalPrice = 134900, SellingPrice = 129900, AvailableQuantity = 8, MinimumStockLevel = 4, ImageUrl = "/images/products/iphone-17-pro.jpg", SectionTag = "FeaturedSmartphone", IsFeatured = true },
                new Product { Name = "Apple iPhone 17 (128GB)", Brand = "APPLE", Model = "A3490", SKU = "ISO-APL-17", ShortDescription = "6.3-inch 120Hz ProMotion OLED with A19 chip and 24MP Center Stage", Description = "Dual 48MP Fusion camera system, all-day battery life, Action button.", CategoryId = catSmartphones.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 72000, OriginalPrice = 82900, SellingPrice = 79900, AvailableQuantity = 14, MinimumStockLevel = 5, ImageUrl = "/images/products/iphone-17.jpg", SectionTag = "FeaturedSmartphone", IsFeatured = true },
                new Product { Name = "Apple iPhone 15 Pro (128GB)", Brand = "APPLE", Model = "A3101", SKU = "ISO-APL-15P", ShortDescription = "Aerospace-grade titanium with A17 Pro chip and Action button", Description = "6.1-inch Super Retina XDR ProMotion display, USB 3 transfer speeds.", CategoryId = catIphones.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 108000, OriginalPrice = 134900, SellingPrice = 119900, AvailableQuantity = 9, MinimumStockLevel = 4, ImageUrl = "/images/products/iphone-15-pro.jpg", SectionTag = "FeaturedSmartphone", IsFeatured = true },
                new Product { Name = "Nothing Phone (3a) (128GB)", Brand = "NOTHING", Model = "A059", SKU = "ISO-NTH-3A", ShortDescription = "Glyph Interface, 50MP triple camera, and Nothing OS 3.1", Description = "Snapdragon 7s Gen 3, 6.77-inch flexible AMOLED 120Hz display, 5000mAh battery.", CategoryId = catAndroid.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 21500, OriginalPrice = 26999, SellingPrice = 24999, AvailableQuantity = 17, MinimumStockLevel = 5, ImageUrl = "/images/products/nothing-phone-3a.jpg", SectionTag = "FeaturedSmartphone", IsFeatured = true },

                // Smartwatches & Audio (4 items)
                new Product { Name = "Samsung Galaxy Buds3 Pro", Brand = "SAMSUNG", Model = "SM-R630", SKU = "ISO-SAM-B3P", ShortDescription = "Blade design with 2-way planar speakers and Adaptive ANC", Description = "24-bit Hi-Fi audio, Galaxy AI Interpreter mode, IP57 water resistance.", CategoryId = catHeadphones.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 14800, OriginalPrice = 19999, SellingPrice = 17999, AvailableQuantity = 15, MinimumStockLevel = 5, ImageUrl = "/images/products/samsung-buds3-pro.jpg", SectionTag = "SmartwatchAudio", IsFeatured = false },
                new Product { Name = "Amazfit Active (42mm AMOLED)", Brand = "AMAZFIT", Model = "A2211", SKU = "ISO-AMZ-ACT", ShortDescription = "1.75-inch HD AMOLED with Zepp Coach AI and 14-day battery", Description = "Bluetooth calling, 5 satellite positioning systems, 120+ sports modes.", CategoryId = catWatches.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 8500, OriginalPrice = 14999, SellingPrice = 10999, AvailableQuantity = 12, MinimumStockLevel = 5, ImageUrl = "/images/products/amazfit-active.jpg", SectionTag = "SmartwatchAudio", IsFeatured = false },
                new Product { Name = "boAt Storm Call 3", Brand = "BOAT", Model = "STORM-C3", SKU = "ISO-BOT-SC3", ShortDescription = "1.83-inch HD display with Turn-by-Turn navigation & BT calling", Description = "700+ active modes, QR tray, IP67 dust and sweat resistance.", CategoryId = catWatches.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 950, OriginalPrice = 2499, SellingPrice = 1399, AvailableQuantity = 28, MinimumStockLevel = 8, ImageUrl = "/images/products/boat-storm-call.jpg", SectionTag = "SmartwatchAudio", IsFeatured = false },
                new Product { Name = "Apple Watch Series 10 (46mm)", Brand = "APPLE", Model = "MWWQ3HN/A", SKU = "ISO-APL-AWS10", ShortDescription = "Thinnest Apple Watch with wide-angle OLED and sleep apnea alerts", Description = "S10 SiP, faster charging to 80% in 30 mins, depth gauge and water temperature sensor.", CategoryId = catWatches.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 41500, OriginalPrice = 49900, SellingPrice = 46900, AvailableQuantity = 11, MinimumStockLevel = 4, ImageUrl = "/images/products/apple-watch-series-10.jpg", SectionTag = "SmartwatchAudio", IsFeatured = false },

                // Mobile Accessories & Chargers (4 items)
                new Product { Name = "Ambrane Stylo 20K Power Bank", Brand = "AMBRANE", Model = "STYLO-20K", SKU = "ISO-AMB-20K", ShortDescription = "20W PD + QC fast charging 20000mAh lithium polymer battery", Description = "Dual USB-A + Type-C output, multi-layer chipset protection, made in India.", CategoryId = catChargers.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 1100, OriginalPrice = 2199, SellingPrice = 1599, AvailableQuantity = 24, MinimumStockLevel = 8, ImageUrl = "/images/products/ambrane-powerbank.jpg", SectionTag = "AccessoryCharger", IsFeatured = false },
                new Product { Name = "boAt EnergyShroom Power Bank 20000mAh", Brand = "BOAT", Model = "PB300", SKU = "ISO-BOT-PB20", ShortDescription = "22.5W two-way fast charging 20000mAh pocket power bank", Description = "12-layer smart IC protection, dual USB-A & Type-C ports, pass-through charging.", CategoryId = catChargers.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 1250, OriginalPrice = 2499, SellingPrice = 1799, AvailableQuantity = 25, MinimumStockLevel = 8, ImageUrl = "/images/products/boat-powerbank.jpg", SectionTag = "AccessoryCharger", IsFeatured = false },
                new Product { Name = "Premium Leather Case (MagSafe)", Brand = "ISOTECH", Model = "ISO-LTH-MS", SKU = "ISO-ACC-LTH", ShortDescription = "Full-grain vegan leather protective case with aluminum buttons", Description = "Built-in MagSafe magnetic ring, microfiber lining, raised camera lip.", CategoryId = catCases.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 900, OriginalPrice = 2199, SellingPrice = 1699, AvailableQuantity = 20, MinimumStockLevel = 8, ImageUrl = "/images/products/leather-case.jpg", SectionTag = "AccessoryCharger", IsFeatured = false },
                new Product { Name = "OnePlus Protective Case (Sandstone)", Brand = "ONEPLUS", Model = "OP-CASE-SS", SKU = "ISO-ONP-CASE", ShortDescription = "Signature grippy Sandstone magnetic protective back case", Description = "Shock-absorbing bumper, magnetic alignment, slim precision fit.", CategoryId = catCases.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 750, OriginalPrice = 1499, SellingPrice = 1299, AvailableQuantity = 22, MinimumStockLevel = 8, ImageUrl = "/images/products/oneplus-case.jpg", SectionTag = "AccessoryCharger", IsFeatured = false },

                // Laptops (3 items)
                new Product { Name = "Apple MacBook Air 13-inch (M3, 16GB, 256GB)", Brand = "APPLE", Model = "MRXN3HN/A", SKU = "ISO-APL-MBA13M3", ShortDescription = "Apple M3 chip, 13.6-inch Liquid Retina display, 18-hour battery", Description = "Fanless aluminum ultrabook with Apple M3 8-core CPU, 16GB unified memory, 256GB SSD, MagSafe 3, and two Thunderbolt ports.", CategoryId = catLaptops.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 96000, OriginalPrice = 114900, SellingPrice = 104900, AvailableQuantity = 7, MinimumStockLevel = 3, ImageUrl = "/images/products/laptop-macbook-air-m3.jpg", SectionTag = "General", IsFeatured = true },
                new Product { Name = "ASUS Zenbook 14 OLED (Core Ultra 5, 16GB, 512GB)", Brand = "ASUS", Model = "UX3405MA", SKU = "ISO-ASU-ZB14", ShortDescription = "14-inch 3K 120Hz OLED display, Intel Core Ultra 5, 1.2kg metal chassis", Description = "Ultra-thin Ponder Blue aluminum laptop with Intel Arc graphics, 16GB LPDDR5X RAM, 512GB PCIe 4.0 SSD, and 75Wh battery.", CategoryId = catLaptops.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 81000, OriginalPrice = 104990, SellingPrice = 89990, AvailableQuantity = 6, MinimumStockLevel = 3, ImageUrl = "/images/products/laptop-zenbook-14.jpg", SectionTag = "General", IsFeatured = false },
                new Product { Name = "HP Pavilion Aero 13 (Ryzen 7, 16GB, 512GB)", Brand = "HP", Model = "13-BG0015AU", SKU = "ISO-HP-AERO13", ShortDescription = "Sub-1kg magnesium-aluminum laptop with WQXGA anti-glare display", Description = "Powered by AMD Ryzen 7 8840U, 16GB RAM, 512GB NVMe SSD, Wi-Fi 6E, and HP Fast Charge.", CategoryId = catLaptops.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 67000, OriginalPrice = 86990, SellingPrice = 74990, AvailableQuantity = 9, MinimumStockLevel = 3, ImageUrl = "/images/products/laptop-hp-aero13.jpg", SectionTag = "General", IsFeatured = false },

                // Tablets (2 items)
                new Product { Name = "Apple iPad Air 11-inch (M2, 128GB, Wi-Fi)", Brand = "APPLE", Model = "MUWC3HN/A", SKU = "ISO-APL-IPADAIRM2", ShortDescription = "Apple M2 chip, 11-inch Liquid Retina display, landscape 12MP camera", Description = "Supports Apple Pencil Pro and Magic Keyboard, Wi-Fi 6E, USB-C connectivity, all-day battery life.", CategoryId = catTablets.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 51000, OriginalPrice = 59900, SellingPrice = 56900, AvailableQuantity = 10, MinimumStockLevel = 4, ImageUrl = "/images/products/tablet-ipad-air-m2.jpg", SectionTag = "General", IsFeatured = true },
                new Product { Name = "Samsung Galaxy Tab S9 FE (10.9-inch, 128GB, Wi-Fi)", Brand = "SAMSUNG", Model = "SM-X510", SKU = "ISO-SAM-TABS9FE", ShortDescription = "IP68 water-resistant tablet with S Pen included and 90Hz display", Description = "Exynos 1380 processor, 10.9-inch WUXGA+ display, AKG dual speakers, 8000mAh battery with 45W fast charging.", CategoryId = catTablets.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 30500, OriginalPrice = 44999, SellingPrice = 34999, AvailableQuantity = 11, MinimumStockLevel = 4, ImageUrl = "/images/products/tablet-galaxy-tab-s9fe.jpg", SectionTag = "General", IsFeatured = false },

                // Speakers (2 items)
                new Product { Name = "JBL Flip 6 Portable Bluetooth Speaker", Brand = "JBL", Model = "JBLFLIP6", SKU = "ISO-JBL-FLIP6", ShortDescription = "2-way speaker system, IP67 waterproof & dustproof, 12-hour playtime", Description = "JBL Original Pro Sound with racetrack-shaped woofer, separate tweeter, and PartyBoost multi-speaker pairing.", CategoryId = catSpeakers.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 8200, OriginalPrice = 13999, SellingPrice = 9999, AvailableQuantity = 16, MinimumStockLevel = 5, ImageUrl = "/images/products/speaker-jbl-flip6.jpg", SectionTag = "General", IsFeatured = false },
                new Product { Name = "Marshall Emberton II Portable Speaker", Brand = "MARSHALL", Model = "1006234", SKU = "ISO-MRS-EMB2", ShortDescription = "360-degree True Stereophonic sound, 30+ hours playtime, IP67", Description = "Iconic brass-and-black Marshall design, Stack Mode pairing, USB-C fast charging.", CategoryId = catSpeakers.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 12800, OriginalPrice = 17999, SellingPrice = 14999, AvailableQuantity = 8, MinimumStockLevel = 3, ImageUrl = "/images/products/speaker-marshall-emberton2.jpg", SectionTag = "General", IsFeatured = false },

                // Additional Smartphone, Charger & Protection (3 items)
                new Product { Name = "Xiaomi 14 5G (12GB RAM, 512GB, Matte Black)", Brand = "XIAOMI", Model = "23127PN0CG", SKU = "ISO-XIA-14", ShortDescription = "Leica Summilux triple 50MP camera, Snapdragon 8 Gen 3, 90W HyperCharge", Description = "6.36-inch 1.5K 120Hz LTPO AMOLED display, IP68 rating, 4610mAh battery with 50W wireless HyperCharge.", CategoryId = catAndroid.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 49000, OriginalPrice = 69999, SellingPrice = 54999, AvailableQuantity = 13, MinimumStockLevel = 5, ImageUrl = "/images/products/phone-xiaomi-14.jpg", SectionTag = "General", IsFeatured = false },
                new Product { Name = "Apple 20W USB-C Power Adapter", Brand = "APPLE", Model = "MHJE3HN/A", SKU = "ISO-APL-20W", ShortDescription = "Fast, efficient USB-C wall charging for iPhone, iPad & AirPods", Description = "Official Apple 20W USB-C Power Delivery adapter engineered for safe, reliable fast charging.", CategoryId = catChargers.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 1350, OriginalPrice = 1900, SellingPrice = 1799, AvailableQuantity = 42, MinimumStockLevel = 10, ImageUrl = "/images/products/charger-apple-20w.jpg", SectionTag = "General", IsFeatured = false },
                new Product { Name = "IsoTech UltraClear 9H Tempered Glass Screen Guard", Brand = "ISOTECH", Model = "ISO-TG-9H", SKU = "ISO-ACC-TG9H", ShortDescription = "9H hardness edge-to-edge tempered glass with oleophobic coating", Description = "Bubble-free installation frame, 99.9% optical clarity, scratch and impact protection.", CategoryId = catCases.CategoryId, SupplierId = sup1.SupplierId, PurchasePrice = 220, OriginalPrice = 999, SellingPrice = 499, AvailableQuantity = 55, MinimumStockLevel = 15, ImageUrl = "/images/products/accessory-tempered-glass.jpg", SectionTag = "General", IsFeatured = false }
            };

            foreach (var prod in products)
            {
                if (!await context.Products.AnyAsync(p => p.SKU == prod.SKU))
                {
                    context.Products.Add(prod);
                }
            }
            await context.SaveChangesAsync();
        }

        if (!await context.Customers.AnyAsync())
        {
            context.Customers.AddRange(
                new Customer { FullName = "Ananya Joshi", Phone = "+91 98230 11223", Email = "ananya.joshi@example.com", Address = "Baner Road", City = "Pune", State = "Maharashtra" },
                new Customer { FullName = "Siddharth Verma", Phone = "+91 98111 44556", Email = "siddharth.v@example.com", Address = "Viman Nagar", City = "Pune", State = "Maharashtra" },
                new Customer { FullName = "Walk-in Retail Customer", Phone = "+91 90000 00000", Email = "retail@isotech.in", Address = "FC Road, Pune", City = "Pune", State = "Maharashtra" }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Sales.AnyAsync())
        {
            var customer = await context.Customers.FirstAsync();
            var billUser = await context.Users.FirstAsync(u => u.Username == "billing");
            var prod1 = await context.Products.FirstAsync(p => p.SKU == "ISO-APL-15BL");
            var prod2 = await context.Products.FirstAsync(p => p.SKU == "ISO-ACC-65W");

            decimal sub = prod1.SellingPrice + prod2.SellingPrice;
            decimal cgst = Math.Round(sub * 0.09m, 2);
            decimal sgst = Math.Round(sub * 0.09m, 2);
            decimal total = sub + cgst + sgst;

            var sale = new Sale
            {
                SaleNumber = "SAL-20261216-0001",
                CustomerId = customer.CustomerId,
                BilledByUserId = billUser.UserId,
                SaleDate = DateTime.UtcNow.AddHours(-3),
                Subtotal = sub,
                DiscountAmount = 0,
                CGSTAmount = cgst,
                SGSTAmount = sgst,
                IGSTAmount = 0,
                TotalGSTAmount = cgst + sgst,
                GrandTotal = total,
                PaymentMethod = "UPI",
                PaymentStatus = "Paid",
                IsInterState = false,
                Notes = "Initial flagship store sale",
                SaleDetails = new List<SaleDetail>
                {
                    new SaleDetail { ProductId = prod1.ProductId, Quantity = 1, UnitPrice = prod1.SellingPrice, LineTotal = prod1.SellingPrice },
                    new SaleDetail { ProductId = prod2.ProductId, Quantity = 1, UnitPrice = prod2.SellingPrice, LineTotal = prod2.SellingPrice }
                }
            };
            context.Sales.Add(sale);
            await context.SaveChangesAsync();

            context.Invoices.Add(new Invoice
            {
                InvoiceNumber = "INV-ISO-20261216-0001",
                SaleId = sale.SaleId,
                IssuedDate = sale.SaleDate,
                DueDate = sale.SaleDate,
                Status = "Paid",
                CustomerName = customer.FullName,
                CustomerPhone = customer.Phone,
                BillingAddress = $"{customer.Address}, {customer.City}, {customer.State}"
            });
            await context.SaveChangesAsync();
        }
    }
}
