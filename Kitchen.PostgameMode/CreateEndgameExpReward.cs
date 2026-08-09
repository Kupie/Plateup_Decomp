using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000006 RID: 6
	[UpdateAfter(typeof(CreateNewspaperItem))]
	[UpdateAfter(typeof(CreateCardList))]
	public class CreateEndgameExpReward : PostgameInitialisationSystem
	{
		// Token: 0x06000009 RID: 9 RVA: 0x000025C1 File Offset: 0x000007C1
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SEndgameStats>();
			base.RequireSingletonForUpdate<SPlayerLevel>();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000025D8 File Offset: 0x000007D8
		protected override void OnUpdate()
		{
			if (base.HasSingleton<CreateEndgameExpReward.SEndgameExpRewarded>())
			{
				return;
			}
			Entity singletonEntity = this._SingletonEntityQuery_SEndgameStats_4.GetSingletonEntity();
			SEndgameStats singleton = this._SingletonEntityQuery_SEndgameStats_4.GetSingleton<SEndgameStats>();
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CreateEndgameExpReward.SEndgameExpRewarded),
				typeof(CExpChange)
			});
			if (!singleton.IsExpGrant)
			{
				base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
				{
					Type = ViewType.MultiplayerGrantExp
				});
			}
			SPlayerLevel singleton2 = this._SingletonEntityQuery_SPlayerLevel_5.GetSingleton<SPlayerLevel>();
			CExpChange cexpChange = new CExpChange
			{
				Old = singleton2,
				ExpIdentifier = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue)
			};
			DynamicBuffer<CEndgameUnlock> buffer = base.GetBuffer<CEndgameUnlock>(singletonEntity);
			int num = singleton.ExpGrant;
			float num2 = 1f;
			foreach (CEndgameUnlock cendgameUnlock in buffer)
			{
				GameDataObject gameDataObject;
				if (!cendgameUnlock.FromFranchise && base.Data.TryGet<GameDataObject>(cendgameUnlock.UnlockID, out gameDataObject, true))
				{
					ICard card = gameDataObject as ICard;
					if (card != null)
					{
						num = (int)(num + card.ExpReward);
					}
					Contract contract = gameDataObject as Contract;
					if (contract != null)
					{
						num2 += contract.ExperienceMultiplier - 1f;
					}
					UnlockCard unlockCard = gameDataObject as UnlockCard;
					if (unlockCard != null && unlockCard.ExpMult > 0f)
					{
						num2 += unlockCard.ExpMult.AsMultiplier();
					}
				}
			}
			num = Mathf.RoundToInt(num2 * (float)num);
			(ref singleton2).AdvanceByExp(num);
			cexpChange.New = singleton2;
			cexpChange.ExpGranted = num;
			base.EntityManager.SetComponentData<CExpChange>(entity, cexpChange);
			SRunHeat orDefault = base.GetOrDefault<SRunHeat>();
			if (orDefault.Dish != 0)
			{
				base.EntityManager.AddComponentData<CHeatChange>(entity, new CHeatChange
				{
					Dish = orDefault.Dish,
					Level = orDefault.Level
				});
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002914 File Offset: 0x00000B14
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SEndgameStats_4 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
			this._SingletonEntityQuery_SPlayerLevel_5 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPlayerLevel>() });
		}

		// Token: 0x04000008 RID: 8
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_4;

		// Token: 0x04000009 RID: 9
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPlayerLevel_5;

		// Token: 0x02000007 RID: 7
		public struct SEndgameExpRewarded : IComponentData
		{
		}
	}
}
