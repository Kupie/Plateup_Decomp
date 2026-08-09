using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000462 RID: 1122
	[UpdateInGroup(typeof(ApplyStateChangeEffectsGroup), OrderLast = true)]
	public class ClearStatusChangeMarker : GameSystemBase
	{
		// Token: 0x06000C70 RID: 3184 RVA: 0x00034627 File Offset: 0x00032827
		protected override void Initialise()
		{
			base.Initialise();
			this.ClearQuery = base.GetEntityQuery(new ComponentType[] { typeof(CGroupStateChanged) });
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00034658 File Offset: 0x00032858
		protected override void OnUpdate()
		{
			base.EntityManager.RemoveComponent<CGroupStateChanged>(this.ClearQuery);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000BAD RID: 2989
		private EntityQuery ClearQuery;
	}
}
