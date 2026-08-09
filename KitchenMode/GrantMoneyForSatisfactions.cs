using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000422 RID: 1058
	public class GrantMoneyForSatisfactions : PostResolveSatisfactionSystem
	{
		// Token: 0x06000BA0 RID: 2976 RVA: 0x00030437 File Offset: 0x0002E637
		protected override void Initialise()
		{
			base.Initialise();
			this.UnlockBoosts = base.GetEntityQuery(new ComponentType[] { typeof(CUnlockRewardBoost) });
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00030468 File Offset: 0x0002E668
		protected override void HandleSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref COrderAcceptance details)
		{
			EntityContext entityContext = base.EntityManager.Context();
			this.GrantReward(entityContext, details.Group, details.DeliveredItem, details.CreditDish, details.OrderedItem);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x000304A0 File Offset: 0x0002E6A0
		public void GrantReward(EntityContext ctx, Entity group, int item, int credit_dish, CItem ordered_item)
		{
			CPatience cpatience;
			base.Require<CPatience>(group, out cpatience);
			CCustomerSettings ccustomerSettings;
			base.Require<CCustomerSettings>(group, out ccustomerSettings);
			CGroupReward cgroupReward;
			base.Require<CGroupReward>(group, out cgroupReward);
			int flatFee = ccustomerSettings.Ordering.FlatFee;
			CommitCompletedGroups.AddEvent(ctx, group, 0, flatFee);
			cgroupReward.Amount += flatFee;
			if (ccustomerSettings.Ordering.IsOnlyFlatFee)
			{
				ctx.Set<CGroupReward>(group, cgroupReward);
				return;
			}
			Item item2;
			if ((!base.Data.TryGet<Item>(ordered_item.ID, out item2, false) || !item2.CanBeOrderedPiecemeal) && !base.Data.TryGet<Item>(item, out item2, false))
			{
				return;
			}
			int num = 0;
			int num2 = item2.Reward;
			ItemGroup itemGroup = item2 as ItemGroup;
			if (itemGroup != null && itemGroup.Rewards != null)
			{
				foreach (int num3 in ordered_item.Items)
				{
					foreach (ItemGroup.ItemReward itemReward in itemGroup.Rewards)
					{
						if (itemReward.Item.ID == num3)
						{
							num2 += itemReward.RewardAmount;
							break;
						}
					}
				}
			}
			using (NativeArray<CUnlockRewardBoost> nativeArray = this.UnlockBoosts.ToComponentDataArray<CUnlockRewardBoost>(Allocator.Temp))
			{
				foreach (CUnlockRewardBoost cunlockRewardBoost in nativeArray)
				{
					if (cunlockRewardBoost.ItemID == ordered_item.ID)
					{
						num2 += cunlockRewardBoost.Amount;
					}
				}
				if (base.GetOrCreate<SGlobalStatusList>().Has(RestaurantStatus.PayBasedOnPatience) && cpatience.StartTime != 0f)
				{
					num2 = Mathf.CeilToInt((float)num2 * (cpatience.RemainingTime / cpatience.StartTime));
				}
				num += num2;
				CommitCompletedGroups.AddEvent(ctx, group, credit_dish, num);
				num += ccustomerSettings.Ordering.BonusPerDelivery;
				CommitCompletedGroups.AddEvent(ctx, group, 0, ccustomerSettings.Ordering.BonusPerDelivery);
				cgroupReward.Amount += num;
				ctx.Set<CGroupReward>(group, cgroupReward);
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x000300E9 File Offset: 0x0002E2E9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B18 RID: 2840
		private EntityQuery UnlockBoosts;
	}
}
