using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200011F RID: 287
	public class CreateEndgameStatsEntity : GameOverSystem
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x00010E18 File Offset: 0x0000F018
		protected override void Initialise()
		{
			base.Initialise();
			this.Unlocks = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionUnlock) });
			this.UnlockOptions = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionOption) });
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00010E7C File Offset: 0x0000F07C
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SEndgameStats>())
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SEndgameStats),
				typeof(CSceneChangeData),
				typeof(CEndgameUnlock)
			});
			int num = 0;
			Entity singletonEntity = this._SingletonEntityQuery_SLayout_26.GetSingletonEntity();
			if (base.HasComponent<CFranchiseTier>(singletonEntity))
			{
				num = base.GetComponent<CFranchiseTier>(singletonEntity).Tier;
			}
			int day = this._SingletonEntityQuery_SDay_27.GetSingleton<SDay>().Day;
			bool flag = base.Has<SIsNightTime>();
			string text = "Restaurant";
			if (base.HasSingleton<CRenameRestaurant>())
			{
				text = this._SingletonEntityQuery_CRenameRestaurant_28.GetSingleton<CRenameRestaurant>().Name.Value;
			}
			base.Set<SEndgameStats>(new SEndgameStats
			{
				DayReached = day,
				IsFranchiseCreation = (day > ProgressionHelpers.FinalDay || (flag && day == ProgressionHelpers.FinalDay)),
				FranchiseTier = num,
				Name = text
			});
			SRunHeat srunHeat;
			if (base.Require<SRunHeat>(out srunHeat))
			{
				base.Set<SRunHeat>(entity, srunHeat);
			}
			DynamicBuffer<CEndgameUnlock> buffer = base.EntityManager.GetBuffer<CEndgameUnlock>(entity);
			using (NativeArray<CProgressionUnlock> nativeArray = this.Unlocks.ToComponentDataArray<CProgressionUnlock>(Allocator.Temp))
			{
				foreach (CProgressionUnlock cprogressionUnlock in nativeArray)
				{
					buffer.Add(new CEndgameUnlock
					{
						UnlockID = cprogressionUnlock.ID,
						FromFranchise = cprogressionUnlock.FromFranchise,
						Type = cprogressionUnlock.Type
					});
				}
				if (!this.UnlockOptions.IsEmpty)
				{
					CProgressionOption cprogressionOption = this.UnlockOptions.First<CProgressionOption>();
					ICard card;
					if (base.Data.TryGet<ICard>(cprogressionOption.ID, out card, true))
					{
						buffer.Add(new CEndgameUnlock
						{
							UnlockID = cprogressionOption.ID,
							FromFranchise = cprogressionOption.FromFranchise,
							Type = card.CardType
						});
					}
				}
				Entity entity2;
				if (base.RequireEntity<SSelectedLocation>(out entity2))
				{
					base.Set<CSceneChangeData>(entity2);
				}
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00011218 File Offset: 0x0000F418
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SLayout_26 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SLayout>() });
			this._SingletonEntityQuery_SDay_27 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
			this._SingletonEntityQuery_CRenameRestaurant_28 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<CRenameRestaurant>() });
		}

		// Token: 0x040002B0 RID: 688
		private EntityQuery Unlocks;

		// Token: 0x040002B1 RID: 689
		private EntityQuery UnlockOptions;

		// Token: 0x040002B2 RID: 690
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SLayout_26;

		// Token: 0x040002B3 RID: 691
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_27;

		// Token: 0x040002B4 RID: 692
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_CRenameRestaurant_28;
	}
}
