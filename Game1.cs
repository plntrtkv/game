using FlowerShopGame.Controllers;
using FlowerShopGame.Views;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.IO;
using System;

namespace FlowerShopGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private Texture2D whitePixel;
        private KeyboardState previousKeyboardState;
        private GameController gameController;
        private PlantBedView plantBedView;
        private CustomerView customerView;
        private UIManager uiManager;
        private SceneView sceneView;
        private HelpView helpView;
        private InventoryView inventoryView;
        private List<Texture2D> customerPortraits;
        private List<Texture2D> flowerIcons;
        private Texture2D startScreenBackground;
        private Texture2D shopBackground;
        private Texture2D gardenBackground;
        private Texture2D bedTexture;
        private Texture2D arrowTexture;
        private Texture2D switchTexture;
        private SoundEffect backgroundMusic;
        private SoundEffectInstance backgroundMusicInstance;
        private SoundEffect doorbellSound;
        private MouseState previousMouseState;
        private bool isMusicEnabled = true;
        private Rectangle musicButtonRect;
        private readonly TextRenderer textRenderer = new TextRenderer();

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.IsFullScreen = true;
            graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            graphics.ApplyChanges();

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            gameController = new GameController();
            gameController.Initialize();
            plantBedView = new PlantBedView();
            customerView = new CustomerView();
            uiManager = new UIManager();
            sceneView = new SceneView();
            helpView = new HelpView();
            inventoryView = new InventoryView();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            whitePixel = new Texture2D(GraphicsDevice, 1, 1);
            whitePixel.SetData(new[] { Color.White });

            customerPortraits = new List<Texture2D>();
            var clientDir = Path.Combine(Content.RootDirectory, "Clients");
            if (Directory.Exists(clientDir))
            {
                var clientFiles = new List<string>(Directory.GetFiles(clientDir, "client*.png"));
                clientFiles.Sort((a, b) =>
                {
                    int GetClientIndex(string path)
                    {
                        var fileName = Path.GetFileNameWithoutExtension(path);
                        if (fileName.StartsWith("client") && int.TryParse(fileName.Substring(6), out var index))
                        {
                            return index;
                        }
                        return int.MaxValue;
                    }

                    return GetClientIndex(a).CompareTo(GetClientIndex(b));
                });

                foreach (var imagePath in clientFiles)
                {
                    if (File.Exists(imagePath))
                    {
                        using var stream = File.OpenRead(imagePath);
                        customerPortraits.Add(Texture2D.FromStream(GraphicsDevice, stream));
                    }
                }
            }

            if (customerPortraits.Count == 0)
            {
                var fallback = new Texture2D(GraphicsDevice, 80, 80);
                var pixelData = new Color[80 * 80];
                for (var j = 0; j < pixelData.Length; j++) pixelData[j] = Color.Magenta;
                fallback.SetData(pixelData);
                customerPortraits.Add(fallback);
            }

            gameController.SetCustomerPortraitCount(customerPortraits.Count);

            flowerIcons = new List<Texture2D>();
            for (var i = 1; i <= 5; i++)
            {
                var flowerPath = Path.Combine(Content.RootDirectory, "Flowers", $"flower{i}.png");
                if (File.Exists(flowerPath))
                {
                    using var stream = File.OpenRead(flowerPath);
                    flowerIcons.Add(Texture2D.FromStream(GraphicsDevice, stream));
                }
                else
                {
                    var fallback = new Texture2D(GraphicsDevice, 48, 48);
                    var pixelData = new Color[48 * 48];
                    for (var j = 0; j < pixelData.Length; j++) pixelData[j] = Color.Magenta;
                    fallback.SetData(pixelData);
                    flowerIcons.Add(fallback);
                }
            }

            startScreenBackground = LoadTexture(GraphicsDevice, Path.Combine(Content.RootDirectory, "Backgrounds", "start.png"));
            shopBackground = LoadTexture(GraphicsDevice, Path.Combine(Content.RootDirectory, "Backgrounds", "shop.png"));
            gardenBackground = LoadTexture(GraphicsDevice, Path.Combine(Content.RootDirectory, "Backgrounds", "garden.png"));
            bedTexture = LoadTexture(GraphicsDevice, Path.Combine(Content.RootDirectory, "Backgrounds", "bed.png"));
            arrowTexture = LoadTexture(GraphicsDevice, Path.Combine(Content.RootDirectory, "Backgrounds", "arrow.png"));
            switchTexture = LoadTexture(GraphicsDevice, Path.Combine(Content.RootDirectory, "Backgrounds", "switch.png"));

            if (startScreenBackground == null && shopBackground != null)
            {
                startScreenBackground = shopBackground;
            }

            sceneView.LoadContent(startScreenBackground, shopBackground, gardenBackground);
            LoadBackgroundMusic();
            LoadDoorbellSound();
            gameController.SetCustomerArrivedCallback(PlayDoorbell);
        }

        private void LoadBackgroundMusic()
        {
            var musicPath = Path.Combine(AppContext.BaseDirectory, "Content", "Audio", "background.wav");
            if (!File.Exists(musicPath))
            {
                return;
            }

            try
            {
                using var stream = File.OpenRead(musicPath);
                backgroundMusic = SoundEffect.FromStream(stream);
                backgroundMusicInstance = backgroundMusic.CreateInstance();
                backgroundMusicInstance.IsLooped = true;
                backgroundMusicInstance.Volume = 0.3f;
                if (isMusicEnabled)
                {
                    backgroundMusicInstance.Play();
                }
            }
            catch
            {
                // Audio load failed, continue without sound.
            }
        }

        private void LoadDoorbellSound()
        {
            var doorbellPath = Path.Combine(AppContext.BaseDirectory, "Content", "Audio", "doorbell.wav");
            if (!File.Exists(doorbellPath))
            {
                return;
            }

            try
            {
                using var stream = File.OpenRead(doorbellPath);
                doorbellSound = SoundEffect.FromStream(stream);
            }
            catch
            {
                // Doorbell sound could not be loaded.
            }
        }

        private void PlayDoorbell()
        {
            doorbellSound?.Play(0.35f, 0f, 0f);
        }

        private void ToggleMusic()
        {
            if (backgroundMusicInstance == null)
            {
                return;
            }

            isMusicEnabled = !isMusicEnabled;

            if (isMusicEnabled)
            {
                if (backgroundMusicInstance.State != SoundState.Playing)
                {
                    backgroundMusicInstance.Play();
                }
            }
            else
            {
                if (backgroundMusicInstance.State == SoundState.Playing)
                {
                    backgroundMusicInstance.Pause();
                }
            }
        }

        private Texture2D LoadTexture(GraphicsDevice graphicsDevice, string filePath)
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            using var stream = File.OpenRead(filePath);
            return Texture2D.FromStream(graphicsDevice, stream);
        }

        protected override void Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();
            var mouseState = Mouse.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboardState.IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            gameController.Update(gameTime, keyboardState, previousKeyboardState);

            if (keyboardState.IsKeyDown(Keys.M) && previousKeyboardState.IsKeyUp(Keys.M))
            {
                ToggleMusic();
            }

            if (mouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released && musicButtonRect.Contains(mouseState.Position))
            {
                ToggleMusic();
            }

            previousKeyboardState = keyboardState;
            previousMouseState = mouseState;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            var width = GraphicsDevice.Viewport.Width;
            var height = GraphicsDevice.Viewport.Height;
            var title = "ЦВЕТОЧНЫЙ МАГАЗИН";

            switch (gameController.CurrentState)
            {
                case GameState.StartMenu:
                    title += " - Нажмите Enter, чтобы начать";
                    break;
                case GameState.BouquetRoom:
                    title += " - Сборка букета. Нажмите G, чтобы перейти в сад";
                    break;
                case GameState.Garden:
                    title += " - Сад. Нажмите R, чтобы вернуться";
                    break;
            }
            Window.Title = title;

            spriteBatch.Begin();

            switch (gameController.CurrentState)
            {
                case GameState.StartMenu:
                    sceneView.DrawStartScreen(spriteBatch, whitePixel, width, height);
                    break;
                case GameState.BouquetRoom:
                    sceneView.DrawBouquetRoom(spriteBatch, whitePixel, width, height);
                    customerView.Draw(spriteBatch, gameController.Customers, customerPortraits, whitePixel, width, height);
                    uiManager.Draw(spriteBatch, whitePixel, gameController.SelectedSeedType, gameController.SelectedBedIndex, gameController.GameData, gameController.ActiveBouquet, gameController.Customers, gameController.GetBedCost(), gameController.CanBuyBed(), gameController.GetSeedCost(), gameController.CanBuySelectedSeed());
                    inventoryView.Draw(spriteBatch, whitePixel, gameController.GameData, width, height);
                    break;
                case GameState.Garden:
                    sceneView.DrawGarden(spriteBatch, whitePixel, width, height);
                    plantBedView.Draw(spriteBatch, gameController.PlantBeds, flowerIcons, whitePixel, bedTexture, arrowTexture, new Vector2(240, 620), gameController.SelectedBedIndex);
                    uiManager.Draw(spriteBatch, whitePixel, gameController.SelectedSeedType, gameController.SelectedBedIndex, gameController.GameData, gameController.ActiveBouquet, gameController.Customers, gameController.GetBedCost(), gameController.CanBuyBed(), gameController.GetSeedCost(), gameController.CanBuySelectedSeed());
                    inventoryView.Draw(spriteBatch, whitePixel, gameController.GameData, width, height);
                    break;
            }

            if (gameController.IsHelpVisible)
            {
                helpView.Draw(spriteBatch, whitePixel, width, height);
            }

            DrawMusicButton(spriteBatch);
            spriteBatch.End();
            base.Draw(gameTime);
        }

        private void DrawMusicButton(SpriteBatch spriteBatch)
        {
            var width = GraphicsDevice.Viewport.Width;
            var height = GraphicsDevice.Viewport.Height;
            musicButtonRect = new Rectangle(width - 64, height - 64, 48, 48);

            if (switchTexture != null)
            {
                spriteBatch.Draw(switchTexture, musicButtonRect, isMusicEnabled ? Color.White : Color.Gray);
            }
            else
            {
                var iconColor = isMusicEnabled ? Color.White : Color.Gray;
                spriteBatch.Draw(whitePixel, new Rectangle(musicButtonRect.X + 12, musicButtonRect.Y + 12, 24, 24), iconColor);
            }
        }
    }
}
