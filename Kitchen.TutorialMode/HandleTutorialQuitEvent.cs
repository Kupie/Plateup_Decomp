using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000005 RID: 5
	public class HandleTutorialQuitEvent : TutorialSystem
	{
		// Token: 0x0600000D RID: 13 RVA: 0x0000287E File Offset: 0x00000A7E
		protected override void Initialise()
		{
			base.Initialise();
			this.Quits = base.GetEntityQuery(new ComponentType[] { typeof(CRequestQuitEvent) });
			base.RequireForUpdate(this.Quits);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000028BC File Offset: 0x00000ABC
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Quits);
			base.StartSceneTransition(SceneType.Franchise);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000028EC File Offset: 0x00000AEC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000004 RID: 4
		private EntityQuery Quits;
	}
}
