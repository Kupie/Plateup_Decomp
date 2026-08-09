using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000083 RID: 131
	public struct CAnyFoodProvider : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000F6 RID: 246
		public float CooldownSeconds;
	}
}
