namespace RestZea.Models
{
    public class ZeaProductsRepository : IZeaProductsRepository
    {
        private readonly List<ZeaProduct> products = new List<ZeaProduct>();
        private int nextId = 1;

        public ZeaProductsRepository(bool includeData = false)
        {
            if (includeData)
            {
                Add(new ZeaProduct { Name = "Skrivebord", ProductType = "Møbel", Condition = 3, Price = 150 });
                Add(new ZeaProduct { Name = "Kontorstol", ProductType = "Møbel", Condition = 4, Price = 125 });
                Add(new ZeaProduct { Name = "Reol", ProductType = "Møbel", Condition = 2, Price = 75 });
                Add(new ZeaProduct { Name = "Laptop", ProductType = "PC", Condition = 4, Price = 500 });
                Add(new ZeaProduct { Name = "IPhone 14", ProductType = "Telefon", Condition = 2, Price = 100 });
            }
        }

        public IEnumerable<ZeaProduct> GetAll()
        {
            return products;
        }

        public ZeaProduct? GetById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }

        public ZeaProduct Add(ZeaProduct zeaProduct)
        {
            if (zeaProduct is null)
            {
                throw new ArgumentNullException(nameof(zeaProduct));
            }

            zeaProduct.Id = nextId++;
            products.Add(zeaProduct);
            return zeaProduct;
        }

        public ZeaProduct? Delete(int id)
        {
            ZeaProduct? product = GetById(id);

            if (product != null)
            {
                products.Remove(product);
                return product;
            }
            return null;
        }

        public ZeaProduct? Update(int id, ZeaProduct updatedProduct)
        {
            var product = GetById(id);

            if (product != null)
            {
                product.Name = updatedProduct.Name;
                product.ProductType = updatedProduct.ProductType;
                product.Condition = updatedProduct.Condition;
                product.Price = updatedProduct.Price;
                return product;
            }
            return null;
        }
    }
}