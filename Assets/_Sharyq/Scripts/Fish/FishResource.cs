using UnityEngine;

namespace _Sharyq
{
    public class FishResource : MonoBehaviour
    {
        public enum FishingCatch
        {
            Salmon,
            Tuna,
            Flounder,
            Crab,
            Shrimp,
            Scallop,
            Seaweed,
            Secret
        }
        
        public enum Rarity
        {
            Basic,
            Uncommon,
            Rare,
            Perfect
        }
        
        public FishingCatch FishType { get; private set; }
        public Rarity RareType { get; set; }

        public string GetResource()
        {
            switch (FishType)
            {
                case FishingCatch.Salmon:
                    return "Salmon";
                case FishingCatch.Tuna:
                    return "Tuna";
                case FishingCatch.Flounder:
                    return "Flounder";
                case FishingCatch.Crab:
                    return "Crab";
                case FishingCatch.Shrimp:
                    return "Shrimp";
                case FishingCatch.Scallop:
                    return "Scallop";
                case FishingCatch.Seaweed:
                    return "Seaweed";
                case FishingCatch.Secret:
                    return "Secret";
                default:
                    return "Unknown";
            }
        }
        
        public int GetAmount()
        {
            switch (RareType)
            {
                case Rarity.Uncommon:
                    return 2;
                case Rarity.Rare:
                    return 3;
                case Rarity.Perfect:
                    return 5;
                default:
                    return 1;
            }
        }
    }
}