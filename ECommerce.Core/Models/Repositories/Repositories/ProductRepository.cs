using System;
using System.Collections.Generic;
using System.Linq;
using ECommerce.Core.Models;

namespace ECommerce.Core.Repositories
{
    public class ProductRepository : IRepository<Product>
    {
        private readonly List<Product> _products = new();

        public bool Add(Product product)
        {
            if (product == null) return false;
            // não permitir Id duplicado
            if (_products.Any(p => p.Id == product.Id)) return false;
            if (!IsValid(product)) return false;

            _products.Add(Clone(product));
            return true;
        }

        public bool Update(Product product)
        {
            if (product == null) return false;

            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            // Só pode atualizar se já existir
            if (existing == null) return false;
            // Não permitir valores inválidos (nome vazio, preço < 0, etc.)
            if (!IsValid(product)) return false;
            // Regra extra: não permitir atualizar para Stock = 0 se ainda está ativo no catálogo
            if (product.Stock == 0 && existing.IsActive) return false;

            // Aplica atualização
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.Category = product.Category;
            existing.IsActive = product.IsActive;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _products.FirstOrDefault(p => p.Id == id);
            if (existing == null) return false;
            _products.Remove(existing);
            return true;
        }

        public IEnumerable<Product> GetAll()
        {
            // Retornar todos os produtos ordenados por nome
            return _products
                .OrderBy(p => p.Name)
                .Select(Clone)
                .ToList();
        }

        public Product? GetById(int id)
        {
            var p = _products.FirstOrDefault(x => x.Id == id);
            return p == null ? null : Clone(p);
        }

        // Parte 3: GetByCategory
        public IEnumerable<Product> GetByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return Enumerable.Empty<Product>();

            return _products
                .Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Name)
                .Select(Clone)
                .ToList();
        }

        // validações de negócio (nome 3..100, price >= 0, stock >= 0)
        private bool IsValid(Product p)
        {
            if (p == null) return false;
            if (string.IsNullOrWhiteSpace(p.Name)) return false;
            if (p.Name.Length < 3 || p.Name.Length > 100) return false;
            if (p.Price < 0) return false;
            if (p.Stock < 0) return false;
            return true;
        }

        // retorna cópia para evitar exposição direta da lista interna
        private Product Clone(Product p) =>
            new Product
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                Category = p.Category,
                IsActive = p.IsActive
            };
    }
}