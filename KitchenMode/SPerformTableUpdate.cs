using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004AE RID: 1198
	public struct SPerformTableUpdate : IComponentData
	{
		// Token: 0x04000CE1 RID: 3297
		public static Vector3 DefaultPathingSource = new Vector3(-15f, 0f, 0f);

		// Token: 0x04000CE2 RID: 3298
		public Vector3 PathingSource;

		// Token: 0x04000CE3 RID: 3299
		public bool EnforcePaths;

		// Token: 0x04000CE4 RID: 3300
		public bool ReplaceWithDisabledGhosts;
	}
}
