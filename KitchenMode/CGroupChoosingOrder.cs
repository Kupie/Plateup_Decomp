using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000398 RID: 920
	public struct CGroupChoosingOrder : IGroupStatus, IComponentData
	{
		// Token: 0x0400098B RID: 2443
		public bool HasSelectedCourse;

		// Token: 0x0400098C RID: 2444
		public float RemainingTime;
	}
}
