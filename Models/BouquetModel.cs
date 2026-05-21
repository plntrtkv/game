using System.Collections.Generic;

namespace FlowerShopGame.Models
{
    public class BouquetModel
    {
        public List<FlowerModel> Flowers { get; } = new List<FlowerModel>();

        public int Count => Flowers.Count;
    }
}
