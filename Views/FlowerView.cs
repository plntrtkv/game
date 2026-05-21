using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FlowerShopGame.Models;
using System.Collections.Generic;

namespace FlowerShopGame.Views
{
    public class FlowerView
    {
        private static readonly Dictionary<string, int> FlowerIndex = new Dictionary<string, int>
        {
            ["Rose"] = 0,
            ["Tulip"] = 1,
            ["Lily"] = 2,
            ["Peony"] = 3,
            ["Gerbera"] = 4,
        };

        public void Draw(SpriteBatch spriteBatch, PlantBedModel bed, Texture2D pixel, Vector2 position, List<Texture2D> flowerIcons)
        {
            if (bed?.Flower == null)
            {
                return;
            }

            var iconRect = new Rectangle((int)position.X, (int)position.Y, 48, 48);
            if (flowerIcons != null && FlowerIndex.TryGetValue(bed.Flower.Type, out var index) && index >= 0 && index < flowerIcons.Count)
            {
                spriteBatch.Draw(flowerIcons[index], iconRect, Color.White);
            }
            else
            {
                var color = bed.Flower.GrowthStage switch
                {
                    0 => Color.LightGreen,
                    1 => Color.GreenYellow,
                    2 => Color.Gold,
                    _ => Color.Red,
                };
                spriteBatch.Draw(pixel, iconRect, color);
            }
        }
    }
}
