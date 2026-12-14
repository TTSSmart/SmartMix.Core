using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<ProductRepository> _logger;

    public ProductRepository(ISmartMixDatabase database, ILogger<ProductRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM products WHERE id = @Id";
        using var conn = _database.GetConnection();
        var product = await conn.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
        if (product != null)
        {
            product.Layers = (await GetLayersAsync(id, ct)).ToList();
        }
        return product;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM products ORDER BY name";
        using var conn = _database.GetConnection();
        var products = (await conn.QueryAsync<Product>(sql)).ToList();
        foreach (var p in products)
        {
            p.Layers = (await GetLayersAsync(p.Id, ct)).ToList();
        }
        return products;
    }

    public async Task<int> CreateAsync(Product product, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO products (name, code, description)
            VALUES (@Name, @Code, @Description);
            RETURNING id;";
        using var conn = _database.GetConnection();
        var id = await conn.ExecuteScalarAsync<int>(sql, product);
        if (product.Layers != null)
        {
            foreach (var layer in product.Layers)
            {
                layer.ProductId = id;
                await AddLayerAsync(layer, ct);
            }
        }
        return id;
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE products SET
                name = @Name, code = @Code, description = @Description
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, product);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM products WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<IReadOnlyList<ProductLayer>> GetLayersAsync(int productId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM product_layers WHERE product_id = @ProductId";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ProductLayer>(sql, new { ProductId = productId })).ToList();
    }

    public async Task<int> AddLayerAsync(ProductLayer layer, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO product_layers (product_id, recipe_id, volume)
            VALUES (@ProductId, @RecipeId, @Volume);
            RETURNING id;";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, layer);
    }

    public async Task DeleteLayerAsync(int layerId, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM product_layers WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = layerId });
    }

    public async Task<IReadOnlyList<Product>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM products WHERE name ILIKE @Term ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Product>(sql, new { Term = $"%{term}%" })).ToList();
    }
}