/*
 * Copyright (c) 2026 Mrhootyhoot1. All rights reserved.
 * https://github.com/Mrhootyhoot1/DummySetup
 */

using System.IO;
using Exiled.API.Features;
using Exiled.API.Interfaces;

namespace Custom914Recipes
{
	public class Config : IConfig
	{
		public bool IsEnabled { get; set; } = true;
		public bool Debug { get; set; } = false;
		public string ConfigDirectory { get; set; } = Path.Combine(Paths.Configs, "Custom914Recipes");
		public string ConfigFileName { get; set; } = "Recipes.yaml";
	}
}