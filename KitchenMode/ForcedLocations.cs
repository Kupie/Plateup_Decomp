using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000441 RID: 1089
	public class ForcedLocations : AssignmentSystem
	{
		// Token: 0x06000C0B RID: 3083 RVA: 0x0003219D File Offset: 0x0003039D
		protected override void Initialise()
		{
			base.Initialise();
			this.WaitingGroups = base.GetEntityQuery(new ComponentType[] { typeof(CWaitingGroup) });
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x000321D0 File Offset: 0x000303D0
		protected override void OnUpdate()
		{
			using (NativeArray<CWaitingGroup> nativeArray = this.WaitingGroups.ToComponentDataArray<CWaitingGroup>(Allocator.Temp))
			{
				foreach (CWaitingGroup cwaitingGroup in nativeArray)
				{
					CTableSet ctableSet;
					if (!(cwaitingGroup.ForceLocation == default(Entity)) && base.Require<CTableSet>(cwaitingGroup.ForceLocation, out ctableSet))
					{
						base.NewAssignment(new CAvailableAssignment
						{
							Entity = cwaitingGroup.ForceLocation,
							MaxCapacity = ctableSet.ChairCount,
							PrioritiseExactSize = base.Has<CTablePrioritiseCorrectGroups>(cwaitingGroup.ForceLocation),
							State = (ctableSet.IsWaitingTable ? GroupState.WaitingTable : GroupState.FullTable)
						});
					}
				}
			}
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x000322BC File Offset: 0x000304BC
		public override void Accept(CAvailableAssignment assignment, CWaitingGroup group, EntityContext ctx)
		{
			ctx.Set<COccupiedByGroup>(assignment.Entity, new COccupiedByGroup
			{
				Group = group
			});
			ctx.Set<CAssignedTable>(group, new CAssignedTable
			{
				Table = assignment.Entity
			});
			ctx.Add<CGroupGoingToTable>(group);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00032324 File Offset: 0x00030524
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B63 RID: 2915
		private EntityQuery WaitingGroups;
	}
}
