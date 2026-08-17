using System.Globalization;

namespace ProductRepositoryAsync;

/// <summary>
/// Represents a product storage service and provides a set of methods for managing the list of products.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly string productCollectionName;
    private readonly IDatabase database;

    public ProductRepository(string productCollectionName, IDatabase database)
    {
        this.productCollectionName = productCollectionName;
        this.database = database;
    }

    public async Task<Product> GetProductAsync(int productId)
    {
        await this.EnsureCollectionExistsAsync();

        await this.EnsureElementExistsAsync(productId);

        OperationResult result = await this.database.GetCollectionElementAsync(this.productCollectionName, productId, out IDictionary<string, string> data);

        ValidateOperationResult(result);

        return new Product
        {
            Id = productId,
            Name = data["name"],
            Category = data["category"],
            UnitPrice = decimal.Parse(data["price"], CultureInfo.InvariantCulture),
            UnitsInStock = int.Parse(data["in-stock"], CultureInfo.InvariantCulture),
            Discontinued = bool.Parse(data["discontinued"]),
        };
    }

    public Task<int> AddProductAsync(Product product)
    {
        ValidateProduct(product);
        return this.AddProductCoreAsync(product);
    }

    public async Task RemoveProductAsync(int productId)
    {
        await this.EnsureCollectionExistsAsync();
        await this.EnsureElementExistsAsync(productId);

        OperationResult result = await this.database.DeleteCollectionElementAsync(this.productCollectionName, productId);

        ValidateOperationResult(result);
    }

    public Task UpdateProductAsync(Product product)
    {
        ValidateProduct(product);
        return this.UpdateProductCoreAsync(product);
    }

    private static void ValidateProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (string.IsNullOrWhiteSpace(product.Name) || string.IsNullOrWhiteSpace(product.Category) || product.UnitPrice < 0 || product.UnitsInStock < 0)
        {
            throw new ArgumentException("Invalid product.", nameof(product));
        }
    }

    private static void ValidateOperationResult(OperationResult result)
    {
        if (result == OperationResult.ConnectionIssue)
        {
            throw new DatabaseConnectionException("Failed to connect to the database.");
        }

        if (result != OperationResult.Success)
        {
            throw new RepositoryException("A repository operation failed.");
        }
    }

    private static IDictionary<string, string> MapProductToData(Product product)
    {
        return new Dictionary<string, string>
        {
            ["name"] = product.Name,
            ["category"] = product.Category,
            ["price"] = product.UnitPrice.ToString(CultureInfo.InvariantCulture),
            ["in-stock"] = product.UnitsInStock.ToString(CultureInfo.InvariantCulture),
            ["discontinued"] = product.Discontinued.ToString(),
        };
    }

    private async Task EnsureCollectionExistsAsync()
    {
        OperationResult result = await this.database.IsCollectionExistAsync(this.productCollectionName, out bool collectionExists);

        ValidateOperationResult(result);

        if (!collectionExists)
        {
            throw new CollectionNotFoundException($"Collection '{this.productCollectionName}' was not found.");
        }
    }

    private async Task EnsureElementExistsAsync(int productId)
    {
        OperationResult result = await this.database.IsCollectionElementExistAsync(this.productCollectionName, productId, out bool collectionElementExists);

        ValidateOperationResult(result);

        if (!collectionElementExists)
        {
            throw new ProductNotFoundException($"Product with ID {productId} was not found.");
        }
    }

    private async Task<int> AddProductCoreAsync(Product product)
    {
        OperationResult result = await this.database.IsCollectionExistAsync(this.productCollectionName, out bool collectionExists);

        ValidateOperationResult(result);

        if (!collectionExists)
        {
            result = await this.database.CreateCollectionAsync(this.productCollectionName);
            ValidateOperationResult(result);
        }

        result = await this.database.GenerateIdAsync(this.productCollectionName, out int id);

        ValidateOperationResult(result);

        IDictionary<string, string> data = MapProductToData(product);

        result = await this.database.InsertCollectionElementAsync(this.productCollectionName, id, data);

        ValidateOperationResult(result);

        return id;
    }

    private async Task UpdateProductCoreAsync(Product product)
    {
        await this.EnsureCollectionExistsAsync();
        await this.EnsureElementExistsAsync(product.Id);

        IDictionary<string, string> data = MapProductToData(product);

        OperationResult result = await this.database.UpdateCollectionElementAsync(this.productCollectionName, product.Id, data);

        ValidateOperationResult(result);
    }
}
