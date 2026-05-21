using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlowerShopGame.Views
{
    public class SceneView
    {
        private readonly TextRenderer textRenderer = new TextRenderer();
        private Texture2D startScreenTexture;
        private Texture2D shopTexture;
        private Texture2D gardenTexture;

        public void LoadContent(Texture2D startScreenBg, Texture2D shopBg, Texture2D gardenBg)
        {
            startScreenTexture = startScreenBg;
            shopTexture = shopBg;
            gardenTexture = gardenBg;
        }

        public void DrawStartScreen(SpriteBatch spriteBatch, Texture2D pixel, int width, int height)
        {
            if (startScreenTexture != null)
            {
                spriteBatch.Draw(startScreenTexture, new Rectangle(0, 0, width, height), Color.White);
            }
            else
            {
                spriteBatch.Draw(pixel, new Rectangle(0, 0, width, height), Color.DarkOliveGreen);
            }

            var title = "FLOWER SHOP";
            var titleScale = 5;
            var titleWidth = title.Length * 6 * titleScale;
            var titlePosition = new Vector2((width - titleWidth) / 2, height / 5f);
            var backgroundRect = new Rectangle((int)titlePosition.X - 20, (int)titlePosition.Y - 20, titleWidth + 40, titleScale * 7 + 40);

            spriteBatch.Draw(pixel, backgroundRect, Color.Black * 0.7f);
            textRenderer.DrawText(spriteBatch, pixel, title, titlePosition, Color.White, titleScale);

            var prompt = "НАЖМИТЕ ENTER";
            var promptScale = 2;
            var promptWidth = prompt.Length * 6 * promptScale;
            var promptPosition = new Vector2((width - promptWidth) / 2, titlePosition.Y + titleScale * 7 + 32);
            textRenderer.DrawText(spriteBatch, pixel, prompt, promptPosition, Color.Black, promptScale);
        }

        public void DrawBouquetRoom(SpriteBatch spriteBatch, Texture2D pixel, int width, int height)
        {
            if (shopTexture != null)
            {
                spriteBatch.Draw(shopTexture, new Rectangle(0, 0, width, height), Color.White);
            }
            else
            {
                spriteBatch.Draw(pixel, new Rectangle(0, 0, width, height), Color.SlateGray);
                var floor = new Rectangle(0, height / 3, width, height * 2 / 3);
                spriteBatch.Draw(pixel, floor, Color.DarkSlateGray);

                var door = new Rectangle(width - 220, height / 3 + 40, 180, 260);
                spriteBatch.Draw(pixel, door, Color.SaddleBrown);
                spriteBatch.Draw(pixel, new Rectangle(door.X + 12, door.Y + 12, 16, 16), Color.Gold);
            }
        }

        public void DrawGarden(SpriteBatch spriteBatch, Texture2D pixel, int width, int height)
        {
            if (gardenTexture != null)
            {
                spriteBatch.Draw(gardenTexture, new Rectangle(0, 0, width, height), Color.White);
            }
            else
            {
                spriteBatch.Draw(pixel, new Rectangle(0, 0, width, height), Color.ForestGreen);
                var soil = new Rectangle(0, height / 3, width, height * 2 / 3);
                spriteBatch.Draw(pixel, soil, Color.SaddleBrown);

                var door = new Rectangle(40, height / 3 + 40, 180, 260);
                spriteBatch.Draw(pixel, door, Color.Brown);
                spriteBatch.Draw(pixel, new Rectangle(door.X + 12, door.Y + 12, 16, 16), Color.Yellow);
            }
        }
    }
}
