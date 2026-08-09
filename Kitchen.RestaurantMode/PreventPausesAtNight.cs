using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000096 RID: 150
	public class PreventPausesAtNight : RestaurantSystem
	{
		// Token: 0x060001EF RID: 495 RVA: 0x00009D24 File Offset: 0x00007F24
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<PreventPausesAtNight.SPreventNightPause>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(PreventPausesAtNight.SPreventNightPause) });
			}
			Entity singletonEntity = this._SingletonEntityQuery_SPreventNightPause_17.GetSingletonEntity();
			bool flag = base.HasSingleton<SIsNightTime>();
			if (flag && !base.HasComponent<CGamePauseBlock>(singletonEntity))
			{
				base.EntityManager.AddComponent<CGamePauseBlock>(singletonEntity);
				return;
			}
			if (!flag && base.HasComponent<CGamePauseBlock>(singletonEntity))
			{
				base.EntityManager.RemoveComponent<CGamePauseBlock>(singletonEntity);
			}
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00009E06 File Offset: 0x00008006
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SPreventNightPause_17 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<PreventPausesAtNight.SPreventNightPause>() });
		}

		// Token: 0x0400015C RID: 348
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPreventNightPause_17;

		// Token: 0x02000097 RID: 151
		private struct SPreventNightPause : IComponentData
		{
		}
	}
}
