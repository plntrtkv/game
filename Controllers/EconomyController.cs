using System;
using System.Collections.Generic;
using FlowerShopGame.Models;

namespace FlowerShopGame.Controllers
{
    public class EconomyController
    {
        public int CalculatePrice(BouquetModel bouquet)
        {
            return bouquet == null ? 0 : bouquet.Flowers.Count * 15;
        }

        public int CalculateTip(CustomerModel customer)
        {
            if (customer == null)
            {
                return 0;
            }

            return (int)Math.Ceiling(customer.Patience / 2f);
        }

        public int ProcessSale(GameDataModel gameData, BouquetModel customerOrder, CustomerModel customer)
        {
            if (gameData == null || customerOrder == null || customer == null)
            {
                return 0;
            }

            if (!HasRequiredFlowers(gameData.HarvestedFlowers, customerOrder))
            {
                return 0;
            }

            var price = CalculatePrice(customerOrder);
            var tip = CalculateTip(customer);
            var total = price + tip;

            RemoveRequiredFlowers(gameData.HarvestedFlowers, customerOrder);
            gameData.Money += total;
            return total;
        }

        private bool HasRequiredFlowers(List<FlowerModel> inventory, BouquetModel requestedBouquet)
        {
            if (inventory == null || requestedBouquet == null)
            {
                return false;
            }

            var inventoryCounts = GetFlowerCounts(inventory);
            var requestedCounts = GetFlowerCounts(requestedBouquet.Flowers);

            foreach (var kvp in requestedCounts)
            {
                if (!inventoryCounts.TryGetValue(kvp.Key, out var inventoryCount) || inventoryCount < kvp.Value)
                {
                    return false;
                }
            }

            return true;
        }

        private void RemoveRequiredFlowers(List<FlowerModel> inventory, BouquetModel requestedBouquet)
        {
            if (inventory == null || requestedBouquet == null)
            {
                return;
            }

            var requiredCounts = GetFlowerCounts(requestedBouquet.Flowers);
            foreach (var kvp in requiredCounts)
            {
                var type = kvp.Key;
                var countToRemove = kvp.Value;

                for (var i = inventory.Count - 1; i >= 0 && countToRemove > 0; i--)
                {
                    if (inventory[i].Type == type)
                    {
                        inventory.RemoveAt(i);
                        countToRemove--;
                    }
                }
            }
        }

        private static Dictionary<string, int> GetFlowerCounts(List<FlowerModel> flowers)
        {
            var counts = new Dictionary<string, int>();
            foreach (var flower in flowers)
            {
                if (!counts.ContainsKey(flower.Type))
                {
                    counts[flower.Type] = 0;
                }

                counts[flower.Type]++;
            }

            return counts;
        }
    }
}
