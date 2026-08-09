using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000C RID: 12
	public class ManagePedestalState : FranchiseBuilderSystem
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002AFC File Offset: 0x00000CFC
		protected override void Initialise()
		{
			base.Initialise();
			this.Pedestals = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CCardPedestal),
				typeof(CItemHolder)
			});
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002B50 File Offset: 0x00000D50
		protected override void OnUpdate()
		{
			NativeArray<Entity> nativeArray = this.Pedestals.ToEntityArray(Allocator.Temp);
			NativeArray<CCardPedestal> nativeArray2 = this.Pedestals.ToComponentDataArray<CCardPedestal>(Allocator.Temp);
			NativeArray<CEndgameUnlock> nativeArray3 = base.GetBuffer<CEndgameUnlock>(this._SingletonEntityQuery_SEndgameStats_1.GetSingletonEntity()).ToNativeArray(Allocator.Temp);
			int num = nativeArray2.Count((CCardPedestal p) => p.IsSelected && !p.IsForcedCard);
			for (int i = 0; i < nativeArray2.Length; i++)
			{
				CCardPedestal ccardPedestal = nativeArray2[i];
				ccardPedestal.BlockedBy = 0;
				ccardPedestal.UntoggleableTooManyCards = false;
				nativeArray2[i] = ccardPedestal;
			}
			int j = 0;
			while (j < nativeArray.Length)
			{
				Entity entity = nativeArray[j];
				CCardPedestal ccardPedestal2 = nativeArray2[j];
				if (num >= 3)
				{
					ccardPedestal2.UntoggleableTooManyCards = !ccardPedestal2.IsSelected;
				}
				else
				{
					ccardPedestal2.UntoggleableTooManyCards = false;
				}
				if (ccardPedestal2.IsSelected)
				{
					goto IL_02D8;
				}
				Unlock unlock;
				if (base.Data.TryGet<Unlock>(ccardPedestal2.CardID, out unlock, true))
				{
					List<Unlock> requires = unlock.Requires;
					ccardPedestal2.BlockedBy = 0;
					using (List<Unlock>.Enumerator enumerator = requires.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Unlock unlock2 = enumerator.Current;
							if (!(from p in nativeArray3
								where !CreateCardSelectors.ShouldCreateSelector(p)
								select p into c
								select c.UnlockID).Contains(unlock2.ID))
							{
								if (!(from p in nativeArray2
									where p.IsSelected
									select p into c
									select c.CardID).Contains(unlock2.ID))
								{
									ccardPedestal2.BlockedBy = unlock2.ID;
									break;
								}
							}
						}
						goto IL_03A2;
					}
					goto IL_02D8;
				}
				IL_03A2:
				base.SetComponent<CCardPedestal>(entity, ccardPedestal2);
				j++;
				continue;
				IL_02D8:
				foreach (CCardPedestal ccardPedestal3 in nativeArray2)
				{
					Unlock unlock3;
					if (ccardPedestal3.IsSelected && base.Data.TryGet<Unlock>(ccardPedestal3.CardID, out unlock3, true))
					{
						if (unlock3.Requires.Select((Unlock p) => p.ID).Contains(ccardPedestal2.CardID))
						{
							ccardPedestal2.BlockedBy = ccardPedestal3.CardID;
						}
					}
				}
				goto IL_03A2;
			}
			SClaimExpSelector sclaimExpSelector;
			if (base.TryGetSingleton<SClaimExpSelector>(out sclaimExpSelector))
			{
				sclaimExpSelector.ExpValue = nativeArray3.Sum(delegate(CEndgameUnlock c)
				{
					ICard card;
					if (!base.Data.TryGet<ICard>(c.UnlockID, out card, true))
					{
						return 0;
					}
					return (int)card.ExpReward;
				});
				this._SingletonEntityQuery_SClaimExpSelector_2.SetSingleton<SClaimExpSelector>(sclaimExpSelector);
			}
			SCreateFranchiseSelector screateFranchiseSelector;
			if (base.TryGetSingleton<SCreateFranchiseSelector>(out screateFranchiseSelector))
			{
				screateFranchiseSelector.CardCount = num;
				if (num == 3)
				{
					base.EntityManager.AddComponent<CSelectorEnabled>(screateFranchiseSelector.Selector);
				}
				else
				{
					base.EntityManager.RemoveComponent<CSelectorEnabled>(screateFranchiseSelector.Selector);
				}
				this._SingletonEntityQuery_SCreateFranchiseSelector_3.SetSingleton<SCreateFranchiseSelector>(screateFranchiseSelector);
			}
			nativeArray.Dispose();
			nativeArray2.Dispose();
			nativeArray3.Dispose();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003084 File Offset: 0x00001284
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SEndgameStats_1 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
			this._SingletonEntityQuery_SClaimExpSelector_2 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SClaimExpSelector>() });
			this._SingletonEntityQuery_SCreateFranchiseSelector_3 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SCreateFranchiseSelector>() });
		}

		// Token: 0x04000023 RID: 35
		private EntityQuery Pedestals;

		// Token: 0x04000024 RID: 36
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_1;

		// Token: 0x04000025 RID: 37
		private EntityQuery _SingletonEntityQuery_SClaimExpSelector_2;

		// Token: 0x04000026 RID: 38
		private EntityQuery _SingletonEntityQuery_SCreateFranchiseSelector_3;
	}
}
