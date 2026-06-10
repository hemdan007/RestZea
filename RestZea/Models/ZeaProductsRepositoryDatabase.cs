using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestZea.Models
{
    public class ZeaProductsRepositoryDatabase : IZeaProductsRepository
    {
        private readonly ZeaDbContext _context;
        public ZeaProductsRepositoryDatabase(ZeaDbContext context)
        {
            _context = context;
        }
        public IEnumerable<ZeaProduct> GetAll()
        {
            return _context.Products.ToList();
        }
        public ZeaProduct? GetById(int id)
        {
            return _context.Products.Find(id);
        }
        public ZeaProduct Add(ZeaProduct product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));
            _context.Products.Add(product);
            _context.SaveChanges();
            return product;
        }
        public ZeaProduct? Update(int id, ZeaProduct updatedProduct)
        {
            var existingProduct = GetById(id);
            if (existingProduct != null)
            {
                existingProduct.Name = updatedProduct.Name;
                existingProduct.ProductType = updatedProduct.ProductType;
                existingProduct.Condition = updatedProduct.Condition;
                existingProduct.Price = updatedProduct.Price;
                _context.SaveChanges();
                return existingProduct;
            }
            return null;
        }
        public ZeaProduct? Delete(int id)
        {
            var productToDelete = GetById(id);
            if (productToDelete != null)
            {
                _context.Products.Remove(productToDelete);
                _context.SaveChanges();
                return productToDelete;
            }
            return null;
        }
    }
}
