using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200008F RID: 143
	public struct SLoadoutStatus : IComponentData
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000A940 File Offset: 0x00008B40
		public bool IsReady
		{
			get
			{
				return this.Required == SLoadoutStatus.RequiredActions.None;
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000A94B File Offset: 0x00008B4B
		public static implicit operator SLoadoutStatus.RequiredActions(SLoadoutStatus status)
		{
			return status.Required;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000A954 File Offset: 0x00008B54
		public static implicit operator SLoadoutStatus(SLoadoutStatus.RequiredActions state)
		{
			return new SLoadoutStatus
			{
				Required = state
			};
		}

		// Token: 0x04000162 RID: 354
		public SLoadoutStatus.RequiredActions Required;

		// Token: 0x02000090 RID: 144
		[Flags]
		public enum RequiredActions
		{
			// Token: 0x04000164 RID: 356
			None = 0,
			// Token: 0x04000165 RID: 357
			Check = 1,
			// Token: 0x04000166 RID: 358
			AddLayout = 2,
			// Token: 0x04000167 RID: 359
			AddDish = 4,
			// Token: 0x04000168 RID: 360
			DuplicateDishFranchise = 8,
			// Token: 0x04000169 RID: 361
			PickSaveSlot = 16
		}
	}
}
