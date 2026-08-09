using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000444 RID: 1092
	[UpdateInGroup(typeof(CustomerAssignmentGroup), OrderFirst = true)]
	public class ClearAssignments : GameSystemBase
	{
		// Token: 0x06000C1A RID: 3098 RVA: 0x000326CC File Offset: 0x000308CC
		protected override void Initialise()
		{
			base.Initialise();
			this.Assignments = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[]
			{
				typeof(CAvailableAssignment),
				typeof(CWaitingGroup)
			}) });
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x00032738 File Offset: 0x00030938
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Assignments);
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B66 RID: 2918
		private EntityQuery Assignments;
	}
}
