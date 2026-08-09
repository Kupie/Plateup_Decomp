using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200023F RID: 575
	public class ConstantFires : DaySystem
	{
		// Token: 0x060006ED RID: 1773 RVA: 0x00022414 File Offset: 0x00020614
		protected override void Initialise()
		{
			base.Initialise();
			this.FlammableAppliances = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CAppliance),
				typeof(CIsInteractive)
			}).None(new ComponentType[]
			{
				typeof(CFireImmune),
				typeof(CApplianceTable),
				typeof(CApplianceChair),
				typeof(CIsOnFire)
			}) });
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000224E0 File Offset: 0x000206E0
		protected override void OnUpdate()
		{
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickRandomFires))
			{
				return;
			}
			ConstantFires.STimeTracker orCreate = base.GetOrCreate<ConstantFires.STimeTracker>();
			float totalTime = base.Time.TotalTime;
			if (totalTime - orCreate.LastTime < orCreate.Delay)
			{
				return;
			}
			orCreate.LastTime = totalTime;
			orCreate.Delay = global::UnityEngine.Random.Range(0.75f, 1.5f) * 25f;
			using (NativeArray<Entity> nativeArray = this.FlammableAppliances.ToEntityArray(Allocator.Temp))
			{
				nativeArray.ShuffleInPlace<Entity>();
				foreach (Entity entity in nativeArray)
				{
					CAppliance cappliance;
					if (base.Require<CAppliance>(entity, out cappliance) && cappliance.Layer == OccupancyLayer.Default)
					{
						base.EntityManager.AddComponent<CIsOnFire>(entity);
						base.Set<ConstantFires.STimeTracker>(orCreate);
						break;
					}
				}
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00007FC9 File Offset: 0x000061C9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000583 RID: 1411
		private const float TimeBetween = 25f;

		// Token: 0x04000584 RID: 1412
		private EntityQuery FlammableAppliances;

		// Token: 0x02000240 RID: 576
		private struct STimeTracker : IComponentData
		{
			// Token: 0x04000585 RID: 1413
			public float LastTime;

			// Token: 0x04000586 RID: 1414
			public float Delay;
		}
	}
}
