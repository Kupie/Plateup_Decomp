using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005A2 RID: 1442
	public struct CCostumeChangeInfo : IComponentData, IPlayerSpecificUI
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00044CFD File Offset: 0x00042EFD
		Entity IPlayerSpecificUI.PlayerEntity
		{
			get
			{
				return this.PlayerEntity;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00044D05 File Offset: 0x00042F05
		bool IPlayerSpecificUI.IsComplete
		{
			get
			{
				return this.IsComplete;
			}
		}

		// Token: 0x04000F88 RID: 3976
		public int CurrentCostume;

		// Token: 0x04000F89 RID: 3977
		public InputIdentifier Player;

		// Token: 0x04000F8A RID: 3978
		public Entity PlayerEntity;

		// Token: 0x04000F8B RID: 3979
		public bool IsComplete;
	}
}
