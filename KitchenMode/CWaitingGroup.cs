using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000448 RID: 1096
	public struct CWaitingGroup : IComponentData
	{
		// Token: 0x06000C23 RID: 3107 RVA: 0x00032A08 File Offset: 0x00030C08
		public bool WillMoveTo(CAvailableAssignment location)
		{
			return this.State < location.State && (this.ForceLocation == default(Entity) || this.ForceLocation == location.Entity);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00032A4E File Offset: 0x00030C4E
		public static implicit operator Entity(CWaitingGroup wg)
		{
			return wg.Group;
		}

		// Token: 0x04000B6E RID: 2926
		public Entity Group;

		// Token: 0x04000B6F RID: 2927
		public int MemberCount;

		// Token: 0x04000B70 RID: 2928
		public GroupState State;

		// Token: 0x04000B71 RID: 2929
		public float PatienceRemaining;

		// Token: 0x04000B72 RID: 2930
		public bool IsUrgent;

		// Token: 0x04000B73 RID: 2931
		public Entity ForceLocation;

		// Token: 0x04000B74 RID: 2932
		public SystemReference System;
	}
}
