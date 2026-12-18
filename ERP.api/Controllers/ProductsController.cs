using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/products")]
public class ProductsController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public ProductsController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] bool includeArchived = false, [FromQuery] string? itemType = null)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.Products.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(itemType))
            query = query.Where(p => p.ItemType == itemType.Trim());

        var items = await query
            .OrderBy(p => p.ProductName)
            .Select(p => new
            {
                p.ProductId,
                p.ProductCode,
                p.ProductName,
                p.ItemType,
                p.Unit,
                p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : "Uncategorized",
                p.UnitPrice,
                QuantityOnHand = db.Inventories
                    .Where(i => i.ProductId == p.ProductId)
                    .Select(i => (decimal?)i.QuantityOnHand)
                    .FirstOrDefault(),
                ReorderLevel = db.Inventories
                    .Where(i => i.ProductId == p.ProductId)
                    .Select(i => (decimal?)i.ReorderLevel)
                    .FirstOrDefault(),
                HasInventory = db.Inventories.Any(i => i.ProductId == p.ProductId),
                RecipeCount = db.RecipeItems.Count(r => r.ProductId == p.ProductId),
                p.IsActive,
                p.ArchivedAt,
                p.CreatedAt
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateProductRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        bool auto = string.IsNullOrWhiteSpace(req.ProductCode);
        if (!auto && await db.Products.AnyAsync(p => p.ProductCode == req.ProductCode!.Trim()))
            return Conflict(new { message = $"ProductCode '{req.ProductCode}' already exists." });

        var itemType = string.Equals(req.ItemType, "Ingredient", StringComparison.OrdinalIgnoreCase) ? "Ingredient" : "Menu";
        var unit = string.IsNullOrWhiteSpace(req.Unit) ? (itemType == "Ingredient" ? "kg" : "pcs") : req.Unit.Trim();

        int? categoryId = req.CategoryId;
        if (!categoryId.HasValue && !string.IsNullOrWhiteSpace(req.CategoryName))
        {
            var catName = req.CategoryName.Trim();
            var existingCat = await db.Categories.FirstOrDefaultAsync(c => c.CategoryName == catName);
            if (existingCat is null)
            {
                existingCat = new Category
                {
                    CategoryCode = CodeGenerator.Temp(),
                    CategoryName = catName,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                db.Categories.Add(existingCat);
                await db.SaveChangesAsync();
                existingCat.CategoryCode = CodeGenerator.Format("CAT", existingCat.CategoryId);
                await db.SaveChangesAsync();
            }
            categoryId = existingCat.CategoryId;
        }

        var product = new Product
        {
            ProductCode = auto ? CodeGenerator.Temp() : req.ProductCode!.Trim(),
            ProductName = req.ProductName.Trim(),
            ItemType = itemType,
            Unit = unit,
            CategoryId = categoryId,
            UnitPrice = req.UnitPrice,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        db.Products.Add(product);
        await db.SaveChangesAsync();

        if (auto)
        {
            product.ProductCode = CodeGenerator.Format(itemType == "Ingredient" ? "ING" : "PRD", product.ProductId);
            await db.SaveChangesAsync();
        }

        if (req.InitialStock.HasValue || req.ReorderLevel.HasValue)
        {
            decimal qty = Math.Max(0m, req.InitialStock ?? 0m);
            decimal reorder = Math.Max(0m, req.ReorderLevel ?? 5m);
            db.Inventories.Add(new Inventory
            {
                ProductId = product.ProductId,
                QuantityOnHand = qty,
                ReorderLevel = reorder,
                LastUpdated = DateTime.UtcNow
            });

            if (qty > 0)
            {
                db.StockTransactions.Add(new StockTransaction
                {
                    ProductId = product.ProductId,
                    TransactionType = "Opening Stock",
                    ReferenceNumber = product.ProductCode,
                    QuantityChange = qty,
                    BalanceAfter = qty,
                    UnitCost = product.UnitPrice,
                    Notes = "Initial stock on creation",
                    TransactionDate = DateTime.UtcNow
                });
            }
            await db.SaveChangesAsync();
        }

        return Created($"/tenant/{companyId}/products/{product.ProductId}", product);
    }

    [HttpPut("{productId:int}")]
    public async Task<IActionResult> Update(int companyId, int productId, [FromBody] CreateProductRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.ProductName) || req.UnitPrice < 0)
            return BadRequest(new { message = "Valid Product Name and non-negative Price are required." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
        if (product is null) return NotFound();

        int? categoryId = req.CategoryId;
        if (!categoryId.HasValue && !string.IsNullOrWhiteSpace(req.CategoryName))
        {
            var catName = req.CategoryName.Trim();
            var existingCat = await db.Categories.FirstOrDefaultAsync(c => c.CategoryName == catName);
            if (existingCat is null)
            {
                existingCat = new Category
                {
                    CategoryCode = CodeGenerator.Temp(),
                    CategoryName = catName,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                db.Categories.Add(existingCat);
                await db.SaveChangesAsync();
                existingCat.CategoryCode = CodeGenerator.Format("CAT", existingCat.CategoryId);
                await db.SaveChangesAsync();
            }
            categoryId = existingCat.CategoryId;
        }

        product.ProductName = req.ProductName.Trim();
        if (!string.IsNullOrWhiteSpace(req.ItemType))
            product.ItemType = string.Equals(req.ItemType, "Ingredient", StringComparison.OrdinalIgnoreCase) ? "Ingredient" : "Menu";
        if (!string.IsNullOrWhiteSpace(req.Unit))
            product.Unit = req.Unit.Trim();
        product.CategoryId = categoryId;
        product.UnitPrice = req.UnitPrice;

        await db.SaveChangesAsync();
        return Ok(product);
    }

    [HttpGet("{productId:int}/recipe")]
    public async Task<IActionResult> GetRecipe(int companyId, int productId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var items = await db.RecipeItems
            .AsNoTracking()
            .Where(r => r.ProductId == productId)
            .Select(r => new
            {
                r.RecipeItemId,
                r.ProductId,
                r.IngredientProductId,
                IngredientCode = r.Ingredient.ProductCode,
                IngredientName = r.Ingredient.ProductName,
                Unit = r.Ingredient.Unit,
                r.QuantityRequired,
                AvailableStock = db.Inventories.Where(i => i.ProductId == r.IngredientProductId).Select(i => (decimal?)i.QuantityOnHand).FirstOrDefault() ?? 0m
            })
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost("{productId:int}/recipe")]
    public async Task<IActionResult> AddOrUpdateRecipeItem(int companyId, int productId, [FromBody] SaveRecipeItemRequest req)
    {
        if (req.QuantityRequired <= 0)
            return BadRequest(new { message = "QuantityRequired must be greater than zero." });
        if (productId == req.IngredientProductId)
            return BadRequest(new { message = "A product cannot be an ingredient of itself." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var existing = await db.RecipeItems.FirstOrDefaultAsync(r =>
            r.ProductId == productId && r.IngredientProductId == req.IngredientProductId);

        if (existing is null)
        {
            existing = new RecipeItem
            {
                ProductId = productId,
                IngredientProductId = req.IngredientProductId,
                QuantityRequired = req.QuantityRequired
            };
            db.RecipeItems.Add(existing);
        }
        else
        {
            existing.QuantityRequired = req.QuantityRequired;
        }

        await db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpPut("{productId:int}/recipe/{recipeItemId:int}/remove")]
    public async Task<IActionResult> RemoveRecipeItem(int companyId, int productId, int recipeItemId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var row = await db.RecipeItems.FirstOrDefaultAsync(r => r.RecipeItemId == recipeItemId && r.ProductId == productId);
        if (row is null) return NotFound();
        db.RecipeItems.Remove(row);
        await db.SaveChangesAsync();
        return Ok(new { removed = true });
    }

    [HttpPut("{productId:int}/archive")]
    public async Task<IActionResult> Archive(int companyId, int productId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
        if (product is null) return NotFound();
        product.IsActive = false;
        product.ArchivedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(product);
    }

    [HttpPut("{productId:int}/restore")]
    public async Task<IActionResult> Restore(int companyId, int productId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
        if (product is null) return NotFound();
        product.IsActive = true;
        product.ArchivedAt = null;
        await db.SaveChangesAsync();
        return Ok(product);
    }
}