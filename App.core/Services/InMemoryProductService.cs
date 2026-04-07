using App.core.Contracts;
using App.core.Models;
using App.core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace App.core.Services
{
    public class InMemoryProductService : IProductService
    {
        private List<Product> _products;

        public InMemoryProductService()
        {
            _products = new List<Product>();
            GenerateFakeProducts();
        }

        public Product Add(Product product)
        {
            product.Id = GenerateId();
            _products.Add(product);
            return product;
        }

        public bool Update(Product product)
        {
            var existing = _products.FirstOrDefault(x => x.Id == product.Id);
            if (existing == null) return false;

            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.Status = product.Status;

            return true;
        }

        public bool Delete(string id)
        {
            var p = _products.FirstOrDefault(x => x.Id == id);
            if (p == null) return false;

            _products.Remove(p);
            return true;
        }

        public Product GetById(string id)
        {
            return _products.FirstOrDefault(x => x.Id == id);
        }

        public List<Product> GetAll()
        {
            return _products.OrderBy(p => p.Name).ToList();
        }

        public List<Product> Search(string text, ProductCategoryEnum? category, ProductStatusEnum? status)
        {
            var query = _products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(text))
                query = query.Where(x => x.Name.Contains(text));

            if (category != null)
                query = query.Where(x => x.Category == category);

            if (status != null)
                query = query.Where(x => x.Status == status);

            return query.ToList();
        }

        public void GenerateFakeProducts()
        {
            _products.Clear();

            _products.Add(new Product
            {
                Id = GenerateId(),
                Name = "Laptop",
                Category = ProductCategoryEnum.Electronics,
                Price = 150000,
                Stock = 10,
                Status = ProductStatusEnum.Active
            });

            _products.Add(new Product
            {
                Id = GenerateId(),
                Name = "USB-C Cable",
                Category = ProductCategoryEnum.Electronics,
                Price = 1200,
                Stock = 10,
                Status = ProductStatusEnum.Active
            });
        }

        private string GenerateId()
        {
            return "P-" + Guid.NewGuid().ToString("N").Substring(0, 6);
        }
    }
}