using System.Collections.Generic;

namespace FishingVoyage.Data
{
    public enum Habitat { Freshwater, Saltwater, Brackish }
    public enum Rarity { Common, Uncommon, Rare, Legendary }

    public sealed class FishSpecies
    {
        public string Id;
        public string CommonName;
        public string ScientificName;
        public Habitat Habitat;
        public Rarity Rarity;
        public float MinLengthCm;
        public float MaxLengthCm;
        public string Diet;
        public string Fact;
        public string Conservation;
        public float BodyR, BodyG, BodyB;       // body color used by the procedural fish model
        public float StripeR, StripeG, StripeB; // accent color
        public float Slenderness;               // 1 = normal, >1 longer/thinner
    }

    public static class FishDatabase
    {
        public static readonly IReadOnlyList<FishSpecies> All = new List<FishSpecies>
        {
            new FishSpecies { Id = "bluegill", CommonName = "Bluegill", ScientificName = "Lepomis macrochirus",
                Habitat = Habitat.Freshwater, Rarity = Rarity.Common, MinLengthCm = 10, MaxLengthCm = 30,
                Diet = "Insects, larvae, small crustaceans",
                Fact = "Male bluegills build nests in shallow water and guard the eggs fiercely.",
                Conservation = "Least Concern",
                BodyR = .35f, BodyG = .45f, BodyB = .3f, StripeR = .9f, StripeG = .55f, StripeB = .15f, Slenderness = .8f },
            new FishSpecies { Id = "largemouth_bass", CommonName = "Largemouth Bass", ScientificName = "Micropterus salmoides",
                Habitat = Habitat.Freshwater, Rarity = Rarity.Common, MinLengthCm = 25, MaxLengthCm = 75,
                Diet = "Fish, frogs, crayfish",
                Fact = "A bass's upper jaw extends past its eye, letting it swallow prey half its own size.",
                Conservation = "Least Concern",
                BodyR = .3f, BodyG = .45f, BodyB = .2f, StripeR = .1f, StripeG = .15f, StripeB = .1f, Slenderness = 1.1f },
            new FishSpecies { Id = "rainbow_trout", CommonName = "Rainbow Trout", ScientificName = "Oncorhynchus mykiss",
                Habitat = Habitat.Freshwater, Rarity = Rarity.Uncommon, MinLengthCm = 30, MaxLengthCm = 76,
                Diet = "Insects, small fish, fish eggs",
                Fact = "Sea-run rainbow trout are called steelhead and can migrate thousands of kilometres.",
                Conservation = "Least Concern",
                BodyR = .6f, BodyG = .65f, BodyB = .55f, StripeR = .9f, StripeG = .35f, StripeB = .45f, Slenderness = 1.3f },
            new FishSpecies { Id = "channel_catfish", CommonName = "Channel Catfish", ScientificName = "Ictalurus punctatus",
                Habitat = Habitat.Freshwater, Rarity = Rarity.Common, MinLengthCm = 30, MaxLengthCm = 130,
                Diet = "Omnivore: fish, insects, plants",
                Fact = "Catfish are covered in taste buds — over 100,000 of them, mostly on their whiskers (barbels).",
                Conservation = "Least Concern",
                BodyR = .4f, BodyG = .42f, BodyB = .45f, StripeR = .2f, StripeG = .2f, StripeB = .22f, Slenderness = 1.4f },
            new FishSpecies { Id = "northern_pike", CommonName = "Northern Pike", ScientificName = "Esox lucius",
                Habitat = Habitat.Freshwater, Rarity = Rarity.Uncommon, MinLengthCm = 40, MaxLengthCm = 150,
                Diet = "Fish, frogs, even ducklings",
                Fact = "Pike are ambush predators that can accelerate at several times the force of gravity.",
                Conservation = "Least Concern",
                BodyR = .35f, BodyG = .5f, BodyB = .3f, StripeR = .85f, StripeG = .85f, StripeB = .6f, Slenderness = 1.8f },
            new FishSpecies { Id = "atlantic_salmon", CommonName = "Atlantic Salmon", ScientificName = "Salmo salar",
                Habitat = Habitat.Brackish, Rarity = Rarity.Rare, MinLengthCm = 50, MaxLengthCm = 150,
                Diet = "Crustaceans, small fish",
                Fact = "Salmon return to the exact stream where they hatched, navigating partly by smell.",
                Conservation = "Least Concern (many wild populations declining)",
                BodyR = .7f, BodyG = .72f, BodyB = .75f, StripeR = .25f, StripeG = .3f, StripeB = .4f, Slenderness = 1.4f },
            new FishSpecies { Id = "clownfish", CommonName = "Clownfish", ScientificName = "Amphiprion ocellaris",
                Habitat = Habitat.Saltwater, Rarity = Rarity.Uncommon, MinLengthCm = 6, MaxLengthCm = 11,
                Diet = "Algae, zooplankton",
                Fact = "All clownfish are born male; the dominant fish in a group can change into a female.",
                Conservation = "Least Concern",
                BodyR = 1f, BodyG = .45f, BodyB = .05f, StripeR = 1f, StripeG = 1f, StripeB = 1f, Slenderness = .9f },
            new FishSpecies { Id = "atlantic_bluefin_tuna", CommonName = "Atlantic Bluefin Tuna", ScientificName = "Thunnus thynnus",
                Habitat = Habitat.Saltwater, Rarity = Rarity.Rare, MinLengthCm = 100, MaxLengthCm = 300,
                Diet = "Fish, squid",
                Fact = "Bluefin tuna are warm-blooded fish and can dive deeper than 1,000 m.",
                Conservation = "Least Concern (recovered from Endangered after fishing limits)",
                BodyR = .1f, BodyG = .15f, BodyB = .4f, StripeR = .8f, StripeG = .82f, StripeB = .85f, Slenderness = 1.2f },
            new FishSpecies { Id = "pufferfish", CommonName = "Pufferfish", ScientificName = "Tetraodontidae",
                Habitat = Habitat.Saltwater, Rarity = Rarity.Uncommon, MinLengthCm = 3, MaxLengthCm = 60,
                Diet = "Shellfish, algae, invertebrates",
                Fact = "Puffers inflate by gulping water, and many carry tetrodotoxin, which is far more toxic than cyanide.",
                Conservation = "Varies by species",
                BodyR = .85f, BodyG = .8f, BodyB = .45f, StripeR = .3f, StripeG = .25f, StripeB = .15f, Slenderness = .6f },
            new FishSpecies { Id = "coelacanth", CommonName = "Coelacanth", ScientificName = "Latimeria chalumnae",
                Habitat = Habitat.Saltwater, Rarity = Rarity.Legendary, MinLengthCm = 150, MaxLengthCm = 200,
                Diet = "Fish, squid",
                Fact = "Thought extinct for 66 million years until one was caught off South Africa in 1938.",
                Conservation = "Critically Endangered",
                BodyR = .2f, BodyG = .25f, BodyB = .45f, StripeR = .85f, StripeG = .85f, StripeB = .9f, Slenderness = 1.2f },
        };

        public static float RarityWeight(Rarity r) => r switch
        {
            Rarity.Common => 50f,
            Rarity.Uncommon => 25f,
            Rarity.Rare => 8f,
            _ => 1.5f,
        };

        /// <summary>Weighted random pick limited to a habitat. roll01 must be in [0,1).</summary>
        public static FishSpecies Pick(Habitat habitat, double roll01)
        {
            float total = 0;
            foreach (var f in All) if (f.Habitat == habitat || f.Habitat == Habitat.Brackish) total += RarityWeight(f.Rarity);
            double target = roll01 * total, acc = 0;
            FishSpecies last = null;
            foreach (var f in All)
            {
                if (f.Habitat != habitat && f.Habitat != Habitat.Brackish) continue;
                acc += RarityWeight(f.Rarity);
                last = f;
                if (target < acc) return f;
            }
            return last;
        }
    }
}
