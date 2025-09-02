using System.Linq;
using ECommerce.Core.Models;
using ECommerce.Core.Repositories;
using Xunit;

public class ProductRepositoryTests
{
    [Fact]
    public void Add_ValidProduct_ReturnsTrue()
    {
        var repo = new ProductRepository();
        var p = new Product { Id = 1, Name = "Caneta", Price = 1.5m, Stock = 10, Category = "Papelaria" };
        Assert.True(repo.Add(p));
        Assert.Single(repo.GetAll());
    }

    [Fact]
    public void Add_DuplicateId_ReturnsFalse()
    {
        var repo = new ProductRepository();
       var p1 = new Product { Id = 1, Name = "Caneta", Price = 1m, Stock = 1, Category = "C" };
       var p2 = new Product { Id = 1, Name = "Lápis", Price = 2m, Stock = 2, Category = "C" };
        Assert.True(repo.Add(p1));
        Assert.False(repo.Add(p2));
    }

    [Fact]
    public void Update_NonExistent_ReturnsFalse()
    {
        var repo = new ProductRepository();
        var p = new Product { Id = 1, Name = "X", Price = 1m, Stock = 1, Category = "C" };
        Assert.False(repo.Update(p));
    }

    [Fact]
    public void Update_InvalidValues_ReturnsFalse()
    {
        var repo = new ProductRepository();
        var p = new Product { Id = 1, Name = "Valido", Price = 1m, Stock = 1, Category = "C" };
        repo.Add(p);
        var invalid = new Product { Id = 1, Name = "", Price = -1m, Stock = -5, Category = "C" };
        Assert.False(repo.Update(invalid));
    }

    [Fact]
    public void Update_StockZeroWhileActive_ReturnsFalse()
    {
        var repo = new ProductRepository();
        var p = new Product { Id = 1, Name = "Prod", Price = 1m, Stock = 5, Category = "C", IsActive = true };
        repo.Add(p);
        var updated = new Product { Id = 1, Name = "Prod", Price = 1m, Stock = 0, Category = "C", IsActive = true };
        Assert.False(repo.Update(updated));
    }

    [Fact]
    public void GetByCategory_ReturnsMatching()
    {
        var repo = new ProductRepository();
        repo.Add(new Product { Id = 1, Name = "ProdX", Price = 1m, Stock = 1, Category = "X" });
        repo.Add(new Product { Id = 2, Name = "ProdB", Price = 1m, Stock = 1, Category = "Y" });
        repo.Add(new Product { Id = 3, Name = "ProdC", Price = 1m, Stock = 1, Category = "X" });
        var cat = repo.GetByCategory("X").ToList();
        Assert.Equal(2, cat.Count);
    }

    [Fact]
    public void Delete_ReturnsTrueIfRemoved()
    {
        var repo = new ProductRepository();
        repo.Add(new Product { Id = 1, Name = "A", Price = 1m, Stock = 1, Category = "X" });
        Assert.True(repo.Delete(1));
        Assert.False(repo.Delete(1));
    }
}