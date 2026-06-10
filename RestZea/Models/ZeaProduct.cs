namespace RestZea.Models
{
    public class ZeaProduct
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? ProductType { get; set; }

        public int Condition { get; set; }

        public int Price { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, ProductType: {ProductType}, Condition: {Condition}, Price: {Price}";
        }
    }
}
