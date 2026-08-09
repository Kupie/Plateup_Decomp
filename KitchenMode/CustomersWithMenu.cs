using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000453 RID: 1107
	[UpdateBefore(typeof(ForcedLocations))]
	public class CustomersWithMenu : WaitingGroupSystem
	{
		// Token: 0x06000C3C RID: 3132 RVA: 0x00033AC0 File Offset: 0x00031CC0
		protected override void Initialise()
		{
			base.Initialise();
			this.MenusQuery = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CAssignedMenu) }) });
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00033B14 File Offset: 0x00031D14
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.MenusQuery.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					CAssignedMenu cassignedMenu;
					CMenu cmenu;
					CHeldBy cheldBy;
					CPartOfTableSet cpartOfTableSet;
					CTableSet ctableSet;
					CPatience cpatience;
					DynamicBuffer<CGroupMember> dynamicBuffer;
					if (base.Require<CAssignedMenu>(entity, out cassignedMenu) && base.Require<CMenu>(cassignedMenu, out cmenu) && base.Require<CHeldBy>(cassignedMenu, out cheldBy) && base.Require<CPartOfTableSet>(cheldBy, out cpartOfTableSet) && base.Require<CTableSet>(cpartOfTableSet, out ctableSet) && !ctableSet.IsWaitingTable && !base.Has<COccupiedByGroup>(cpartOfTableSet) && base.Require<CPatience>(entity, out cpatience) && base.RequireBuffer<CGroupMember>(entity, out dynamicBuffer))
					{
						base.NewGroup(new CWaitingGroup
						{
							Group = entity,
							MemberCount = dynamicBuffer.Length,
							State = GroupState.HostStand,
							IsUrgent = (cpatience.RemainingTime < 0.1f),
							PatienceRemaining = cpatience.RemainingTime,
							ForceLocation = cpartOfTableSet
						});
					}
				}
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0003382C File Offset: 0x00031A2C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B8B RID: 2955
		private EntityQuery MenusQuery;
	}
}
