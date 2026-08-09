using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000259 RID: 601
	public class SlowPlayersThroughDay : DaySystem
	{
		// Token: 0x06000732 RID: 1842 RVA: 0x000237BC File Offset: 0x000219BC
		protected override void OnUpdate()
		{
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickSlowPlayers))
			{
				return;
			}
			Entity entity = base.GetEntity<SlowPlayersThroughDay.SGlobalEffect>();
			if (!base.Has<CSlowPlayer>(entity))
			{
				base.EntityManager.AddComponent<CSlowPlayer>(entity);
			}
			if (!base.Has<CDestroyApplianceAtNight>(entity))
			{
				base.EntityManager.AddComponent<CDestroyApplianceAtNight>(entity);
			}
			if (!base.Has<CPosition>(entity))
			{
				base.EntityManager.AddComponent<CPosition>(entity);
			}
			STime stime;
			base.Require<STime>(out stime);
			CSlowPlayer cslowPlayer = new CSlowPlayer
			{
				Radius = 9999f,
				Factor = 1f + -0.5f * stime.TimeOfDay
			};
			base.Set<CSlowPlayer>(entity, cslowPlayer);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00007FC9 File Offset: 0x000061C9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040005C3 RID: 1475
		private const float StartFactor = 1f;

		// Token: 0x040005C4 RID: 1476
		private const float FinalFactor = 0.5f;

		// Token: 0x0200025A RID: 602
		private struct SGlobalEffect : IComponentData
		{
		}
	}
}
