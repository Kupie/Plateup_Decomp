using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000137 RID: 311
	public class HandleRestaurantQuitEvent : RestaurantSystem
	{
		// Token: 0x06000413 RID: 1043 RVA: 0x00012CD2 File Offset: 0x00010ED2
		protected override void Initialise()
		{
			base.Initialise();
			this.Quits = base.GetEntityQuery(new ComponentType[] { typeof(CRequestQuitEvent) });
			base.RequireForUpdate(this.Quits);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00012D10 File Offset: 0x00010F10
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Quits);
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(SGameOver) });
			base.EntityManager.SetComponentData<SGameOver>(entity, new SGameOver
			{
				Reason = LossReason.Quitting
			});
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040002D6 RID: 726
		private EntityQuery Quits;
	}
}
