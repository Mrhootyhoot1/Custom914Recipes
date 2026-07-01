/*
 * Copyright (c) 2026 Mrhootyhoot1. All rights reserved.
 * https://github.com/Mrhootyhoot1/DummySetup
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Scp914;
using YamlDotNet.Serialization;

namespace Custom914Recipes
{
	public class Scp914Recipe
	{ 
        public ItemType Item { get; set; }
        public Scp914KnobSetting KnobSetting { get; set; }
        public List<ItemWeight> PossibleItems { get; set; }
        
        [YamlIgnore]
        public static readonly List<Scp914Recipe> PossibleRecipes = new List<Scp914Recipe>();
        
        public Scp914Recipe() { }
        
        public Scp914Recipe(ItemType item, Scp914KnobSetting knobSetting, List<ItemWeight> possibleItems)
        {
            this.Item = item;
            this.KnobSetting = knobSetting;
            this.PossibleItems = possibleItems ?? new List<ItemWeight>();

            float sum = 0;
            foreach (ItemWeight possibleItem in PossibleItems)
            {
                sum += possibleItem.Weight;
            }

            if (sum > 1)
            {
                Log.Warn("[SCP914Recipe] The sum of weights in an SCP-914 recipe is greater than 1! This may result in unintended behavior.");
            }
            
            PossibleRecipes.Add(this);
        }

        public ItemType GetItem()
        {
            Random random = new Random();
            float randomNumber = (float)random.NextDouble();

            foreach (ItemWeight weight in PossibleItems)
            {
                if (randomNumber <= weight.Weight)
                {
                    return weight.Item;
                }
                randomNumber -= weight.Weight;
            }
            return ItemType.None;
        }

        public static IEnumerable<Scp914Recipe> GetPossibleRecipes(Scp914KnobSetting knobSetting)
        {
            return PossibleRecipes.Where(p => p.KnobSetting == knobSetting);
        }
        
        public static Scp914Recipe GetRecipe(ItemType itemType)
        {
            return PossibleRecipes.FirstOrDefault(p => p.Item == itemType);
        }

        public static bool TryGetRecipe(Item item, Scp914KnobSetting setting, out Scp914Recipe recipe)
        {
            recipe = PossibleRecipes.FirstOrDefault(p => p.Item == item.Type && p.KnobSetting == setting);
            return recipe != null;
        }
        
        public static bool TryGetRecipe(ItemType itemType, Scp914KnobSetting setting, out Scp914Recipe recipe)
        {
            recipe = PossibleRecipes.FirstOrDefault(p => p.Item == itemType && p.KnobSetting == setting);
            return recipe != null;
        }

        internal static void DeserializeConfigs()
        {
            Deserializer sr =  new Deserializer();
            string text = File.ReadAllText(Path.Combine(Plugin.Instance.Config.ConfigDirectory, Plugin.Instance.Config.ConfigFileName));
            List<Scp914Recipe> recipes = sr.Deserialize<List<Scp914Recipe>>(text);

            foreach (Scp914Recipe recipe in recipes)
            {
                PossibleRecipes.Add(recipe);
            }
        }
        
        public class ItemWeight
        {
            public float Weight { get; set; }
            public ItemType Item { get; set; }

            public ItemWeight() { }
        }
	}
}