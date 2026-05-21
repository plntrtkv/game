using Microsoft.Xna.Framework.Input;

namespace FlowerShopGame.Controllers
{
    public class InputController
    {
        public void UpdateInput(GameController gameController, KeyboardState current, KeyboardState previous)
        {
            if (current.IsKeyDown(Keys.X) && previous.IsKeyUp(Keys.X))
            {
                gameController.ToggleHelp();
                return;
            }

            if (gameController.IsHelpVisible)
            {
                return;
            }

            if (gameController.CurrentState == GameState.StartMenu)
            {
                if (current.IsKeyDown(Keys.Enter) && previous.IsKeyUp(Keys.Enter))
                {
                    gameController.StartGame();
                }

                return;
            }

            if (gameController.CurrentState == GameState.BouquetRoom)
            {
                if (current.IsKeyDown(Keys.G) && previous.IsKeyUp(Keys.G))
                {
                    gameController.EnterGarden();
                }

                if (current.IsKeyDown(Keys.B) && previous.IsKeyUp(Keys.B))
                {
                    if (gameController.IsSelectingHarvestFlower)
                    {
                        gameController.CancelFlowerSelection();
                    }
                    else
                    {
                        gameController.StartFlowerSelection();
                    }
                }

                if (gameController.IsSelectingHarvestFlower)
                {
                    for (var i = 0; i < 9; i++)
                    {
                        var key = i switch
                        {
                            0 => Keys.D1,
                            1 => Keys.D2,
                            2 => Keys.D3,
                            3 => Keys.D4,
                            4 => Keys.D5,
                            5 => Keys.D6,
                            6 => Keys.D7,
                            7 => Keys.D8,
                            8 => Keys.D9,
                            _ => Keys.None
                        };

                        if (key != Keys.None && current.IsKeyDown(key) && previous.IsKeyUp(key))
                        {
                            gameController.SelectHarvestedFlower(i);
                            break;
                        }
                    }

                    if (current.IsKeyDown(Keys.Escape) && previous.IsKeyUp(Keys.Escape))
                    {
                        gameController.CancelFlowerSelection();
                    }

                    return;
                }

                if (current.IsKeyDown(Keys.S) && previous.IsKeyUp(Keys.S))
                {
                    gameController.SellBouquet();
                }

                return;
            }

            if (gameController.CurrentState == GameState.Garden)
            {
                if (current.IsKeyDown(Keys.R) && previous.IsKeyUp(Keys.R))
                {
                    gameController.ExitGarden();
                }

                if (current.IsKeyDown(Keys.D1) && previous.IsKeyUp(Keys.D1))
                {
                    gameController.SetSeedType("Rose");
                }

                if (current.IsKeyDown(Keys.D2) && previous.IsKeyUp(Keys.D2))
                {
                    gameController.SetSeedType("Tulip");
                }

                if (current.IsKeyDown(Keys.D3) && previous.IsKeyUp(Keys.D3))
                {
                    gameController.SetSeedType("Lily");
                }

                if (current.IsKeyDown(Keys.D4) && previous.IsKeyUp(Keys.D4))
                {
                    gameController.SetSeedType("Peony");
                }

                if (current.IsKeyDown(Keys.D5) && previous.IsKeyUp(Keys.D5))
                {
                    gameController.SetSeedType("Gerbera");
                }

                if (current.IsKeyDown(Keys.Left) && previous.IsKeyUp(Keys.Left))
                {
                    gameController.MoveSelection(-1);
                }

                if (current.IsKeyDown(Keys.Right) && previous.IsKeyUp(Keys.Right))
                {
                    gameController.MoveSelection(1);
                }

                if (current.IsKeyDown(Keys.P) && previous.IsKeyUp(Keys.P))
                {
                    gameController.PlantSelectedBed();
                }

                if (current.IsKeyDown(Keys.H) && previous.IsKeyUp(Keys.H))
                {
                    gameController.HarvestSelectedBed();
                }

                if (current.IsKeyDown(Keys.K) && previous.IsKeyUp(Keys.K))
                {
                    gameController.BuySelectedSeed();
                }

                if (current.IsKeyDown(Keys.N) && previous.IsKeyUp(Keys.N))
                {
                    gameController.BuyNewBed();
                }
            }
        }
    }
}
