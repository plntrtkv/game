using System.Collections.Generic;
using FlowerShopGame.Models;

namespace FlowerShopGame.Controllers
{
    public class GrowthController
    {
        private const float SecondsPerStage = 4f;

        public void UpdateGrowth(IEnumerable<PlantBedModel> beds, float elapsedSeconds)
        {
            foreach (var bed in beds)
            {
                if (bed?.Flower == null)
                {
                    continue;
                }

                var flower = bed.Flower;
                flower.GrowthProgress += elapsedSeconds;

                while (flower.GrowthProgress >= SecondsPerStage && flower.GrowthStage < 3)
                {
                    flower.GrowthProgress -= SecondsPerStage;
                    flower.GrowthStage++;
                }
            }
        }
    }
}
