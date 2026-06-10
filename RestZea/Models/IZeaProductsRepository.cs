namespace RestZea.Models
{
    public interface IZeaProductsRepository
    {

        IEnumerable<ZeaProduct> GetAll();
        ZeaProduct? GetById(int id);
        ZeaProduct Add(ZeaProduct zeaProduct);
        ZeaProduct? Update(int id, ZeaProduct productData);
        ZeaProduct? Delete(int id);
    }
}
