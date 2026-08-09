using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000016 RID: 22
	public class HandleFranchiseQuitEvent : FranchiseBuilderSystem
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00003BDE File Offset: 0x00001DDE
		protected override void Initialise()
		{
			base.Initialise();
			this.Quits = base.GetEntityQuery(new ComponentType[] { typeof(CRequestQuitEvent) });
			base.RequireForUpdate(this.Quits);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003C1C File Offset: 0x00001E1C
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Quits);
			base.StartSceneTransition(SceneType.Franchise);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003189 File Offset: 0x00001389
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000038 RID: 56
		private EntityQuery Quits;
	}
}
