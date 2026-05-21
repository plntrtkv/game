using System.Collections.Generic;

namespace FlowerShopGame.Models
{
    public class GameDataModel
    {
        public int Money { get; set; }
        public Dictionary<string, int> SeedInventory { get; } = new Dictionary<string, int>();
        public List<FlowerModel> HarvestedFlowers { get; } = new List<FlowerModel>();
    }
}
