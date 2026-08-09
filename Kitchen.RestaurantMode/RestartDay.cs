using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000BA RID: 186
	[UpdateInGroup(typeof(TimeManagementGroup))]
	[UpdateAfter(typeof(AdvanceTime))]
	public class RestartDay : RestaurantSystem
	{
		// Token: 0x06000274 RID: 628 RVA: 0x0000AF6F File Offset: 0x0000916F
		protected override void Initialise()
		{
			base.Initialise();
			this.RestartEvents = base.GetEntityQuery(new ComponentType[] { typeof(CRestartDayEvent) });
			base.RequireForUpdate(this.RestartEvents);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000AFAC File Offset: 0x000091AC
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.RestartEvents);
			base.TransitionUtilities.StartTransition(SceneType.LoadFullAutosave);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001A4 RID: 420
		private EntityQuery RestartEvents;
	}
}
