using System;

namespace KitchenMods
{
	// Token: 0x02000002 RID: 2
	public interface IModInitializer
	{
		// Token: 0x06000001 RID: 1
		void PostActivate(Mod mod);

		// Token: 0x06000002 RID: 2
		void PreInject();

		// Token: 0x06000003 RID: 3
		void PostInject();
	}
}
