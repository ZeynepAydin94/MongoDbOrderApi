using MongoDbOrderApi.Models;
using MongoDbOrderApi.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MongoDbOrderApi.Services;

public class OrderService
{
    private readonly IMongoCollection<Order> _ordersCollection;

    public OrderService(IOptions<MongoDbSettings> mongoDbSettings)
    {
        var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

        _ordersCollection = mongoDatabase.GetCollection<Order>(
            mongoDbSettings.Value.OrdersCollectionName);
    }

    public async Task<List<Order>> GetAllAsync()
    {
        return await _ordersCollection.Find(_ => true).ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(string id)
    {
        return await _ordersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task CreateAsync(Order order)
    {
        order.TotalPrice = order.Items.Sum(x => x.Quantity * x.UnitPrice);
        order.CreatedAt = DateTime.UtcNow;

        await _ordersCollection.InsertOneAsync(order);
    }

    public async Task UpdateAsync(string id, Order updatedOrder)
    {
        updatedOrder.Id = id;
        updatedOrder.TotalPrice = updatedOrder.Items.Sum(x => x.Quantity * x.UnitPrice);

        await _ordersCollection.ReplaceOneAsync(x => x.Id == id, updatedOrder);
    }

    public async Task DeleteAsync(string id)
    {
        await _ordersCollection.DeleteOneAsync(x => x.Id == id);
    }
}