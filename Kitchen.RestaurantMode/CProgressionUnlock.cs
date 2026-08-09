using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001B0 RID: 432
	public struct CProgressionUnlock : IComponentData
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0001A908 File Offset: 0x00018B08
		public bool IsActive
		{
			get
			{
				return this.FromFranchise || this.Type != CardType.FranchiseTier;
			}
		}

		// Token: 0x04000433 RID: 1075
		public int ID;

		// Token: 0x04000434 RID: 1076
		public bool FromFranchise;

		// Token: 0x04000435 RID: 1077
		public CardType Type;
	}
}
