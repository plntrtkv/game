using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using FlowerShopGame.Models;

namespace FlowerShopGame.Views
{
    public class CustomerView
    {
        private readonly TextRenderer textRenderer = new TextRenderer();

        public void Draw(SpriteBatch spriteBatch, List<CustomerModel> customers, List<Texture2D> portraits, Texture2D pixel, int screenWidth, int screenHeight)
        {
            if (customers == null || customers.Count == 0)
            {
                return;
            }

            const int spacing = 24;
            const int portraitSize = 160;
            const int dialogWidth = 420;
            var totalHeight = customers.Count * (portraitSize + spacing) - spacing;
            var startX = (screenWidth - (portraitSize + 24 + dialogWidth)) / 2;
            var startY = (screenHeight - totalHeight) / 2 - 50;

            for (var i = 0; i < customers.Count; i++)
            {
                var customer = customers[i];
                var position = new Vector2(startX, startY + i * (portraitSize + spacing));
                var portraitRect = new Rectangle((int)position.X, (int)position.Y, portraitSize, portraitSize);
                var dialogRect = new Rectangle(portraitRect.Right + 24, portraitRect.Y, dialogWidth, portraitSize);

                if (portraits != null && customer.PortraitIndex >= 0 && customer.PortraitIndex < portraits.Count)
                {
                    spriteBatch.Draw(portraits[customer.PortraitIndex], portraitRect, Color.White);
                }
                else
                {
                    spriteBatch.Draw(pixel, portraitRect, Color.Gray);
                }

                spriteBatch.Draw(pixel, dialogRect, Color.DarkSlateGray * 0.92f);
                spriteBatch.Draw(pixel, new Rectangle(dialogRect.X, dialogRect.Y, dialogRect.Width, 4), Color.White);
                spriteBatch.Draw(pixel, new Rectangle(dialogRect.X, dialogRect.Y, 4, dialogRect.Height), Color.White);
                spriteBatch.Draw(pixel, new Rectangle(dialogRect.Right - 4, dialogRect.Y, 4, dialogRect.Height), Color.White);
                spriteBatch.Draw(pixel, new Rectangle(dialogRect.X, dialogRect.Bottom - 4, dialogRect.Width, 4), Color.White);

                var contentX = dialogRect.X + 18;
                var lineY = dialogRect.Y + 18;
                textRenderer.DrawText(spriteBatch, pixel, "Заказ:", new Vector2(contentX, lineY), Color.White, 2);
                lineY += 30;

                foreach (var line in SplitText(GetOrderDescription(customer.Order), 32))
                {
                    textRenderer.DrawText(spriteBatch, pixel, line, new Vector2(contentX, lineY), Color.LightYellow, 2);
                    lineY += 24;
                }

                textRenderer.DrawText(spriteBatch, pixel, $"Терпение: {Math.Max(0, (int)customer.Patience)}", new Vector2(contentX, dialogRect.Y + 110), Color.LightGreen, 2);
                textRenderer.DrawText(spriteBatch, pixel, "S: Продать", new Vector2(contentX, dialogRect.Y + 138), Color.LightGray, 2);
            }
        }

        private IEnumerable<string> SplitText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
            {
                yield return string.Empty;
                yield break;
            }

            var words = text.Split(' ');
            var currentLine = string.Empty;

            foreach (var word in words)
            {
                if (currentLine.Length + word.Length + 1 > maxLength && currentLine.Length > 0)
                {
                    yield return currentLine.TrimEnd();
                    currentLine = string.Empty;
                }

                currentLine += word + " ";
            }

            if (!string.IsNullOrWhiteSpace(currentLine))
            {
                yield return currentLine.TrimEnd();
            }
        }

        private string GetOrderDescription(BouquetModel order)
        {
            if (order == null || order.Flowers.Count == 0)
            {
                return "Пустой заказ";
            }

            var flowerCounts = new Dictionary<string, int>();
            foreach (var flower in order.Flowers)
            {
                if (!flowerCounts.ContainsKey(flower.Type))
                {
                    flowerCounts[flower.Type] = 0;
                }

                flowerCounts[flower.Type]++;
            }

            var parts = new List<string>();
            foreach (var kvp in flowerCounts)
            {
                var translated = TranslateFlowerType(kvp.Key);
                parts.Add(kvp.Value > 1 ? $"{kvp.Value}x {translated}" : translated);
            }

            return string.Join(", ", parts);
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
