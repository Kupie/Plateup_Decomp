using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.Utilities;
using UnityEngine;

namespace KitchenMods
{
	// Token: 0x02000005 RID: 5
	public sealed class Mod
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		public Mod(ulong id, string name)
		{
			this.ID = id;
			this.Name = name;
			this.State = ModState.Preparation;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002078 File Offset: 0x00000278
		public Mod(ulong id, string name, params ModPack[] packs)
			: this(id, name)
		{
			this.Packs = packs.ToList<ModPack>();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000208E File Offset: 0x0000028E
		public void AddPack(ModPack pack)
		{
			if (this.State != ModState.Preparation)
			{
				throw new Exception("Can't add ModPack to mod, non in Preparation state");
			}
			pack.Mod = this;
			this.Packs.Add(pack);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000020B7 File Offset: 0x000002B7
		public List<T> GetPacks<T>() where T : ModPack
		{
			return this.Packs.Where((ModPack p) => p is T).Cast<T>().ToList<T>();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000020F0 File Offset: 0x000002F0
		public void Activate()
		{
			if (this.State != ModState.Preparation)
			{
				return;
			}
			this.State = ModState.Activated;
			if (this.Packs.IsNullOrEmpty<ModPack>())
			{
				Debug.LogError("Failed to activate Mod " + this.Name + ", no ModPacks found");
				this.State = ModState.FailedDuringLoad;
				return;
			}
			Debug.LogWarning("   Activate " + this.Name);
			foreach (ModPack modPack in this.Packs)
			{
				try
				{
					modPack.Activate();
				}
				catch (ModPackLoadException ex)
				{
					Debug.LogError(string.Format("Failed to activate ModPack for {0}: {1}", this.Name, ex));
					this.State = ModState.FailedDuringLoad;
					break;
				}
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021C8 File Offset: 0x000003C8
		public void PostActivate()
		{
			if (this.State != ModState.Activated)
			{
				return;
			}
			this.State = ModState.PostActivated;
			if (this.Packs.IsNullOrEmpty<ModPack>())
			{
				Debug.LogError("Failed to post-activate Mod " + this.Name + ", no ModPacks found");
				this.State = ModState.FailedDuringLoad;
				return;
			}
			Debug.LogWarning("   PostActivate " + this.Name);
			foreach (ModPack modPack in this.Packs)
			{
				try
				{
					modPack.PostActivate();
				}
				catch (ModPackLoadException ex)
				{
					Debug.LogError(string.Format("Failed to post-activate ModPack for {0}: {1}", this.Name, ex));
					this.State = ModState.FailedDuringLoad;
					break;
				}
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022A0 File Offset: 0x000004A0
		public void Inject(ModInjectionContext injection_context)
		{
			if (this.State == ModState.FailedDuringLoad)
			{
				Debug.LogWarning("Mod " + this.Name + " had loading errors and will not be injected");
				return;
			}
			if (this.State != ModState.PostActivated)
			{
				Debug.LogWarning(string.Format("Mod {0} is in wrong state '{1}', want '{2}'", this.Name, this.State, ModState.PostActivated));
				return;
			}
			foreach (ModPack modPack in this.Packs)
			{
				modPack.Inject(injection_context);
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002348 File Offset: 0x00000548
		public void Dispose()
		{
		}

		// Token: 0x04000001 RID: 1
		public ModState State;

		// Token: 0x04000002 RID: 2
		public string Name;

		// Token: 0x04000003 RID: 3
		public ulong ID;

		// Token: 0x04000004 RID: 4
		public ModSource Source;

		// Token: 0x04000005 RID: 5
		private List<ModPack> Packs = new List<ModPack>();
	}
}
