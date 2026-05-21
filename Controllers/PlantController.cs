using System.Collections.Generic;
using FlowerShopGame.Models;

namespace FlowerShopGame.Controllers
{
    public class PlantController
    {
        public bool PlantSeed(PlantBedModel bed, string flowerType, GameDataModel gameData)
        {
            if (bed == null || bed.Flower != null)
            {
                return false;
            }

            if (!gameData.SeedInventory.TryGetValue(flowerType, out var count) || count <= 0)
            {
                return false;
            }

            bed.Flower = new FlowerModel
            {
                Type = flowerType,
                GrowthStage = 0,
                GrowthProgress = 0f,
            };

            gameData.SeedInventory[flowerType] = count - 1;
            return true;
        }

        public FlowerModel HarvestPlant(PlantBedModel bed)
        {
            if (bed == null || bed.Flower == null || bed.Flower.GrowthStage < 3)
            {
                return null;
            }

            var harvest = bed.Flower;
            bed.Flower = null;
            return harvest;
        }
    }
}
