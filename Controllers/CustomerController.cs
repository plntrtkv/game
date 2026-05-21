using System;
using System.Collections.Generic;
using FlowerShopGame.Models;

namespace FlowerShopGame.Controllers
{
    public class CustomerController
    {
        private float spawnTimer;
        private float nextSpawnTime;
        private readonly Random random = new Random();
        private readonly string[] flowerTypes = { "Rose", "Tulip", "Lily", "Peony", "Gerbera" };

        public int PortraitCount { get; set; }
        public Action CustomerArrived { get; set; }

        public CustomerController()
        {
            nextSpawnTime = GetRandomSpawnInterval();
        }

        public void Update(float elapsedSeconds, List<CustomerModel> customers)
        {
            spawnTimer += elapsedSeconds;

            if (spawnTimer >= nextSpawnTime && customers.Count < 3)
            {
                spawnTimer = 0f;
                nextSpawnTime = GetRandomSpawnInterval();
                customers.Add(CreateCustomer());
                CustomerArrived?.Invoke();
            }

            for (var index = 0; index < customers.Count; index++)
            {
                var customer = customers[index];
                customer.WaitTime += elapsedSeconds;
                customer.Patience = Math.Max(0f, 20f - customer.WaitTime);
            }

            customers.RemoveAll(customer => customer.Patience <= 0f);
        }

        private float GetRandomSpawnInterval()
        {
            return random.Next(5, 13);
        }

        public CustomerModel CreateCustomer()
        {
            var bouquet = new BouquetModel();
            var flowersCount = random.Next(1, 4);

            for (var i = 0; i < flowersCount; i++)
            {
                bouquet.Flowers.Add(new FlowerModel
                {
                    Type = flowerTypes[random.Next(flowerTypes.Length)],
                    GrowthStage = 3,
                    GrowthProgress = 0f,
                });
            }

            return new CustomerModel
            {
                Order = bouquet,
                Patience = 20f,
                WaitTime = 0f,
                PortraitIndex = PortraitCount > 0 ? random.Next(PortraitCount) : 0,
            };
        }
    }
}
