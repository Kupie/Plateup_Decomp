using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000374 RID: 884
	public struct CMoveToLocation : IComponentData
	{
		// Token: 0x06000A07 RID: 2567 RVA: 0x000287F6 File Offset: 0x000269F6
		public static implicit operator Vector3(CMoveToLocation x)
		{
			return x.Location;
		}

		// Token: 0x04000955 RID: 2389
		public Vector3 Location;

		// Token: 0x04000956 RID: 2390
		public Vector3 DesiredFacing;

		// Token: 0x04000957 RID: 2391
		public float StoppingDistance;

		// Token: 0x04000958 RID: 2392
		public Entity Chair;
	}
}
