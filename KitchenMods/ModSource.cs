using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace KitchenMods
{
	// Token: 0x0200000F RID: 15
	public abstract class ModSource
	{
		// Token: 0x0600002C RID: 44
		public abstract List<Mod> LoadMods();

		// Token: 0x0600002D RID: 45
		public abstract Task<List<Mod>> PopulateModNames(List<Mod> mods);

		// Token: 0x0600002E RID: 46 RVA: 0x00002D10 File Offset: 0x00000F10
		protected List<string> ListModFilePaths(string subfolder, bool include_content = false)
		{
			List<string> list = new List<string> { subfolder };
			if (include_content)
			{
				list.Add(Path.Combine(subfolder, "content"));
			}
			List<string> list2 = new List<string>();
			foreach (string text in list)
			{
				try
				{
					foreach (string text2 in Directory.GetFiles(text))
					{
						if (!text2.StartsWith("._"))
						{
							list2.Add(text2);
						}
					}
				}
				catch (DirectoryNotFoundException)
				{
				}
			}
			return list2;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002DC8 File Offset: 0x00000FC8
		protected Mod LoadModFromFolder(string subfolder, string name, ulong id = 0UL, bool include_content = false)
		{
			Mod mod = new Mod(id, name);
			foreach (string text in this.ListModFilePaths(subfolder, include_content))
			{
				AssemblyModPack assemblyModPack;
				if (AssemblyModPack.TryLoadFile(text, out assemblyModPack))
				{
					mod.AddPack(assemblyModPack);
				}
				AssetBundleModPack assetBundleModPack;
				if (AssetBundleModPack.TryLoadFile(text, out assetBundleModPack))
				{
					mod.AddPack(assetBundleModPack);
				}
			}
			return mod;
		}
	}
}
