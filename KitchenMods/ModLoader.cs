using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using KitchenData;
using UnityEngine;

namespace KitchenMods
{
	// Token: 0x02000009 RID: 9
	public class ModLoader
	{
		// Token: 0x06000012 RID: 18 RVA: 0x000024C8 File Offset: 0x000006C8
		public ModLoader()
		{
			foreach (Mod mod in ModPreload.Mods)
			{
				this.RegisterMod(mod);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000252C File Offset: 0x0000072C
		public List<Mod> GetFailedMods()
		{
			return this.Mods.Where((Mod x) => x.State == ModState.FailedDuringLoad).ToList<Mod>();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002560 File Offset: 0x00000760
		public async Task<List<Mod>> PopulateNames(List<Mod> mods)
		{
			ModSource[] array = ModPreload.Sources;
			for (int i = 0; i < array.Length; i++)
			{
				List<Mod> list = await array[i].PopulateModNames(mods);
				mods = list;
			}
			array = null;
			return mods;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000025A8 File Offset: 0x000007A8
		public Mod FindModFromAssembly(Assembly asm)
		{
			foreach (Mod mod in this.Mods)
			{
				using (List<AssemblyModPack>.Enumerator enumerator2 = mod.GetPacks<AssemblyModPack>().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.Asm == asm)
						{
							return mod;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002644 File Offset: 0x00000844
		public void Dispose()
		{
			for (int i = this.Mods.Count - 1; i >= 0; i--)
			{
				if (i < this.Mods.Count)
				{
					Mod mod = this.Mods[i];
					this.UnregisterMod(mod);
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000268B File Offset: 0x0000088B
		public void RegisterMod(Mod mod)
		{
			if (this.Mods.Contains(mod))
			{
				return;
			}
			this.Mods.Add(mod);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000026A8 File Offset: 0x000008A8
		public void UnregisterMod(Mod mod)
		{
			if (mod != null)
			{
				mod.Dispose();
			}
			this.Mods.RemoveAll((Mod x) => x == mod);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000026F0 File Offset: 0x000008F0
		public void InjectMods(ModInjectionContext injection_context)
		{
			injection_context.Constructor = global::UnityEngine.Object.Instantiate<GameDataConstructor>(injection_context.Constructor);
			Debug.Log(string.Format("Injecting {0} mods...", this.Mods.Count));
			foreach (Mod mod in this.Mods)
			{
				Debug.Log("    Injecting " + mod.Name);
				mod.Inject(injection_context);
			}
		}

		// Token: 0x04000010 RID: 16
		private List<Mod> Mods = new List<Mod>();
	}
}
