namespace FlowerShopGame.Models
{
    public class CustomerModel
    {
        public BouquetModel Order { get; set; }
        public float Patience { get; set; }
        public float WaitTime { get; set; }
        public int PortraitIndex { get; set; }
    }
}
