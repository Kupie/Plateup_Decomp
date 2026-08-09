using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000321 RID: 801
	[UpdateInGroup(typeof(EndOfFrameGroup), OrderFirst = true)]
	[UpdateBefore(typeof(ManageTransitions))]
	public class ClearSceneFirstFrames : GenericSystemBase
	{
		// Token: 0x060009A6 RID: 2470 RVA: 0x0002A85C File Offset: 0x00028A5C
		protected override void Initialise()
		{
			base.Initialise();
			this.FirstFrameMarkers = base.GetEntityQuery(new ComponentType[] { typeof(CSceneFirstFrame) });
			base.RequireForUpdate(this.FirstFrameMarkers);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0002A898 File Offset: 0x00028A98
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.FirstFrameMarkers);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400087F RID: 2175
		private EntityQuery FirstFrameMarkers;
	}
}
