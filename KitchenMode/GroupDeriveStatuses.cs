using System;
using System.Collections.Generic;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000463 RID: 1123
	[UpdateInGroup(typeof(ApplyStateChangeEffectsGroup))]
	public class GroupDeriveStatuses : GameSystemBase
	{
		// Token: 0x06000C74 RID: 3188 RVA: 0x0003467C File Offset: 0x0003287C
		private EntityQuery QueryFor<T>() where T : IComponentData
		{
			if (this.TypeQueries == null)
			{
				this.TypeQueries = new Dictionary<Type, EntityQuery>();
			}
			if (!this.TypeQueries.ContainsKey(typeof(T)))
			{
				this.TypeQueries[typeof(T)] = base.GetEntityQuery(new ComponentType[] { typeof(T) });
			}
			return this.TypeQueries[typeof(T)];
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00034700 File Offset: 0x00032900
		private void ClearStatus<T>() where T : IComponentData
		{
			base.EntityManager.RemoveComponent<T>(this.QueryFor<T>());
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00034724 File Offset: 0x00032924
		private void AddStatus<T1, T2>() where T1 : IGroupStatus where T2 : IComponentData
		{
			base.EntityManager.AddComponent<T2>(this.QueryFor<T1>());
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00034748 File Offset: 0x00032948
		protected override void OnUpdate()
		{
			this.ClearStatus<CGroupPhaseQueue>();
			this.ClearStatus<CGroupPhaseOrder>();
			this.ClearStatus<CGroupPhaseFood>();
			this.ClearStatus<CAtTable>();
			this.AddStatus<CGroupArrive, CGroupPhaseQueue>();
			this.AddStatus<CGroupQueue, CGroupPhaseQueue>();
			this.AddStatus<CGroupWait, CGroupPhaseQueue>();
			this.AddStatus<CGroupWaitingForTable, CGroupPhaseQueue>();
			this.AddStatus<CGroupAtWaitingTable, CGroupPhaseQueue>();
			this.AddStatus<CGroupChoosingOrder, CGroupPhaseOrder>();
			this.AddStatus<CGroupReadyToOrder, CGroupPhaseOrder>();
			this.AddStatus<CGroupAwaitingExtra, CGroupPhaseOrder>();
			this.AddStatus<CGroupAwaitingOrder, CGroupPhaseFood>();
			this.AddStatus<CGroupEating, CGroupPhaseFood>();
			this.AddStatus<CGroupChoosingOrder, CAtTable>();
			this.AddStatus<CGroupReadyToOrder, CAtTable>();
			this.AddStatus<CGroupAwaitingOrder, CAtTable>();
			this.AddStatus<CGroupAtWaitingTable, CAtTable>();
			this.AddStatus<CGroupAwaitingExtra, CAtTable>();
			this.AddStatus<CGroupEating, CAtTable>();
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000BAE RID: 2990
		private Dictionary<Type, EntityQuery> TypeQueries;
	}
}
