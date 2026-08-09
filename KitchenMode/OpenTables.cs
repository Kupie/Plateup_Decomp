using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000443 RID: 1091
	public class OpenTables : AssignmentSystem
	{
		// Token: 0x06000C15 RID: 3093 RVA: 0x000324F0 File Offset: 0x000306F0
		protected override void Initialise()
		{
			base.Initialise();
			this.FreeTablesQuery = base.GetEntityQuery(new EntityQueryDesc[]
			{
				new EntityQueryDesc
				{
					All = new ComponentType[] { typeof(CTableSet) },
					None = new ComponentType[] { typeof(COccupiedByGroup) }
				}
			});
			base.RequireForUpdate(this.FreeTablesQuery);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00032570 File Offset: 0x00030770
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.FreeTablesQuery.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					if (base.HasComponent<CTableReadyForCustomers>(entity) && !base.HasComponent<COccupiedByGroup>(entity))
					{
						bool isWaitingTable = base.GetComponent<CTableSet>(entity).IsWaitingTable;
						int length = base.GetBuffer<CTablePlace>(entity).Length;
						float attractiveness = base.GetComponent<CTableSetModifier>(entity).Attractiveness;
						base.NewAssignment(new CAvailableAssignment
						{
							Entity = entity,
							Attractiveness = attractiveness,
							MaxCapacity = length,
							PrioritiseExactSize = base.Has<CTablePrioritiseCorrectGroups>(entity),
							State = (isWaitingTable ? GroupState.WaitingTable : GroupState.FullTable)
						});
					}
				}
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0003266C File Offset: 0x0003086C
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

		// Token: 0x06000C19 RID: 3097 RVA: 0x00032324 File Offset: 0x00030524
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B65 RID: 2917
		private EntityQuery FreeTablesQuery;
	}
}
