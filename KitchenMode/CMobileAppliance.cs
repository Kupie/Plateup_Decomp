using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200004E RID: 78
	public struct CMobileAppliance : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x04000098 RID: 152
		public float Speed;

		// Token: 0x04000099 RID: 153
		public bool AimForDirt;

		// Token: 0x0400009A RID: 154
		[HideInInspector]
		public Vector3 Target;
	}
}
