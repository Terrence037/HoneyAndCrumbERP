using ERP.api.Controllers;
using ERP.domain.entities;
using ERP.infrastructure.data;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace ERP.api.Seeding;

/// <summary>
/// Rebuilds the three demo client databases (A = Micro, B = Small, C = Medium) from the migrations and
/// fills them with realistic, plan-appropriate data. Everything is deterministic (fixed calendar, fixed
/// pseudo-random sequence), so running it on any machine produces the same data.
///
/// Run it from the ERP.api folder:   dotnet run --launch-profile https -- --seed-demo
/// It only runs in the Development environment. It shows exactly which databases it will touch and asks
/// for confirmation first. Tenant databases are named {prefix}TenantA/B/C (prefix: Seed:Demo:DatabasePrefix,
/// default "HoneyCrumb"); the Master database is whatever ConnectionStrings:MasterErp points to.
/// </summary>
public static class DemoDataSeeder
{
    private sealed record ClientSpec(
        string Code, string Name, string Plan, string Letter, string CredentialKey,
        int OrderCount, uint Seed, string OwnerName, string ManagerName, string StaffName);

    private static readonly ClientSpec[] Clients =
    {
        new("COMP-A", "Honey & Crumb Tenant A", "Micro",  "a", "TenantA", 55, 1101u, "Maria Santos",   "Carlo Mendoza", "Liza Ramos"),
        new("COMP-B", "Honey & Crumb Tenant B", "Small",  "b", "TenantB", 62, 2202u, "Jose Dela Cruz", "Anna Bautista", "Rene Garcia"),
        new("COMP-C", "Honey & Crumb Tenant C", "Medium", "c", "TenantC", 72, 3303u, "Rosa Villanueva", "Mark Aguilar", "Joy Fernandez"),
    };

    // A fixed calendar so every machine gets identical dates (Oct 1 - Dec 17, 2026).
    private static readonly DateTime Start = new(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc);
    private const int Days = 78;

    private static readonly Dictionary<string, decimal> PlanPrices = new()
    {
        ["Micro"] = 999.00m,
        ["Small"] = 2499.00m,
        ["Medium"] = 4499.00m
    };

    // ---------------------------------------------------------------- catalog data

    private sealed record Ingredient(string Name, string Unit, decimal Cost, int MinPo, int MaxPo, int SupplierSlot);

    private static readonly Ingredient[] Ingredients =
    {
        new("All-Purpose Flour", "kg", 52m, 40, 120, 0),   // 0
        new("Bread Flour", "kg", 58m, 40, 120, 0),         // 1
        new("White Sugar", "kg", 68m, 20, 60, 1),          // 2
        new("Butter", "kg", 420m, 8, 25, 2),               // 3
        new("Eggs", "pcs", 9m, 90, 300, 3),                // 4
        new("Fresh Milk", "L", 95m, 20, 60, 2),            // 5
        new("Instant Yeast", "kg", 380m, 2, 5, 0),         // 6
        new("Cocoa Powder", "kg", 480m, 3, 10, 4),         // 7
        new("Cream Cheese", "kg", 520m, 5, 15, 2),         // 8
        new("Ube Halaya", "kg", 350m, 5, 15, 4),           // 9
    };

    private sealed record MenuItem(string Name, string Unit, decimal Price, string Category, (int Ing, decimal Qty)[] Recipe);

    private static readonly MenuItem[] Menu =
    {
        new("Pandesal (pack of 12)", "box", 60m, "Breads", new[] { (1, 0.45m), (2, 0.03m), (6, 0.01m), (5, 0.08m), (3, 0.02m) }),
        new("Ensaymada", "pcs", 45m, "Breads", new[] { (1, 0.06m), (3, 0.03m), (2, 0.02m), (4, 1m), (6, 0.01m) }),
        new("Spanish Bread", "pcs", 25m, "Breads", new[] { (1, 0.05m), (3, 0.02m), (2, 0.02m), (6, 0.01m) }),
        new("Whole Loaf Bread", "pcs", 120m, "Breads", new[] { (1, 0.50m), (2, 0.03m), (6, 0.01m), (5, 0.10m) }),
        new("Cheese Bread", "pcs", 35m, "Breads", new[] { (0, 0.04m), (3, 0.02m), (8, 0.02m), (6, 0.01m) }),
        new("Butter Croissant", "pcs", 65m, "Pastries", new[] { (0, 0.07m), (3, 0.05m), (2, 0.01m), (6, 0.01m) }),
        new("Egg Tart", "pcs", 40m, "Pastries", new[] { (0, 0.04m), (4, 1m), (2, 0.02m), (3, 0.02m), (5, 0.05m) }),
        new("Cinnamon Roll", "pcs", 70m, "Pastries", new[] { (1, 0.08m), (3, 0.03m), (2, 0.04m), (6, 0.01m) }),
        new("Chocolate Muffin", "pcs", 55m, "Pastries", new[] { (0, 0.06m), (7, 0.02m), (2, 0.03m), (4, 1m) }),
        new("Chocolate Cake (whole)", "pcs", 650m, "Cakes", new[] { (0, 0.40m), (7, 0.08m), (2, 0.30m), (3, 0.15m), (4, 6m) }),
        new("Ube Cake (whole)", "pcs", 720m, "Cakes", new[] { (0, 0.40m), (9, 0.35m), (2, 0.25m), (3, 0.15m), (4, 6m) }),
        new("Cheesecake Slice", "pcs", 110m, "Cakes", new[] { (8, 0.12m), (2, 0.03m), (4, 1m), (3, 0.02m) }),
        new("Fudgy Brownies (box of 6)", "box", 180m, "Cakes", new[] { (7, 0.06m), (3, 0.08m), (2, 0.10m), (4, 2m), (0, 0.05m) }),
        new("Brewed Coffee", "pcs", 80m, "Beverages", Array.Empty<(int, decimal)>()),
        new("Iced Tea", "pcs", 60m, "Beverages", Array.Empty<(int, decimal)>()),
    };

    private static readonly string[] CustomerNames =
    {
        "Walk-in Customer", "Andrea Lopez", "Benjie Navarro", "Cecilia Ortega", "Daniel Pascual", "Erika Salazar",
        "Francis Domingo", "Gina Alcantara", "Harold Bautista", "Isabel Jimenez", "Jerome Aguilar", "Katrina Valdez",
        "Leo Manalo", "Mia Fernandez", "Nathan Soriano", "Olive Padilla", "Patrick Enriquez", "Queenie Rosales",
        "Rico Zamora", "Sheila Marquez", "Tomas Velasco", "Uma Dizon", "Vic Guerrero"
    };

    private static readonly string[] Streets =
    {
        "Roxas Ave", "Quimpo Blvd", "J.P. Laurel Ave", "Lanang", "Matina Pangi", "Buhangin", "Agdao", "Bajada", "Ecoland", "Toril"
    };

    private static readonly (string Name, string Contact)[] SupplierData =
    {
        ("Mindanao Flour Mills", "Ben Castillo"),
        ("Sweet Cane Traders", "Rina Dalisay"),
        ("Dairy Delight Supply", "Marco Estrada"),
        ("Egg Basket Farms", "Luz Pineda"),
        ("Cacao & Co. Imports", "Ariel Tolentino"),
    };

    private static readonly (string Name, string Position, decimal Salary)[] EmployeeData =
    {
        ("Ramon Villareal", "Head Baker", 24000m),
        ("Jenny Aquino", "Pastry Chef", 22000m),
        ("Mark Tan", "Cashier", 16500m),
        ("Grace Lim", "Baker", 18000m),
        ("Paolo Rivera", "Delivery Rider", 15000m),
        ("Nina Castro", "Store Supervisor", 21000m),
        ("Dante Flores", "Baker's Assistant", 15500m),
        ("Alma Cruz", "Cashier", 16500m),
    };

    private static readonly (string Name, string Address, string Contact)[] BranchData =
    {
        ("Main Branch", "Roxas Ave, Davao City", "(082) 221-0001"),
        ("Lanang Branch", "Lanang, Davao City", "(082) 221-0002"),
        ("Matina Branch", "Matina Pangi, Davao City", "(082) 221-0003"),
    };

    private static readonly (string Label, DateTime End, bool Paid)[] PayPeriods =
    {
        ("Oct 1-15, 2026", new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc), true),
        ("Oct 16-31, 2026", new DateTime(2026, 10, 31, 0, 0, 0, DateTimeKind.Utc), true),
        ("Nov 1-15, 2026", new DateTime(2026, 11, 15, 0, 0, 0, DateTimeKind.Utc), true),
        ("Nov 16-30, 2026", new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc), true),
        ("Dec 1-15, 2026", new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc), false),
    };

    // ---------------------------------------------------------------- helpers

    // Small deterministic generator, so the same numbers come out on every machine and .NET version.
    private sealed class Rng
    {
        private uint _state;
        public Rng(uint seed) { _state = seed; }

        public int Next(int maxExclusive)
        {
            _state = unchecked(_state * 1664525u + 1013904223u);
            return (int)((_state >> 8) % (uint)maxExclusive);
        }

        public int Range(int minInclusive, int maxInclusive) => minInclusive + Next(maxInclusive - minInclusive + 1);
    }

    private sealed class LedgerEvent
    {
        public DateTime Date;
        public int Seq;
        public int ProductId;
        public string Type = string.Empty;
        public string Ref = string.Empty;
        public decimal Qty;
        public decimal UnitCost;
        public string Notes = string.Empty;
    }

    private static decimal R2(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    private static string Code(string prefix, int n) => $"{prefix}-{n:D4}";
    private static int Level(string plan) => plan == "Medium" ? 3 : plan == "Small" ? 2 : 1;

    // ---------------------------------------------------------------- entry point

    public static async Task<bool> RunAsync(
        IServiceProvider services, IConfiguration config, IHostEnvironment env, ILogger logger, bool reset, bool assumeYes)
    {
        if (!env.IsDevelopment())
        {
            logger.LogError("Demo data seeding only runs in the Development environment. Nothing was changed.");
            return false;
        }

        try
        {
            using var scope = services.CreateScope();
            var sp = scope.ServiceProvider;
            var master = sp.GetRequiredService<MasterErpDbContext>();
            var users = sp.GetRequiredService<UserManager<ApplicationUser>>();
            var tenantFactory = sp.GetRequiredService<ITenantDbContextFactory>();

            var password = config["Seed:Demo:Password"];
            if (string.IsNullOrWhiteSpace(password)) password = "Demo1234";
            var serverName = config["Seed:Demo:ServerName"];
            if (string.IsNullOrWhiteSpace(serverName)) serverName = @"(localdb)\mssqllocaldb";

            var prefix = config["Seed:Demo:DatabasePrefix"];
            if (string.IsNullOrWhiteSpace(prefix)) prefix = "HoneyCrumb";
            prefix = prefix.Trim();
            if (!Regex.IsMatch(prefix, "^[A-Za-z][A-Za-z0-9_]{1,40}$"))
            {
                logger.LogError("Seed:Demo:DatabasePrefix must be letters, digits or underscores (2-41 characters, starting with a letter).");
                return false;
            }

            var masterConnection = config.GetConnectionString("MasterErp");
            if (string.IsNullOrWhiteSpace(masterConnection))
            {
                logger.LogError("ConnectionStrings:MasterErp is not configured.");
                return false;
            }

            var masterBuilder = new SqlConnectionStringBuilder(masterConnection);
            var tenantDbNames = Clients.ToDictionary(c => c.Code, c => TenantDbName(prefix, c));
            if (tenantDbNames.Values.Any(n => string.Equals(n, masterBuilder.InitialCatalog, StringComparison.OrdinalIgnoreCase)))
            {
                logger.LogError("A tenant database name equals the Master database name ({Name}). Choose a different Seed:Demo:DatabasePrefix.", masterBuilder.InitialCatalog);
                return false;
            }

            // Show exactly what will be touched, and ask before anything is dropped.
            var existing = await ExistingDatabasesAsync(masterConnection, tenantDbNames.Values.Prepend(masterBuilder.InitialCatalog));
            Console.WriteLine();
            Console.WriteLine($"SQL Server       : {masterBuilder.DataSource}");
            Console.WriteLine($"Master database  : {masterBuilder.InitialCatalog}  " +
                (existing[masterBuilder.InitialCatalog]
                    ? "(exists: companies COMP-A/B/C and their users will be reset)"
                    : "(will be created)"));
            foreach (var spec in Clients)
            {
                var name = tenantDbNames[spec.Code];
                Console.WriteLine($"Tenant database  : {name}  " +
                    (existing[name]
                        ? (reset ? "(EXISTS: will be DROPPED and recreated)" : "(exists: kept, only filled if empty)")
                        : "(will be created)"));
            }
            Console.WriteLine();

            if (reset && !assumeYes)
            {
                Console.Write($"To continue, type the Master database name ({masterBuilder.InitialCatalog}); anything else cancels: ");
                var typed = Console.ReadLine();
                if (!string.Equals(typed?.Trim(), masterBuilder.InitialCatalog, StringComparison.OrdinalIgnoreCase))
                {
                    logger.LogWarning("Cancelled. Nothing was changed.");
                    return false;
                }
            }

            logger.LogInformation("Preparing the Master database...");
            await master.Database.MigrateAsync();

            await EnsureSuperAdminAsync(users, password, logger);

            foreach (var spec in Clients)
                await SeedClientAsync(spec, tenantDbNames[spec.Code], master, users, tenantFactory, password, serverName, reset, logger);

            logger.LogInformation("Demo data is ready. Sign in with company code COMP-A / COMP-B / COMP-C.");
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Demo seeding failed.");
            return false;
        }
    }

    private static string TenantDbName(string prefix, ClientSpec spec) => $"{prefix}Tenant{spec.Letter.ToUpperInvariant()}";

    private static async Task<Dictionary<string, bool>> ExistingDatabasesAsync(string masterConnectionString, IEnumerable<string> names)
    {
        var systemConnection = new SqlConnectionStringBuilder(masterConnectionString) { InitialCatalog = "master" };
        var result = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

        await using var connection = new SqlConnection(systemConnection.ConnectionString);
        await connection.OpenAsync();
        foreach (var name in names)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT DB_ID(@name)";
            command.Parameters.AddWithValue("@name", name);
            var value = await command.ExecuteScalarAsync();
            result[name] = value is not null && value != DBNull.Value;
        }
        return result;
    }

    private static async Task EnsureSuperAdminAsync(UserManager<ApplicationUser> users, string password, ILogger logger)
    {
        if (await users.Users.AnyAsync(u => u.Role == "SuperAdmin")) return;

        var admin = new ApplicationUser { UserName = "superadmin", FullName = "Platform Super Admin", Role = "SuperAdmin", IsActive = true };
        var result = await users.CreateAsync(admin, password);
        if (result.Succeeded) logger.LogInformation("No Super Admin existed, so 'superadmin' was created.");
        else logger.LogWarning("Super Admin could not be created: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
    }

    // ---------------------------------------------------------------- one client

    private static async Task SeedClientAsync(
        ClientSpec spec, string dbName, MasterErpDbContext master, UserManager<ApplicationUser> users,
        ITenantDbContextFactory tenantFactory, string password, string serverName, bool reset, ILogger logger)
    {
        logger.LogInformation("--- {Code} ({Plan}) ---", spec.Code, spec.Plan);

        // 1. Company
        var company = await master.Companies.FirstOrDefaultAsync(c => c.CompanyCode == spec.Code);
        if (company is null)
        {
            company = new Company { CompanyCode = spec.Code, CompanyName = spec.Name, SubscriptionPlan = spec.Plan, IsActive = true, CreatedAt = Start.AddDays(-60) };
            master.Companies.Add(company);
        }
        else
        {
            company.CompanyName = spec.Name;
            company.SubscriptionPlan = spec.Plan;
            company.IsActive = true;
            company.ArchivedAt = null;
        }
        await master.SaveChangesAsync();

        // 2. Link to its tenant database
        var link = await master.CompanyDatabases.FirstOrDefaultAsync(d => d.CompanyId == company.CompanyId);
        if (link is null)
        {
            link = new CompanyDatabase
            {
                CompanyId = company.CompanyId,
                ServerName = serverName,
                DatabaseName = dbName,
                CredentialKey = spec.CredentialKey,
                IsActive = true
            };
            master.CompanyDatabases.Add(link);
        }
        else
        {
            // Point the company at exactly the database that was shown in the confirmation.
            link.ServerName = serverName;
            link.DatabaseName = dbName;
            link.IsActive = true;
            if (string.IsNullOrWhiteSpace(link.CredentialKey)) link.CredentialKey = spec.CredentialKey;
        }
        await master.SaveChangesAsync();

        // 3. Tenant database
        List<Branch> branches;
        await using (var db = await tenantFactory.CreateDbContextAsync(company.CompanyId))
        {
            if (reset)
            {
                try
                {
                    await db.Database.EnsureDeletedAsync();
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Could not drop {Db} (is it open in another tool?). Its contents will be cleared instead.", link.DatabaseName);
                }
            }

            await db.Database.MigrateAsync();

            bool hasData = await db.Orders.AnyAsync() || await db.Products.AnyAsync();
            if (hasData && reset)
            {
                await WipeAsync(db);
                hasData = false;
            }

            if (hasData)
                logger.LogInformation("{Db} already has data, so it was left unchanged (run without --no-reset to rebuild it).", link.DatabaseName);
            else
                await SeedTenantAsync(db, spec, logger);

            branches = await db.Branches.OrderBy(b => b.BranchId).ToListAsync();
        }

        // 4. Master-side records: users, module access and subscription history
        if (reset)
        {
            var oldUsers = await master.Users.Where(u => u.CompanyId == company.CompanyId).ToListAsync();
            var oldIds = oldUsers.Select(u => u.Id).ToList();
            master.UserPermissions.RemoveRange(await master.UserPermissions.Where(p => oldIds.Contains(p.UserId)).ToListAsync());
            master.Users.RemoveRange(oldUsers);
            master.CompanyAddOns.RemoveRange(await master.CompanyAddOns.Where(a => a.CompanyId == company.CompanyId).ToListAsync());
            master.SubscriptionPayments.RemoveRange(await master.SubscriptionPayments.Where(p => p.CompanyId == company.CompanyId).ToListAsync());
            await master.SaveChangesAsync();
        }

        var mainBranch = branches.Count > 0 ? branches[0] : null;
        var secondBranch = branches.Count > 1 ? branches[1] : mainBranch;

        await EnsureUserAsync(users, master, "owner" + spec.Letter, spec.OwnerName, "Owner", company, "1234", null, password, logger);
        await EnsureUserAsync(users, master, "manager" + spec.Letter, spec.ManagerName, "Manager", company, "5678", mainBranch, password, logger);
        await EnsureUserAsync(users, master, "staff" + spec.Letter, spec.StaffName, "Staff", company, string.Empty, secondBranch, password, logger);

        if (!await master.SubscriptionPayments.AnyAsync(p => p.CompanyId == company.CompanyId))
        {
            decimal price = PlanPrices[spec.Plan];
            for (int m = 0; m < 3; m++)
            {
                var paidAt = new DateTime(2026, 10 + m, 1, 9, 0, 0, DateTimeKind.Utc);
                master.SubscriptionPayments.Add(new SubscriptionPayment
                {
                    CompanyId = company.CompanyId,
                    PlanName = spec.Plan,
                    AddOnModules = "(None)",
                    BasePlanPrice = price,
                    AddOnsPrice = 0m,
                    TotalAmount = price,
                    PaymentMethod = m == 1 ? "Card" : "GCash",
                    ReferenceNumber = $"SUB-{spec.Letter.ToUpperInvariant()}-2026{10 + m}",
                    PaidAt = paidAt
                });
            }
            await master.SaveChangesAsync();
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> users, MasterErpDbContext master, string userName, string fullName, string role,
        Company company, string pin, Branch? branch, string password, ILogger logger)
    {
        var existing = await users.FindByNameAsync(userName);
        if (existing is not null) return;

        var user = new ApplicationUser
        {
            UserName = userName,
            FullName = fullName,
            Role = role,
            IsActive = true,
            CompanyId = company.CompanyId,
            OverridePin = pin,
            BranchId = branch?.BranchId,
            BranchName = branch?.BranchName ?? string.Empty
        };

        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            logger.LogWarning("User '{User}' could not be created: {Errors}", userName, string.Join("; ", result.Errors.Select(e => e.Description)));
            return;
        }

        // Managers and Staff get the diagram's default modules, limited to what the plan includes.
        if (role != "Owner" && UsersController.RoleDefaults.TryGetValue(role, out var defaults))
        {
            var allowed = UsersController.AllowedModulesForPlan(company.SubscriptionPlan);
            foreach (var module in defaults.Where(m => allowed.Contains(m)))
                master.UserPermissions.Add(new UserPermission { UserId = user.Id, ModuleName = module, GrantedAt = Start });
            await master.SaveChangesAsync();
        }
    }

    private static async Task WipeAsync(TenantErpDbContext db)
    {
        await db.Payments.ExecuteDeleteAsync();
        await db.OrderItems.ExecuteDeleteAsync();
        await db.Orders.ExecuteDeleteAsync();
        await db.StockTransactions.ExecuteDeleteAsync();
        await db.ProductionBatches.ExecuteDeleteAsync();
        await db.PurchaseOrders.ExecuteDeleteAsync();
        await db.RecipeItems.ExecuteDeleteAsync();
        await db.Inventories.ExecuteDeleteAsync();
        await db.PayrollRecords.ExecuteDeleteAsync();
        await db.Employees.ExecuteDeleteAsync();
        await db.Products.ExecuteDeleteAsync();
        await db.Categories.ExecuteDeleteAsync();
        await db.Customers.ExecuteDeleteAsync();
        await db.Suppliers.ExecuteDeleteAsync();
        await db.Branches.ExecuteDeleteAsync();
    }

    // ---------------------------------------------------------------- tenant data

    private static async Task SeedTenantAsync(TenantErpDbContext db, ClientSpec spec, ILogger logger)
    {
        var rng = new Rng(spec.Seed);
        int level = Level(spec.Plan);
        var created = Start.AddDays(-30);
        var events = new List<LedgerEvent>();
        int seq = 0;

        // ---- Menu & Ingredients (Micro and up)
        var categoryNames = new[] { "Breads", "Pastries", "Cakes", "Beverages", "Baking Ingredients" };
        var categories = categoryNames.Select((n, i) => new Category { CategoryCode = Code("CAT", i + 1), CategoryName = n, CreatedAt = created }).ToList();
        db.Categories.AddRange(categories);
        await db.SaveChangesAsync();
        int CategoryId(string name) => categories.First(c => c.CategoryName == name).CategoryId;

        int productNo = 1;
        var ingredientProducts = Ingredients.Select(i => new Product
        {
            ProductCode = Code("PRD", productNo++), ProductName = i.Name, ItemType = "Ingredient", Unit = i.Unit,
            CategoryId = CategoryId("Baking Ingredients"), UnitPrice = i.Cost, IsActive = true, CreatedAt = created
        }).ToList();
        var menuProducts = Menu.Select(m => new Product
        {
            ProductCode = Code("PRD", productNo++), ProductName = m.Name, ItemType = "Menu", Unit = m.Unit,
            CategoryId = CategoryId(m.Category), UnitPrice = m.Price, IsActive = true, CreatedAt = created
        }).ToList();
        db.Products.AddRange(ingredientProducts);
        db.Products.AddRange(menuProducts);
        await db.SaveChangesAsync();

        for (int m = 0; m < Menu.Length; m++)
        {
            foreach (var (ing, qty) in Menu[m].Recipe)
            {
                db.RecipeItems.Add(new RecipeItem
                {
                    ProductId = menuProducts[m].ProductId,
                    IngredientProductId = ingredientProducts[ing].ProductId,
                    QuantityRequired = qty
                });
            }
        }

        // ---- Customers (Micro and up)
        int customerCount = level == 1 ? 15 : level == 2 ? 19 : 23;
        var customers = new List<Customer>();
        for (int i = 0; i < customerCount; i++)
        {
            string name = CustomerNames[i];
            bool walkIn = i == 0;
            customers.Add(new Customer
            {
                CustomerCode = Code("CUS", i + 1),
                CustomerName = name,
                ContactNumber = walkIn ? string.Empty : $"0917{1000000 + ((i * 7919 + (int)spec.Seed) % 8999999):D7}",
                Email = walkIn ? string.Empty : name.ToLowerInvariant().Replace(" ", ".") + "@example.com",
                Address = walkIn ? string.Empty : $"{10 + i * 3} {Streets[i % Streets.Length]}, Davao City",
                CreatedAt = created
            });
        }
        db.Customers.AddRange(customers);

        // ---- Medium: branches. Small and up: suppliers and employees (payroll needs employees).
        var branches = new List<Branch>();
        if (level >= 3)
        {
            branches = BranchData.Select((b, i) => new Branch
            {
                BranchCode = Code("BRN", i + 1), BranchName = b.Name, Address = b.Address, ContactNumber = b.Contact, CreatedAt = created
            }).ToList();
            db.Branches.AddRange(branches);
        }

        var suppliers = new List<Supplier>();
        if (level >= 2)
        {
            int supplierCount = level == 2 ? 4 : 5;
            for (int i = 0; i < supplierCount; i++)
            {
                suppliers.Add(new Supplier
                {
                    SupplierCode = Code("SUP", i + 1),
                    SupplierName = SupplierData[i].Name,
                    ContactPerson = SupplierData[i].Contact,
                    ContactNumber = $"0918{2000000 + i * 31337:D7}",
                    Email = "sales@" + SupplierData[i].Name.ToLowerInvariant().Replace(" ", "").Replace("&", "and").Replace(".", "") + ".example.com",
                    Address = $"{Streets[(i + 4) % Streets.Length]}, Davao City",
                    CreatedAt = created
                });
            }
            db.Suppliers.AddRange(suppliers);
        }
        await db.SaveChangesAsync();

        var employees = new List<Employee>();
        if (level >= 2)
        {
            int employeeCount = level == 2 ? 5 : 8;
            for (int i = 0; i < employeeCount; i++)
            {
                employees.Add(new Employee
                {
                    EmployeeCode = Code("EMP", i + 1),
                    FullName = EmployeeData[i].Name,
                    Position = EmployeeData[i].Position,
                    BaseSalary = EmployeeData[i].Salary,
                    BranchId = branches.Count > 0 ? branches[i % branches.Count].BranchId : null,
                    HireDate = new DateTime(2025, 3, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(i * 23),
                    IsActive = true
                });
            }
            db.Employees.AddRange(employees);
            await db.SaveChangesAsync();
        }

        // ---- Production batches (Micro and up: Ingredients / Stock screen)
        int batchCount = level == 1 ? 8 : level == 2 ? 10 : 14;
        var recipeMenu = Enumerable.Range(0, Menu.Length).Where(i => Menu[i].Recipe.Length > 0).ToList();
        var batchPlans = new List<(DateTime Date, int MenuIndex, decimal Qty)>();
        for (int i = 0; i < batchCount; i++)
        {
            int mi = recipeMenu[rng.Next(recipeMenu.Count)];
            decimal qty = Menu[mi].Price >= 600m ? rng.Range(6, 15) : rng.Range(20, 60);
            batchPlans.Add((Start.AddDays((int)((long)i * Days / batchCount)).AddHours(5), mi, qty));
        }

        var batches = new List<ProductionBatch>();
        foreach (var plan in batchPlans.OrderBy(b => b.Date))
        {
            decimal cost = 0m;
            foreach (var (ing, req) in Menu[plan.MenuIndex].Recipe)
                cost += R2(req * plan.Qty) * Ingredients[ing].Cost;

            batches.Add(new ProductionBatch
            {
                BatchNumber = Code("BTH", batches.Count + 1),
                ProductId = menuProducts[plan.MenuIndex].ProductId,
                QuantityProduced = plan.Qty,
                ProductionCost = R2(cost),
                Notes = "Daily production run",
                ProducedAt = plan.Date,
                IsActive = true
            });

            foreach (var (ing, req) in Menu[plan.MenuIndex].Recipe)
            {
                events.Add(new LedgerEvent
                {
                    Date = plan.Date, Seq = seq++, ProductId = ingredientProducts[ing].ProductId,
                    Type = "Production Consumed", Ref = Code("BTH", batches.Count),
                    Qty = -R2(req * plan.Qty), UnitCost = Ingredients[ing].Cost,
                    Notes = "Used to bake " + Menu[plan.MenuIndex].Name
                });
            }
            events.Add(new LedgerEvent
            {
                Date = plan.Date, Seq = seq++, ProductId = menuProducts[plan.MenuIndex].ProductId,
                Type = "Production Output", Ref = Code("BTH", batches.Count),
                Qty = plan.Qty, UnitCost = R2(cost / plan.Qty), Notes = "Daily production run"
            });
        }
        db.ProductionBatches.AddRange(batches);

        // ---- Purchase orders (Small and up: Supply Chain)
        var purchaseOrders = new List<PurchaseOrder>();
        if (level >= 2)
        {
            int poCount = level == 2 ? 14 : 20;
            for (int j = 0; j < poCount; j++)
            {
                int ing = j % Ingredients.Length;
                var date = Start.AddDays((int)((long)j * Days / poCount)).AddHours(9);
                decimal qty = rng.Range(Ingredients[ing].MinPo, Ingredients[ing].MaxPo);
                decimal unitCost = R2(Ingredients[ing].Cost * (95 + rng.Next(11)) / 100m);
                var supplier = suppliers[Ingredients[ing].SupplierSlot % suppliers.Count];
                bool received = j < poCount - 2;

                var po = new PurchaseOrder
                {
                    PoNumber = Code("PO", j + 1),
                    SupplierId = supplier.SupplierId,
                    ProductId = ingredientProducts[ing].ProductId,
                    Quantity = qty,
                    UnitCost = unitCost,
                    TotalCost = R2(qty * unitCost),
                    Status = received ? "Received" : "Pending",
                    OrderDate = date,
                    IsActive = true
                };
                purchaseOrders.Add(po);

                if (received)
                {
                    events.Add(new LedgerEvent
                    {
                        Date = date.AddDays(1), Seq = seq++, ProductId = po.ProductId, Type = "Purchase (PO)",
                        Ref = po.PoNumber, Qty = qty, UnitCost = unitCost, Notes = "Received from " + supplier.SupplierName
                    });
                }
            }
            db.PurchaseOrders.AddRange(purchaseOrders);
        }

        // ---- Orders and payments (Micro and up: Sales, Record Payment, Track Order Status)
        var drafts = new List<(DateTime Date, int Index)>();
        for (int i = 0; i < spec.OrderCount; i++)
        {
            int day = (int)((long)i * Days / spec.OrderCount);
            drafts.Add((Start.AddDays(day).AddHours(7 + rng.Next(11)).AddMinutes(rng.Next(60)), i));
        }

        var orders = new List<Order>();
        var orderLines = new List<List<(int MenuIndex, decimal Qty)>>();
        int activeOrders = 0;   // orders from the last week stay open, cycling Pending -> Baking -> Ready
        foreach (var draft in drafts.OrderBy(d => d.Date).ThenBy(d => d.Index))
        {
            int i = draft.Index;
            var date = draft.Date;

            var customer = customers[rng.Next(100) < 30 ? 0 : 1 + rng.Next(customers.Count - 1)];

            var chosen = new List<int>();
            int lineCount = rng.Range(1, 4);
            while (chosen.Count < lineCount)
            {
                int idx = rng.Next(Menu.Length);
                if (!chosen.Contains(idx)) chosen.Add(idx);
            }

            var lines = new List<(int MenuIndex, decimal Qty)>();
            var order = new Order
            {
                OrderNumber = Code("ORD", orders.Count + 1),
                CustomerId = customer.CustomerId,
                OrderDate = date,
                BranchId = branches.Count > 0 ? branches[rng.Next(branches.Count)].BranchId : null,
                IsActive = true
            };

            decimal total = 0m;
            foreach (int idx in chosen)
            {
                decimal qty = Menu[idx].Price >= 600m ? rng.Range(1, 2) : rng.Range(1, 6);
                decimal lineTotal = R2(Menu[idx].Price * qty);
                total += lineTotal;
                lines.Add((idx, qty));
                order.Items.Add(new OrderItem { ProductId = menuProducts[idx].ProductId, Quantity = qty, UnitPrice = Menu[idx].Price, LineTotal = lineTotal });
            }

            decimal vatable = R2(total / 1.12m);
            order.TotalAmount = total;
            order.VatableSales = vatable;
            order.VatAmount = total - vatable;

            bool recent = date >= Start.AddDays(Days - 7);
            string status;
            if (!recent && i % 11 == 7) status = "Cancelled";
            else if (recent) status = new[] { "Pending", "Baking", "Ready" }[activeOrders++ % 3];
            else status = "Completed";
            order.OrderStatus = status;

            int roll = rng.Next(100);
            decimal paid;
            if (status == "Cancelled") paid = 0m;
            else if (status == "Pending" || status == "Baking") paid = roll < 50 ? R2(total * 0.5m) : 0m;
            else if (status == "Ready") paid = roll < 70 ? total : R2(total * 0.5m);
            else paid = roll < 82 ? total : roll < 92 ? R2(total * 0.6m) : 0m;

            if (paid > 0m)
            {
                bool installments = paid == total && status == "Completed" && rng.Next(100) < 15;
                if (installments)
                {
                    decimal first = R2(total * 0.5m);
                    order.Payments.Add(NewPayment(rng, first, date.AddMinutes(5)));
                    order.Payments.Add(NewPayment(rng, total - first, date.AddDays(1)));
                }
                else
                {
                    order.Payments.Add(NewPayment(rng, paid, date.AddMinutes(5)));
                }
            }

            order.PaidAmount = paid;
            order.PaymentStatus = paid <= 0m ? "Unpaid" : paid >= total ? "Paid" : "Partial";

            orders.Add(order);
            orderLines.Add(lines);
        }

        for (int o = 0; o < orders.Count; o++)
        {
            var order = orders[o];
            foreach (var (menuIndex, qty) in orderLines[o])
            {
                events.Add(new LedgerEvent
                {
                    Date = order.OrderDate, Seq = seq++, ProductId = menuProducts[menuIndex].ProductId, Type = "Order Sale",
                    Ref = order.OrderNumber, Qty = -qty, UnitCost = Menu[menuIndex].Price, Notes = "Order sale"
                });
                if (order.OrderStatus == "Cancelled")
                {
                    events.Add(new LedgerEvent
                    {
                        Date = order.OrderDate.AddMinutes(45), Seq = seq++, ProductId = menuProducts[menuIndex].ProductId,
                        Type = "Cancel Restock", Ref = order.OrderNumber, Qty = qty, UnitCost = Menu[menuIndex].Price,
                        Notes = "Order cancelled"
                    });
                }
            }
        }
        db.Orders.AddRange(orders);

        // ---- Payroll (Small and up)
        int payrollCount = 0;
        if (level >= 2)
        {
            foreach (var period in PayPeriods)
            {
                foreach (var emp in employees)
                {
                    var record = new PayrollRecord
                    {
                        EmployeeId = emp.EmployeeId,
                        PayPeriod = period.Label,
                        PaySchedule = "Semi-Monthly",
                        BasicPay = R2(emp.BaseSalary / 2m),
                        OvertimeHolidayPay = rng.Next(4) == 0 ? rng.Range(1, 12) * 100m : 0m,
                        TaxableAllowances = 0m,
                        NonTaxableAllowances = 500m,
                        AbsencesTardiness = rng.Next(6) == 0 ? rng.Range(1, 4) * 100m : 0m,
                        OtherDeductions = rng.Next(8) == 0 ? 500m : 0m,
                        Status = period.Paid ? "Paid" : "Pending",
                        CreatedAt = period.End.AddHours(9),
                        IsActive = true
                    };
                    PayrollController.ComputePh2026Payroll(record);
                    db.PayrollRecords.Add(record);
                    payrollCount++;
                }
            }
        }

        // ---- Stock ledger and inventory: opening balances sized so stock never goes negative
        var outflow = events.Where(e => e.Qty < 0).GroupBy(e => e.ProductId).ToDictionary(g => g.Key, g => -g.Sum(e => e.Qty));
        var allProducts = ingredientProducts.Concat(menuProducts).ToList();
        foreach (var p in allProducts)
        {
            outflow.TryGetValue(p.ProductId, out var need);
            events.Add(new LedgerEvent
            {
                Date = Start, Seq = -1, ProductId = p.ProductId, Type = "Opening Stock", Ref = "OPENING",
                Qty = Math.Ceiling(need * 1.2m) + (p.ItemType == "Ingredient" ? 20m : 25m), UnitCost = p.UnitPrice, Notes = "Opening balance"
            });
        }

        var balance = new Dictionary<int, decimal>();
        var lastDate = new Dictionary<int, DateTime>();
        foreach (var e in events.OrderBy(e => e.Date).ThenBy(e => e.Seq))
        {
            balance.TryGetValue(e.ProductId, out var running);
            running += e.Qty;
            balance[e.ProductId] = running;
            lastDate[e.ProductId] = e.Date;
            db.StockTransactions.Add(new StockTransaction
            {
                ProductId = e.ProductId, TransactionType = e.Type, ReferenceNumber = e.Ref, QuantityChange = e.Qty,
                BalanceAfter = running, UnitCost = e.UnitCost, Notes = e.Notes, TransactionDate = e.Date
            });
        }

        for (int k = 0; k < allProducts.Count; k++)
        {
            var p = allProducts[k];
            decimal onHand = balance[p.ProductId];
            bool ingredient = p.ItemType == "Ingredient";
            // Butter and cocoa end below their reorder level so the low-stock alerts have something to show.
            bool lowOnPurpose = ingredient && (p.ProductName == "Butter" || p.ProductName == "Cocoa Powder");
            db.Inventories.Add(new Inventory
            {
                ProductId = p.ProductId,
                QuantityOnHand = onHand,
                ReorderLevel = lowOnPurpose ? onHand + 5m : (ingredient ? 15m : 10m),
                LastUpdated = lastDate[p.ProductId]
            });
        }

        await db.SaveChangesAsync();

        int completed = orders.Count(o => o.OrderStatus == "Completed");
        int cancelled = orders.Count(o => o.OrderStatus == "Cancelled");
        logger.LogInformation(
            "Seeded {Orders} orders ({Completed} completed, {Cancelled} cancelled), {Payments} payments, {Items} menu items, {Ingredients} ingredients, " +
            "{Customers} customers, {Batches} production batches, {Pos} purchase orders, {Employees} employees, {Payroll} payroll records, {Branches} branches.",
            orders.Count, completed, cancelled, orders.Sum(o => o.Payments.Count), Menu.Length, Ingredients.Length,
            customers.Count, batches.Count, purchaseOrders.Count, employees.Count, payrollCount, branches.Count);
    }

    private static Payment NewPayment(Rng rng, decimal amount, DateTime date)
    {
        int m = rng.Next(100);
        string method = m < 55 ? "Cash" : m < 85 ? "GCash" : "Card";
        string reference = method == "Cash" ? string.Empty
            : method == "GCash" ? "GC" + rng.Range(100000000, 999999999)
            : "CARD-" + rng.Range(100000, 999999);
        return new Payment { Amount = amount, PaymentMethod = method, ReferenceNumber = reference, PaymentDate = date };
    }
}
