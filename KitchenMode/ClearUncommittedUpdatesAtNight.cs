using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006BF RID: 1727
	public class ClearUncommittedUpdatesAtNight : GenericSystemBase
	{
		// Token: 0x0600136B RID: 4971 RVA: 0x00053853 File Offset: 0x00051A53
		protected override void Initialise()
		{
			base.Initialise();
			this.UncommittedEvents = base.GetEntityQuery(new ComponentType[] { typeof(CEventDependsOnGroup) });
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x00053884 File Offset: 0x00051A84
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<SIsNightFirstUpdate>())
			{
				return;
			}
			base.EntityManager.DestroyEntity(this.UncommittedEvents);
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x00009919 File Offset: 0x00007B19
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04001344 RID: 4932
		private EntityQuery UncommittedEvents;
	}
}
