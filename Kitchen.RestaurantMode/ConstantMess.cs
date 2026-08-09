using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000241 RID: 577
	public class ConstantMess : DaySystem
	{
		// Token: 0x060006F1 RID: 1777 RVA: 0x000225E0 File Offset: 0x000207E0
		protected override void OnUpdate()
		{
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickConstantMess))
			{
				return;
			}
			ConstantMess.STimeTracker orCreate = base.GetOrCreate<ConstantMess.STimeTracker>();
			float totalTime = base.Time.TotalTime;
			if (totalTime - orCreate.LastTime < 5f)
			{
				return;
			}
			orCreate.LastTime = totalTime;
			base.Set<ConstantMess.STimeTracker>(orCreate);
			Bounds bounds = base.Bounds;
			Vector3 vector = bounds.center + new Vector3(bounds.extents.x * (float)global::UnityEngine.Random.Range(-1, 1), 0f, bounds.extents.z * (float)global::UnityEngine.Random.Range(-1, 1));
			vector.y = 0f;
			Entity entity = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(vector));
			base.EntityManager.AddComponentData<CMessRequest>(entity, new CMessRequest
			{
				ID = AssetReference.CustomerMess
			});
			CSoundEvent.Create(base.EntityManager, SoundEvent.MessCreated);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00007FC9 File Offset: 0x000061C9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000587 RID: 1415
		private const float TimeBetween = 5f;

		// Token: 0x02000242 RID: 578
		private struct STimeTracker : IComponentData
		{
			// Token: 0x04000588 RID: 1416
			public float LastTime;
		}
	}
}
