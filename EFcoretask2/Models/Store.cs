namespace P02_SalesDatabase.Models
{
    public class Store
    {
        public int StoreId { get; set; }
        public string Name { get; set; } = null!;
        public List<Sale> Sales { get; set; } = new List<Sale>();
    }
}
