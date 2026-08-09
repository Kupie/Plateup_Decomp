using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004C4 RID: 1220
	[UpdateInGroup(typeof(ViewSystemsGroup))]
	[UpdateBefore(typeof(AddNewViews))]
	public class CleanEvents : GenericSystemBase
	{
		// Token: 0x06000DE7 RID: 3559 RVA: 0x0003C5DC File Offset: 0x0003A7DC
		protected override void Initialise()
		{
			this.ViewedEvents = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[]
			{
				typeof(CSoundEvent),
				typeof(CAchievementUnlockEvent)
			}).All(new ComponentType[] { typeof(CLinkedView) }) });
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0003C660 File Offset: 0x0003A860
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.ViewedEvents);
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000C54 RID: 3156
		private EntityQuery ViewedEvents;
	}
}
