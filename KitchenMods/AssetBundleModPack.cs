using System;
using System.Collections.Generic;
using System.IO;
using KitchenData;
using UnityEngine;

namespace KitchenMods
{
	// Token: 0x0200000B RID: 11
	public class AssetBundleModPack : ModPack
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002AF4 File Offset: 0x00000CF4
		public AssetBundleModPack(string name, byte[] data)
			: base(name, data)
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002B09 File Offset: 0x00000D09
		public static bool TryLoadFile(string path, out AssetBundleModPack pack)
		{
			pack = null;
			if (!Path.GetExtension(path).Equals(".assets"))
			{
				return false;
			}
			pack = new AssetBundleModPack(Path.GetFileName(path), File.ReadAllBytes(path));
			return true;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002B38 File Offset: 0x00000D38
		public override void Activate()
		{
			try
			{
				AssetBundle assetBundle = AssetBundle.LoadFromMemory(this.Data);
				if (assetBundle != null)
				{
					this.AssetBundles.Add(assetBundle);
				}
			}
			catch (Exception ex)
			{
				throw new ModPackLoadException(string.Format("Failed to load content pack of {0}:{1}", ex, this.Name));
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002B90 File Offset: 0x00000D90
		public override void Inject(ModInjectionContext injection_context)
		{
			foreach (AssetBundle assetBundle in this.AssetBundles)
			{
				foreach (GameDataObject gameDataObject in assetBundle.LoadAllAssets<GameDataObject>())
				{
					injection_context.Constructor.All.Add(gameDataObject.ID, gameDataObject);
					injection_context.Constructor.GameDataObjects.Add(gameDataObject);
				}
			}
		}

		// Token: 0x04000016 RID: 22
		public List<AssetBundle> AssetBundles = new List<AssetBundle>();
	}
}
