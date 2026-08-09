using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000117 RID: 279
	public class UpdateLoadoutStatus : FranchiseSystem
	{
		// Token: 0x0600032C RID: 812 RVA: 0x000136E4 File Offset: 0x000118E4
		protected override void OnUpdate()
		{
			SLoadoutStatus.RequiredActions requiredActions = SLoadoutStatus.RequiredActions.None;
			SSelectedLocation sselectedLocation;
			if (!base.TryGetSingleton<SSelectedLocation>(out sselectedLocation) || !sselectedLocation.Valid)
			{
				requiredActions |= SLoadoutStatus.RequiredActions.PickSaveSlot;
			}
			CItemLayoutMap citemLayoutMap;
			if (!base.GetComponentOfSingletonHolder<CItemLayoutMap, SSelectedLayoutPedestal>(out citemLayoutMap))
			{
				requiredActions |= SLoadoutStatus.RequiredActions.AddLayout;
			}
			SFranchiseSelector sfranchiseSelector;
			CSpeedrun cspeedrun;
			CDishChoice cdishChoice;
			if ((!base.Require<SFranchiseSelector>(out sfranchiseSelector) || !(sfranchiseSelector.SelectedFranchise != default(Entity)) || sfranchiseSelector.RequiresAdditionalBase) && !base.GetComponentOfSingletonHolder<CSpeedrun, SSelectedLayoutPedestal>(out cspeedrun) && (!base.GetComponentOfSingletonHolder<CDishChoice, SFixedDishPedestal>(out cdishChoice) || cdishChoice.Reason != FixedDishReason.Setting))
			{
				CDishChoice cdishChoice2;
				CFranchiseItem cfranchiseItem;
				if (!base.GetComponentOfSingletonHolder<CDishChoice, SDishPedestal>(out cdishChoice2))
				{
					requiredActions |= SLoadoutStatus.RequiredActions.AddDish;
				}
				else if (base.Require<CFranchiseItem>(sfranchiseSelector.SelectedFranchise, out cfranchiseItem))
				{
					foreach (int num in cfranchiseItem.Cards)
					{
						Dish dish;
						if (base.Data.TryGet<Dish>(num, out dish, false) && cdishChoice2.Dish == dish.ID)
						{
							requiredActions |= SLoadoutStatus.RequiredActions.DuplicateDishFranchise;
							break;
						}
					}
				}
			}
			this._SingletonEntityQuery_SLoadoutStatus_15.SetSingleton<SLoadoutStatus>(requiredActions);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000138B8 File Offset: 0x00011AB8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SLoadoutStatus_15 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SLoadoutStatus>() });
		}

		// Token: 0x040002DF RID: 735
		private EntityQuery _SingletonEntityQuery_SLoadoutStatus_15;
	}
}
