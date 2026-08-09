using System;

namespace KitchenMods
{
	// Token: 0x0200000D RID: 13
	public abstract class ModPack
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00002C25 File Offset: 0x00000E25
		public ModPack(string name, byte[] data)
		{
			this.Name = name;
			this.Data = data;
		}

		// Token: 0x06000025 RID: 37
		public abstract void Activate();

		// Token: 0x06000026 RID: 38 RVA: 0x00002C3B File Offset: 0x00000E3B
		public virtual void PostActivate()
		{
		}

		// Token: 0x06000027 RID: 39
		public abstract void Inject(ModInjectionContext injection_context);

		// Token: 0x04000017 RID: 23
		public string Name;

		// Token: 0x04000018 RID: 24
		protected byte[] Data;

		// Token: 0x04000019 RID: 25
		public Mod Mod;
	}
}
