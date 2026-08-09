using System;
using Platforms;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000136 RID: 310
	public class EndDemo : RestaurantSystem
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00012BDD File Offset: 0x00010DDD
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SDay>();
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00012BEC File Offset: 0x00010DEC
		protected override void OnUpdate()
		{
			if (!PlatformSettings.IsDemoMode)
			{
				return;
			}
			if (base.HasSingleton<SGameOver>())
			{
				return;
			}
			if (this._SingletonEntityQuery_SDay_34.GetSingleton<SDay>().Day >= 7)
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(SGameOver) });
				base.EntityManager.SetComponentData<SGameOver>(entity, new SGameOver
				{
					Reason = LossReason.Demo
				});
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00012CA4 File Offset: 0x00010EA4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SDay_34 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
		}

		// Token: 0x040002D5 RID: 725
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_34;
	}
}
