using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace KitchenMods
{
	// Token: 0x0200000E RID: 14
	public class FolderModSource : ModSource
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002C3D File Offset: 0x00000E3D
		public static string ModsFolder
		{
			get
			{
				return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Mods"));
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002C58 File Offset: 0x00000E58
		public override List<Mod> LoadMods()
		{
			List<Mod> list = new List<Mod>();
			Debug.LogWarning("Searching for mods in " + FolderModSource.ModsFolder);
			string modsFolder = FolderModSource.ModsFolder;
			if (Directory.Exists(modsFolder))
			{
				foreach (string text in Directory.GetDirectories(modsFolder))
				{
					string fileName = Path.GetFileName(text.TrimEnd(new char[] { Path.DirectorySeparatorChar }));
					if (!string.IsNullOrEmpty(fileName) && !fileName.StartsWith("."))
					{
						Mod mod = base.LoadModFromFolder(text, fileName, 0UL, true);
						if (mod != null)
						{
							mod.Source = this;
							list.Add(mod);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002CFE File Offset: 0x00000EFE
		public override Task<List<Mod>> PopulateModNames(List<Mod> mods)
		{
			return Task.FromResult<List<Mod>>(mods);
		}
	}
}
