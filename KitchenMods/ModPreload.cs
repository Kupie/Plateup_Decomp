using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenMods
{
	// Token: 0x02000008 RID: 8
	public static class ModPreload
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002352 File Offset: 0x00000552
		public static bool IsModded
		{
			get
			{
				return ModPreload.Mods.Count != 0;
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002361 File Offset: 0x00000561
		private static void UnloadMods()
		{
			AssetBundle.UnloadAllAssetBundles(true);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000236C File Offset: 0x0000056C
		private static bool GetModsEnabled()
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 0; i < commandLineArgs.Length; i++)
			{
				if (commandLineArgs[i] == "-nomods")
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000023A0 File Offset: 0x000005A0
		public static void LoadMods()
		{
			ModPreload.UnloadMods();
			if (!ModPreload.GetModsEnabled())
			{
				Debug.LogWarning("Mods disabled by command line");
				return;
			}
			Debug.Log("Loading mods...");
			ModPreload.Mods.Clear();
			ModSource[] sources = ModPreload.Sources;
			for (int i = 0; i < sources.Length; i++)
			{
				List<Mod> list = sources[i].LoadMods();
				ModPreload.Mods.AddRange(list);
			}
			Debug.Log(string.Format("Loaded {0} mods...", ModPreload.Mods.Count));
			foreach (Mod mod in ModPreload.Mods)
			{
				mod.Activate();
			}
			foreach (Mod mod2 in ModPreload.Mods)
			{
				mod2.PostActivate();
			}
		}

		// Token: 0x0400000E RID: 14
		public static List<Mod> Mods = new List<Mod>();

		// Token: 0x0400000F RID: 15
		public static ModSource[] Sources = new ModSource[]
		{
			new SteamWorkshopModSource(),
			new FolderModSource()
		};
	}
}
