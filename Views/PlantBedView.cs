using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FlowerShopGame.Models;
using System.Collections.Generic;

namespace FlowerShopGame.Views
{
    public class PlantBedView
    {
        public void Draw(SpriteBatch spriteBatch, List<PlantBedModel> beds, List<Texture2D> flowerIcons, Texture2D pixel, Texture2D bedTexture, Texture2D arrowTexture, Vector2 startPosition, int selectedIndex)
        {
            const int bedWidth = 96;
            const int bedHeight = 96;
            const int spacing = 32;
            const int columns = 4;

            for (var i = 0; i < beds.Count; i++)
            {
                var column = i % columns;
                var row = i / columns;
                var position = new Vector2(startPosition.X + column * (bedWidth + spacing), startPosition.Y + row * (bedHeight + spacing));
                var backgroundColor = i == selectedIndex ? Color.SaddleBrown : Color.Brown;
                var borderColor = i == selectedIndex ? Color.Gold : Color.Black;

                if (bedTexture != null)
                {
                    spriteBatch.Draw(bedTexture, new Rectangle((int)position.X, (int)position.Y, bedWidth, bedHeight), Color.White);
                }
                else
                {
                    spriteBatch.Draw(pixel, new Rectangle((int)position.X - 4, (int)position.Y - 4, bedWidth + 8, bedHeight + 8), borderColor);
                    spriteBatch.Draw(pixel, new Rectangle((int)position.X, (int)position.Y, bedWidth, bedHeight), backgroundColor);
                }

                if (beds[i]?.Flower != null)
                {
                    var flower = beds[i].Flower;
                    var flowerIndex = flower.Type switch
                    {
                        "Rose" => 0,
                        "Tulip" => 1,
                        "Lily" => 2,
                        "Peony" => 3,
                        "Gerbera" => 4,
                        _ => -1,
                    };

                    if (flowerIcons != null && flowerIndex >= 0 && flowerIndex < flowerIcons.Count)
                    {
                        var iconColor = flower.GrowthStage switch
                        {
                            0 => Color.White * 0.7f,
                            1 => Color.White * 0.85f,
                            2 => Color.White,
                            _ => Color.White,
                        };
                        spriteBatch.Draw(flowerIcons[flowerIndex], new Rectangle((int)(position.X + 8), (int)(position.Y + 8), 48, 48), iconColor);
                    }
                    else
                    {
                        var flowerColor = flower.GrowthStage switch
                        {
                            0 => Color.LightGreen,
                            1 => Color.GreenYellow,
                            2 => Color.Gold,
                            _ => Color.Red,
                        };
                        spriteBatch.Draw(pixel, new Rectangle((int)(position.X + 8), (int)(position.Y + 8), 48, 48), flowerColor);
                    }
                }

                if (i == selectedIndex)
                {
                    DrawSelectionArrow(spriteBatch, pixel, arrowTexture, position, bedWidth);
                }
            }
        }

        private void DrawSelectionArrow(SpriteBatch spriteBatch, Texture2D pixel, Texture2D arrowTexture, Vector2 bedPosition, int bedWidth)
        {
            var arrowWidth = 32;
            var arrowHeight = 32;
            var arrowX = (int)(bedPosition.X + (bedWidth - arrowWidth) / 2f);
            var arrowY = (int)(bedPosition.Y - arrowHeight - 12);

            if (arrowTexture != null)
            {
                spriteBatch.Draw(arrowTexture, new Rectangle(arrowX, arrowY, arrowWidth, arrowHeight), Color.White);
                return;
            }

            for (var row = 0; row < 8; row++)
            {
                var x = arrowX + row;
                var width = arrowWidth - row * 4;
                spriteBatch.Draw(pixel, new Rectangle(x, arrowY + row * 3, width, 2), Color.Yellow);
            }

            spriteBatch.Draw(pixel, new Rectangle(arrowX + arrowWidth / 2 - 3, arrowY + arrowHeight - 10, 6, 10), Color.Yellow);
        }
    }
}
