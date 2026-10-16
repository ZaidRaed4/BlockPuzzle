using System;

namespace BlockPuzzle.Core
{
    public class Bank
    {
        public int  Coins { get; private set; }

        public Bank(int startCoins)
        {
            if(startCoins < 0)
                throw new ArgumentOutOfRangeException(nameof(startCoins), "Coins cant be negative");
            Coins = startCoins;
        }

        public void Add(int amount)
        {
            if (amount > 0)
                Coins += amount;
        }

        public bool CanAfford(int price) => Coins >= price;

        public bool TrySpend(int price)
        {
            if (!CanAfford(price))
                return false;

            Coins -= price;
            return true;
        }
    }
}

