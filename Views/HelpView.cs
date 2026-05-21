using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace FlowerShopGame.Views
{
    public class HelpView
    {
        private readonly TextRenderer textRenderer = new TextRenderer();
        private readonly List<string> helpLines = new List<string>
        {
            "X: Открыть/закрыть помощь",
            "Enter: Начать игру",
            "G: В сад",
            "R: Обратно в магазин",
            "D1-D5: Выбрать тип семян",
            "P: Посадить выбранные семена",
            "H: Собрать цветы",
            "K: Купить семена",
            "N: Купить новую грядку",
            "Left/Right: Переключить грядку",
            "B: Выбрать цветок для букета",
            "S: Продать заказ",
            "Esc: Выйти из игры"
        };

        public void Draw(SpriteBatch spriteBatch, Texture2D pixel, int screenWidth, int screenHeight)
        {
            var panel = new Rectangle(80, 80, screenWidth - 160, screenHeight - 160);
            spriteBatch.Draw(pixel, panel, Color.Black * 0.88f);
            spriteBatch.Draw(pixel, new Rectangle(panel.X + 4, panel.Y + 4, panel.Width - 8, panel.Height - 8), Color.DarkSlateGray * 0.95f);

            var titlePosition = new Vector2(panel.X + 32, panel.Y + 32);
            textRenderer.DrawText(spriteBatch, pixel, "Помощь", titlePosition, Color.White, 3);

            var lineY = titlePosition.Y + 40;
            foreach (var line in helpLines)
            {
                textRenderer.DrawText(spriteBatch, pixel, line, new Vector2(panel.X + 32, lineY), Color.LightYellow, 2);
                lineY += 26;
            }

            textRenderer.DrawText(spriteBatch, pixel, "Нажмите X, чтобы закрыть", new Vector2(panel.X + 32, panel.Y + panel.Height - 56), Color.LightGray, 2);
        }
    }
}
