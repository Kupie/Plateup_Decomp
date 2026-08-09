using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200001D RID: 29
	public class AllowCollisionsAtNight : RestaurantSystem
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00003F70 File Offset: 0x00002170
		protected override void OnUpdate()
		{
			bool flag = base.HasSingleton<SIsNightTime>();
			bool flag2 = base.HasSingleton<AllowCollisionsAtNight.SCollisionsAllowed>();
			if (flag == flag2)
			{
				return;
			}
			if (flag)
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(AllowCollisionsAtNight.SCollisionsAllowed) });
				base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
				{
					Type = ViewType.AllowPlayerCollisions
				});
				return;
			}
			base.EntityManager.DestroyEntity(this._SingletonEntityQuery_SCollisionsAllowed_4.GetSingletonEntity());
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004048 File Offset: 0x00002248
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCollisionsAllowed_4 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<AllowCollisionsAtNight.SCollisionsAllowed>() });
		}

		// Token: 0x04000035 RID: 53
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCollisionsAllowed_4;

		// Token: 0x0200001E RID: 30
		public struct SCollisionsAllowed : IComponentData
		{
		}
	}
}
