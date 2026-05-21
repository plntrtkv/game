using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FlowerShopGame.Models;
using System;
using System.Collections.Generic;

namespace FlowerShopGame.Views
{
    public class UIManager
    {
        private readonly TextRenderer textRenderer = new TextRenderer();

        public void Draw(SpriteBatch spriteBatch, Texture2D pixel, string selectedSeed, int selectedIndex, GameDataModel gameData, BouquetModel bouquet, List<CustomerModel> customers, int bedCost, bool canBuyBed, int seedCost, bool canBuySeed)
        {
            var panel = new Rectangle(16, 16, 360, 280);
            spriteBatch.Draw(pixel, panel, Color.Black * 0.65f);

            var seedCount = 0;
            foreach (var count in gameData.SeedInventory.Values)
            {
                seedCount += count;
            }

            DrawStat(spriteBatch, pixel, "ДЕНЬГИ", new Vector2(26, 26), Color.Green, Math.Min(gameData.Money, 230));
            DrawStat(spriteBatch, pixel, "СЕМЕНА", new Vector2(26, 62), Color.Gold, 20 + seedCount * 10);
            DrawStat(spriteBatch, pixel, "БУКЕТ", new Vector2(26, 98), Color.CornflowerBlue, 20 + bouquet.Flowers.Count * 30);
            DrawStat(spriteBatch, pixel, "КЛИЕНТЫ", new Vector2(26, 134), Color.Orange, 20 + customers.Count * 45);

            var translatedSeed = TranslateFlowerType(selectedSeed);
            textRenderer.DrawText(spriteBatch, pixel, $"СЕМЕНА: {translatedSeed}", new Vector2(26, 168), Color.White, 2);
            textRenderer.DrawText(spriteBatch, pixel, $"ГРЯДКА {selectedIndex + 1}", new Vector2(26, 188), Color.White, 2);

            var bedLabelColor = canBuyBed ? Color.LightGreen : Color.IndianRed;
            textRenderer.DrawText(spriteBatch, pixel, $"N: Купить грядку ({bedCost})", new Vector2(26, 214), bedLabelColor, 2);

            var seedLabelColor = canBuySeed ? Color.LightGreen : Color.IndianRed;
            textRenderer.DrawText(spriteBatch, pixel, $"K: Купить {translatedSeed} ({seedCost})", new Vector2(26, 238), seedLabelColor, 2);
        }

        private void DrawStat(SpriteBatch spriteBatch, Texture2D pixel, string label, Vector2 labelPosition, Color barColor, int barWidth)
        {
            textRenderer.DrawText(spriteBatch, pixel, label, labelPosition, Color.White, 2);
            var barY = labelPosition.Y + 16;
            spriteBatch.Draw(pixel, new Rectangle((int)labelPosition.X, (int)barY, 240, 12), Color.DarkGray);
            spriteBatch.Draw(pixel, new Rectangle((int)labelPosition.X, (int)barY, Math.Min(barWidth, 240), 12), barColor);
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
