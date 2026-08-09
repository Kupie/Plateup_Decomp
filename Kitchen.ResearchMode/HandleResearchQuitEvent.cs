using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000005 RID: 5
	public class HandleResearchQuitEvent : ResearchSystem
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002476 File Offset: 0x00000676
		protected override void Initialise()
		{
			base.Initialise();
			this.Quits = base.GetEntityQuery(new ComponentType[] { typeof(CRequestQuitEvent) });
			base.RequireForUpdate(this.Quits);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000024B4 File Offset: 0x000006B4
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Quits);
			base.StartSceneTransition(SceneType.Franchise);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000024E4 File Offset: 0x000006E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000002 RID: 2
		private EntityQuery Quits;
	}
}
