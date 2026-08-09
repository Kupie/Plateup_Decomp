using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003F9 RID: 1017
	public struct COrderAcceptance : IComponentData
	{
		// Token: 0x04000AA8 RID: 2728
		public int OrderIndex;

		// Token: 0x04000AA9 RID: 2729
		public int MemberIndex;

		// Token: 0x04000AAA RID: 2730
		public int ProvidedSide;

		// Token: 0x04000AAB RID: 2731
		public int MaxSharers;

		// Token: 0x04000AAC RID: 2732
		public int Sharers;

		// Token: 0x04000AAD RID: 2733
		public int DeliveredItem;

		// Token: 0x04000AAE RID: 2734
		public int CreditDish;

		// Token: 0x04000AAF RID: 2735
		public Entity TableSet;

		// Token: 0x04000AB0 RID: 2736
		public Entity Group;

		// Token: 0x04000AB1 RID: 2737
		public Entity Source;

		// Token: 0x04000AB2 RID: 2738
		public CItem OrderedItem;

		// Token: 0x04000AB3 RID: 2739
		public bool IsSide;

		// Token: 0x04000AB4 RID: 2740
		public bool AlwaysSatisfyAnything;

		// Token: 0x04000AB5 RID: 2741
		public Entity Leftovers;

		// Token: 0x04000AB6 RID: 2742
		public bool IsExtraSatisfaction;
	}
}
