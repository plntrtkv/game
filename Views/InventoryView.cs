using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using FlowerShopGame.Models;

namespace FlowerShopGame.Views
{
    public class InventoryView
    {
        private readonly TextRenderer textRenderer = new TextRenderer();

        public void Draw(SpriteBatch spriteBatch, Texture2D pixel, GameDataModel gameData, int screenWidth, int screenHeight)
        {
            const int panelWidth = 200;
            const int panelHeight = 160;
            const int padding = 12;
            var startX = screenWidth - panelWidth - 16;
            var startY = 16;

            spriteBatch.Draw(pixel, new Rectangle(startX, startY, panelWidth, panelHeight), Color.Black * 0.7f);
            spriteBatch.Draw(pixel, new Rectangle(startX + 1, startY + 1, panelWidth - 2, panelHeight - 2), Color.DarkGreen * 0.8f);

            textRenderer.DrawText(spriteBatch, pixel, "УРОЖАЙ", new Vector2(startX + padding, startY + padding), Color.White, 2);

            var flowerCounts = new Dictionary<string, int>();
            foreach (var flower in gameData.HarvestedFlowers)
            {
                if (!flowerCounts.ContainsKey(flower.Type))
                {
                    flowerCounts[flower.Type] = 0;
                }
                flowerCounts[flower.Type]++;
            }

            var yOffset = startY + padding + 20;
            foreach (var kvp in flowerCounts)
            {
                var color = GetFlowerColor(kvp.Key);
                textRenderer.DrawText(spriteBatch, pixel, $"{TranslateFlowerType(kvp.Key)}:", new Vector2(startX + padding, yOffset), Color.White, 2);
                textRenderer.DrawText(spriteBatch, pixel, $"{kvp.Value}", new Vector2(startX + padding + 90, yOffset), color, 2);
                yOffset += 18;
            }

            textRenderer.DrawText(spriteBatch, pixel, $"ИТОГО: {gameData.HarvestedFlowers.Count}", new Vector2(startX + padding, yOffset + 8), Color.Yellow, 2);
        }

        private Color GetFlowerColor(string flowerType)
        {
            return flowerType switch
            {
                "Rose" => Color.Red,
                "Tulip" => Color.Yellow,
                "Lily" => Color.White,
                _ => Color.Gray
            };
        }

        private string TranslateFlowerType(string type)
        {
            return type switch
            {
                "Rose" => "розы",
                "Tulip" => "тюльпаны",
                "Lily" => "лилии",
                "Peony" => "пионы",
                "Gerbera" => "герберы",
                _ => type,
            };
        }
    }
}
