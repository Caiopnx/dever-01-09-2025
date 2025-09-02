using System;
using ECommerce.Core.Models;
using ECommerce.Core.Repositories;

class Program
{
    static void Main()
    {
        var repo = new ProductRepository();

        var p1 = new Product { Id = 1, Name = "Caneta", Price = 1.99m, Stock = 100, Category = "Papelaria" };
        Console.WriteLine($"Add p1: {repo.Add(p1)}"); // true

        var p2 = new Product { Id = 1, Name = "Lapiseira", Price = 5.00m, Stock = 50, Category = "Papelaria" };
        Console.WriteLine($"Add duplicate id: {repo.Add(p2)}"); // false

        // Listagem
        Console.WriteLine("Produtos:");
        foreach (var p in repo.GetAll())
            Console.WriteLine($"{p.Id} - {p.Name} - {p.Price} - {p.Stock} - {p.Category}");

        // Buscar por categoria
        Console.WriteLine("Papelaria:");
        foreach (var p in repo.GetByCategory("Papelaria"))
            Console.WriteLine($"  {p.Name}");

        // Tentar atualizar para stock 0 enquanto ativo (deve falhar)
        var update = new Product { Id = 1, Name = "Caneta Azul", Price = 1.99m, Stock = 0, Category = "Papelaria", IsActive = true };
        Console.WriteLine($"Update to stock 0 while active: {repo.Update(update)}"); // false

        // Deletar
        Console.WriteLine($"Delete id 1: {repo.Delete(1)}"); // true
    }
}