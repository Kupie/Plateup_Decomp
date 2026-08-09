using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005A6 RID: 1446
	public struct CDishSelectionInfo : IComponentData, IPlayerSpecificUI
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x00044D65 File Offset: 0x00042F65
		Entity IPlayerSpecificUI.PlayerEntity
		{
			get
			{
				return this.PlayerEntity;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x00044D6D File Offset: 0x00042F6D
		bool IPlayerSpecificUI.IsComplete
		{
			get
			{
				return this.IsComplete;
			}
		}

		// Token: 0x04000F8D RID: 3981
		public InputIdentifier Player;

		// Token: 0x04000F8E RID: 3982
		public Entity PlayerEntity;

		// Token: 0x04000F8F RID: 3983
		public int Dish;

		// Token: 0x04000F90 RID: 3984
		public bool IsComplete;
	}
}
