using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000255 RID: 597
	public class PlayersSwapPlacesRandomly : DaySystem
	{
		// Token: 0x0600072B RID: 1835 RVA: 0x00023538 File Offset: 0x00021738
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CPosition)
			}) });
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x000235A4 File Offset: 0x000217A4
		protected override void OnUpdate()
		{
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickPlayersSwapPlacesRandomly))
			{
				return;
			}
			PlayersSwapPlacesRandomly.STimeTracker orCreate = base.GetOrCreate<PlayersSwapPlacesRandomly.STimeTracker>();
			float totalTime = base.Time.TotalTime;
			if (totalTime - orCreate.LastTime < orCreate.Delay)
			{
				return;
			}
			orCreate.LastTime = totalTime;
			orCreate.Delay = global::UnityEngine.Random.Range(0.75f, 1.5f) * 25f;
			base.Set<PlayersSwapPlacesRandomly.STimeTracker>(orCreate);
			using (NativeArray<Entity> nativeArray = this.Players.ToEntityArray(Allocator.Temp))
			{
				if (nativeArray.Length >= 2)
				{
					int num = global::UnityEngine.Random.Range(0, nativeArray.Length);
					int num2 = (num + global::UnityEngine.Random.Range(1, nativeArray.Length - 1)) % nativeArray.Length;
					CPosition component = base.GetComponent<CPosition>(nativeArray[num]);
					CPosition component2 = base.GetComponent<CPosition>(nativeArray[num2]);
					component.ForceSnap = true;
					component2.ForceSnap = true;
					base.Set<CPosition>(nativeArray[num], component2);
					base.Set<CPosition>(nativeArray[num2], component);
				}
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00007FC9 File Offset: 0x000061C9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040005BD RID: 1469
		private const float TimeBetween = 25f;

		// Token: 0x040005BE RID: 1470
		private EntityQuery Players;

		// Token: 0x02000256 RID: 598
		private struct STimeTracker : IComponentData
		{
			// Token: 0x040005BF RID: 1471
			public float LastTime;

			// Token: 0x040005C0 RID: 1472
			public float Delay;
		}
	}
}
