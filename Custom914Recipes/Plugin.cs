/*
 * Copyright (c) 2026 Mrhootyhoot1. All rights reserved.
 * https://github.com/Mrhootyhoot1/DummySetup
 */

using System;
using System.Collections.Generic;
using System.IO;
using Exiled.API.Features;
using Scp914;
using YamlDotNet.Serialization;

namespace Custom914Recipes
{
	public class Plugin : Plugin<Config>
	{
		public override string Name => "Custom914Recipes";
		public override string Author => "Mrhootyhoot1";
		public override Version Version => new Version(1, 0, 0);
		public override string Prefix => "Custom914Recipes";
		
		internal static Plugin Instance { get; private set; }

		public override void OnEnabled()
		{
			Instance = this;
			if (!Directory.Exists(Path.Combine(Instance.Config.ConfigDirectory)))
			{
				Directory.CreateDirectory(Instance.Config.ConfigDirectory);
			}
			
			string path = Path.Combine(Instance.Config.ConfigDirectory, Instance.Config.ConfigFileName);
			if (!File.Exists(path))
			{
				File.WriteAllText(path, new Serializer().Serialize(new List<Scp914Recipe>() {new Scp914Recipe(ItemType.Adrenaline, Scp914KnobSetting.OneToOne, new List<Scp914Recipe.ItemWeight>()
				{
					new Scp914Recipe.ItemWeight
					{
						Weight = 0.5f,
						Item = ItemType.GunA7
					},
					new Scp914Recipe.ItemWeight
					{
						Weight = 0.5f,
						Item = ItemType.GunRevolver
					}
				})}));
			}
			Scp914EventHandler.SubscribeEvents();
			base.OnEnabled();
		}

		public override void OnDisabled()
		{
			Instance = null;
			Scp914EventHandler.UnsubscribeEvents();
			base.OnDisabled();
		}
	}
}