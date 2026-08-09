using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000A9 RID: 169
	public struct CBlueprintStore : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000130 RID: 304
		public bool InUse;

		// Token: 0x04000131 RID: 305
		public int ApplianceID;

		// Token: 0x04000132 RID: 306
		public int Price;

		// Token: 0x04000133 RID: 307
		public int BlueprintID;

		// Token: 0x04000134 RID: 308
		public bool HasBeenUpgraded;

		// Token: 0x04000135 RID: 309
		public bool HasBeenCopied;

		// Token: 0x04000136 RID: 310
		public bool HasBeenMadeFree;
	}
}
