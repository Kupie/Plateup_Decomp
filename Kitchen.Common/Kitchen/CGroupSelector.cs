using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000F2 RID: 242
	public struct CGroupSelector : IComponentData
	{
		// Token: 0x04000258 RID: 600
		public Bounds Bounds;

		// Token: 0x04000259 RID: 601
		public float Progress;

		// Token: 0x0400025A RID: 602
		public bool Handled;
	}
}
