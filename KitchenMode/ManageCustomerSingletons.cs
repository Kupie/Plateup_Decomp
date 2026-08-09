using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006A6 RID: 1702
	[UpdateInGroup(typeof(GameTransitionsCreateGroup))]
	public class ManageCustomerSingletons : GameSystemBase
	{
		// Token: 0x0600134A RID: 4938 RVA: 0x00052FFC File Offset: 0x000511FC
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<SQueueMarker>())
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(SQueueMarker),
					typeof(CPatience)
				});
				base.EntityManager.AddBuffer<CQueue>(entity);
				base.EntityManager.AddBuffer<CAffectedBy>(entity);
			}
			if (!base.HasSingleton<SLargestTableSize>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SLargestTableSize) });
			}
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
