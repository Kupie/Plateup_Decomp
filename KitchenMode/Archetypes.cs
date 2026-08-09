using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000362 RID: 866
	public static class Archetypes
	{
		// Token: 0x0400093E RID: 2366
		public static KitchenArchetype StaticAppliance = new KitchenArchetype(new ComponentType[]
		{
			typeof(CAppliance),
			typeof(CPosition),
			typeof(CRequiresView)
		});

		// Token: 0x0400093F RID: 2367
		public static KitchenArchetype Appliance = new KitchenArchetype(Archetypes.StaticAppliance, new ComponentType[] { typeof(CIsInteractive) });

		// Token: 0x04000940 RID: 2368
		public static KitchenArchetype Item = new KitchenArchetype(new ComponentType[]
		{
			typeof(CItem),
			typeof(CPosition),
			typeof(CRequiresView),
			typeof(CHeldBy)
		});
	}
}
