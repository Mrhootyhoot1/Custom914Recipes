/*
 * Copyright (c) 2026 Mrhootyhoot1. All rights reserved.
 * https://github.com/Mrhootyhoot1/DummySetup
 */

using Exiled.API.Features.Pickups;
using Exiled.Events.EventArgs.Scp914;
using Scp914;

namespace Custom914Recipes
{
	public class Scp914EventHandler
	{
		internal static void SubscribeEvents()
		{
			Scp914Recipe.DeserializeConfigs();
			Exiled.Events.Handlers.Scp914.UpgradingInventoryItem += OnUpgradingInventoryItem;
			Exiled.Events.Handlers.Scp914.UpgradingPickup += OnUpgradingPickup;
		}

		internal static void UnsubscribeEvents()
		{
			Exiled.Events.Handlers.Scp914.UpgradingInventoryItem -= OnUpgradingInventoryItem;
			Exiled.Events.Handlers.Scp914.UpgradingPickup -= OnUpgradingPickup;
		}
		
		private static void OnUpgradingInventoryItem(UpgradingInventoryItemEventArgs ev)
		{
			if (!Scp914Recipe.TryGetRecipe(ev.Item, ev.KnobSetting, out var recipe)) return;
			
			ev.IsAllowed = false;
			ev.Player.RemoveItem(ev.Item);
			ev.Player.AddItem(recipe.GetItem());
		}
    
		private static void OnUpgradingPickup(UpgradingPickupEventArgs ev)
		{
			if (!Scp914Recipe.TryGetRecipe(ev.Pickup.Type, ev.KnobSetting, out var recipe)) return;
			
			ev.IsAllowed = false;
			ev.Pickup.Destroy();
			Pickup.CreateAndSpawn(recipe.GetItem(), ev.Pickup.Position + Scp914Controller.MoveVector);
		}
	}
}