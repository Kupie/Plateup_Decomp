using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002FE RID: 766
	[InternalBufferCapacity(32)]
	public struct CLayoutAppliancePlacement : IBufferElementData
	{
		// Token: 0x04000811 RID: 2065
		public Vector3 Position;

		// Token: 0x04000812 RID: 2066
		public Quaternion Rotation;

		// Token: 0x04000813 RID: 2067
		public int Appliance;
	}
}
