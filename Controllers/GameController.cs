using System;
using System.Collections.Generic;
using FlowerShopGame.Models;
using Microsoft.Xna.Framework;

namespace FlowerShopGame.Controllers
{
    public enum GameState
    {
        StartMenu,
        BouquetRoom,
        Garden
    }

    public class GameController
    {
        private readonly PlantController plantController = new PlantController();
        private readonly GrowthController growthController = new GrowthController();
        private readonly CustomerController customerController = new CustomerController();
        private readonly EconomyController economyController = new EconomyController();
        private readonly InputController inputController = new InputController();

        private const int MaxBeds = 12;
        private const int BaseBedCost = 50;
        private const int BedCostIncrement = 25;
        private const int SeedCost = 10;

        public GameState CurrentState { get; private set; }
        public List<PlantBedModel> PlantBeds { get; private set; }
        public List<CustomerModel> Customers { get; private set; }
        public bool IsHelpVisible { get; private set; }
        public GameDataModel GameData { get; private set; }
        public BouquetModel ActiveBouquet { get; private set; }
        public int SelectedBedIndex { get; private set; }
        public string SelectedSeedType { get; private set; }
        public int LastSaleAmount { get; private set; }
        public bool IsSelectingHarvestFlower { get; private set; }
        public int SelectedHarvestedFlowerIndex { get; private set; }

        public List<FlowerModel> HarvestedFlowers => GameData.HarvestedFlowers;

        public GameController()
        {
            CurrentState = GameState.StartMenu;
            PlantBeds = new List<PlantBedModel>();
            Customers = new List<CustomerModel>();
            GameData = new GameDataModel();
            ActiveBouquet = new BouquetModel();
            SelectedSeedType = "Rose";
        }

        public void Initialize()
        {
            for (var i = 0; i < 4; i++)
            {
                PlantBeds.Add(new PlantBedModel());
            }

            GameData.Money = 100;
            GameData.SeedInventory["Rose"] = 5;
            GameData.SeedInventory["Tulip"] = 4;
            GameData.SeedInventory["Lily"] = 3;
            GameData.SeedInventory["Peony"] = 2;
            GameData.SeedInventory["Gerbera"] = 2;
        }

        public void Update(GameTime gameTime, Microsoft.Xna.Framework.Input.KeyboardState currentKeyboard, Microsoft.Xna.Framework.Input.KeyboardState previousKeyboard)
        {
            inputController.UpdateInput(this, currentKeyboard, previousKeyboard);

            if (CurrentState == GameState.Garden)
            {
                growthController.UpdateGrowth(PlantBeds, (float)gameTime.ElapsedGameTime.TotalSeconds);
            }

            if (CurrentState == GameState.BouquetRoom || CurrentState == GameState.Garden)
            {
                customerController.Update((float)gameTime.ElapsedGameTime.TotalSeconds, Customers);
            }
        }

        public void SetCustomerPortraitCount(int count)
        {
            customerController.PortraitCount = count;
        }

        public void SetCustomerArrivedCallback(Action callback)
        {
            customerController.CustomerArrived = callback;
        }

        public void SetSeedType(string seedType)
        {
            SelectedSeedType = seedType;
        }

        public void StartGame()
        {
            CurrentState = GameState.BouquetRoom;
        }

        public void EnterGarden()
        {
            CurrentState = GameState.Garden;
        }

        public void ToggleHelp()
        {
            IsHelpVisible = !IsHelpVisible;
        }

        public void ShowHelp()
        {
            IsHelpVisible = true;
        }

        public void HideHelp()
        {
            IsHelpVisible = false;
        }

        public void ExitGarden()
        {
            CurrentState = GameState.BouquetRoom;
        }

        public void MoveSelection(int step)
        {
            if (PlantBeds.Count == 0) return;
            SelectedBedIndex = (SelectedBedIndex + step + PlantBeds.Count) % PlantBeds.Count;
        }

        public bool BuyNewBed()
        {
            if (PlantBeds.Count >= MaxBeds)
            {
                return false;
            }

            var cost = GetBedCost();
            if (GameData.Money >= cost)
            {
                GameData.Money -= cost;
                PlantBeds.Add(new PlantBedModel());
                if (SelectedBedIndex < 0)
                {
                    SelectedBedIndex = 0;
                }
                return true;
            }

            return false;
        }

        public int GetBedCost() => BaseBedCost + PlantBeds.Count * BedCostIncrement;

        public bool CanBuyBed() => PlantBeds.Count < MaxBeds && GameData.Money >= GetBedCost();

        public int GetSeedCost() => SeedCost;

        public bool CanBuySelectedSeed() => GameData.Money >= SeedCost;

        public bool BuySelectedSeed()
        {
            if (!CanBuySelectedSeed())
            {
                return false;
            }

            GameData.Money -= SeedCost;
            GameData.SeedInventory.TryGetValue(SelectedSeedType, out var count);
            GameData.SeedInventory[SelectedSeedType] = count + 1;
            return true;
        }

        public void PlantSelectedBed()
        {
            plantController.PlantSeed(PlantBeds[SelectedBedIndex], SelectedSeedType, GameData);
        }

        public void HarvestSelectedBed()
        {
            var harvested = plantController.HarvestPlant(PlantBeds[SelectedBedIndex]);
            if (harvested != null)
            {
                GameData.HarvestedFlowers.Add(harvested);
            }
        }

        public void AddHarvestedToBouquet()
        {
            if (GameData.HarvestedFlowers.Count == 0)
            {
                return;
            }

            var flower = GameData.HarvestedFlowers[0];
            GameData.HarvestedFlowers.RemoveAt(0);
            ActiveBouquet.Flowers.Add(flower);
        }

        public void SellBouquet()
        {
            if (Customers.Count == 0)
            {
                return;
            }

            var customer = Customers[0];
            LastSaleAmount = economyController.ProcessSale(GameData, customer.Order, customer);
            if (LastSaleAmount > 0)
            {
                Customers.RemoveAt(0);
                ActiveBouquet.Flowers.Clear();
            }
        }

        public int GetMaxBeds() => MaxBeds;

        public void StartFlowerSelection()
        {
            if (GameData.HarvestedFlowers.Count == 0)
            {
                return;
            }

            IsSelectingHarvestFlower = true;
            SelectedHarvestedFlowerIndex = 0;
        }

        public void CancelFlowerSelection()
        {
            IsSelectingHarvestFlower = false;
        }

        public void SelectHarvestedFlower(int index)
        {
            if (!IsSelectingHarvestFlower || index < 0 || index >= GameData.HarvestedFlowers.Count)
            {
                return;
            }

            var flower = GameData.HarvestedFlowers[index];
            GameData.HarvestedFlowers.RemoveAt(index);
            ActiveBouquet.Flowers.Add(flower);
            IsSelectingHarvestFlower = false;
        }
    }
}
