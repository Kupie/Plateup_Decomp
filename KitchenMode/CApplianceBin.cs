using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000057 RID: 87
	public struct CApplianceBin : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000A3 RID: 163
		public int Capacity;

		// Token: 0x040000A4 RID: 164
		[HideInInspector]
		public int CurrentAmount;

		// Token: 0x040000A5 RID: 165
		public int EmptyBinItem;

		// Token: 0x040000A6 RID: 166
		public float SelfEmptyTime;

		// Token: 0x040000A7 RID: 167
		[HideInInspector]
		public float NextEmptyTime;
	}
}
