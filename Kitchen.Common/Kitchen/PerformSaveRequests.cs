using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200039D RID: 925
	[UpdateInGroup(typeof(SimulationSystemGroup), OrderLast = true)]
	[UpdateAfter(typeof(EndSimulationEntityCommandBufferSystem))]
	public class PerformSaveRequests : GenericSystemBase
	{
		// Token: 0x06000A9C RID: 2716 RVA: 0x0002E578 File Offset: 0x0002C778
		protected override void Initialise()
		{
			base.Initialise();
			this.SaveRequests = base.GetEntityQuery(new ComponentType[] { typeof(CRequestSave) });
			this.SaveBlockers = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[]
			{
				typeof(SPerformSceneTransition),
				typeof(CSceneFirstFrame)
			}) });
			base.RequireForUpdate(this.SaveRequests);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0002E618 File Offset: 0x0002C818
		protected override void OnUpdate()
		{
			if (!this.SaveBlockers.IsEmpty)
			{
				return;
			}
			base.EntityManager.AddComponent<CDoNotPersist>(this.SaveRequests);
			Entity entity = this.SaveRequests.First();
			ref CRequestSave ptr = this.SaveRequests.First<CRequestSave>();
			EntityContext entityContext = new EntityContext(base.World.EntityManager);
			switch (ptr.SaveType)
			{
			case SaveType.Auto:
				Persistence.Progress.Save(base.World.EntityManager);
				break;
			case SaveType.AutoFull:
				Persistence.FullWorld.Save(base.World.EntityManager, entityContext.Get<SSelectedLocation>().Selected.Slot);
				break;
			}
			base.EntityManager.DestroyEntity(entity);
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000966 RID: 2406
		private EntityQuery SaveRequests;

		// Token: 0x04000967 RID: 2407
		private EntityQuery SaveBlockers;
	}
}
