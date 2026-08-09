using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000089 RID: 137
	public struct SRestaurantStartingName : IComponentData
	{
		// Token: 0x040000FF RID: 255
		public FixedString64 Name;
	}
}
