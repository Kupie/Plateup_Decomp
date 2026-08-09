using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000020 RID: 32
	public class TutorialSpawnAppliance : TutorialAction
	{
		// Token: 0x0600007A RID: 122 RVA: 0x000055B4 File Offset: 0x000037B4
		public TutorialSpawnAppliance(int appliance_or_item, Vector3 pos, Vector3 facing, bool is_provider = false)
		{
			this.ApplianceOrItem = appliance_or_item;
			this.Position = pos;
			this.Facing = facing;
			this.IsProvider = is_provider;
		}

		// Token: 0x0400003C RID: 60
		public int ApplianceOrItem;

		// Token: 0x0400003D RID: 61
		public Vector3 Position;

		// Token: 0x0400003E RID: 62
		public Vector3 Facing;

		// Token: 0x0400003F RID: 63
		public bool IsProvider;
	}
}
