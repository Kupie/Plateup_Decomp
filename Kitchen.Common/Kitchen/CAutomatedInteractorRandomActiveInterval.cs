using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000108 RID: 264
	public struct CAutomatedInteractorRandomActiveInterval : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040002A2 RID: 674
		public float MinSeconds;

		// Token: 0x040002A3 RID: 675
		public float MaxSeconds;

		// Token: 0x040002A4 RID: 676
		[HideInInspector]
		public float RemainingSeconds;

		// Token: 0x040002A5 RID: 677
		[HideInInspector]
		public bool Active;
	}
}
