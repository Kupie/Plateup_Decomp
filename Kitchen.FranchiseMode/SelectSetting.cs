using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000D6 RID: 214
	public class SelectSetting : ItemInteractionSystem
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00003FE3 File Offset: 0x000021E3
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000E8E0 File Offset: 0x0000CAE0
		protected override void Initialise()
		{
			base.Initialise();
			this.SettingUpgrades = base.GetEntityQuery(new ComponentType[] { typeof(CSettingUpgrade) });
			this.HiddenSelectors = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CSettingSelector),
				typeof(CHideView)
			}) });
			this.VisibleSelectors = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CSettingSelector) }).None(new ComponentType[] { typeof(CHideView) }) });
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000E9D4 File Offset: 0x0000CBD4
		protected override bool BeforeRun()
		{
			this.Upgrades = this.SettingUpgrades.ToComponentDataArray<CSettingUpgrade>(Allocator.Temp);
			bool flag = this.Upgrades.Length > 1;
			if (flag)
			{
				base.EntityManager.RemoveComponent<CHideView>(this.HiddenSelectors);
				return flag;
			}
			base.EntityManager.AddComponent<CHideView>(this.VisibleSelectors);
			return flag;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000EA2D File Offset: 0x0000CC2D
		protected override void AfterRun()
		{
			this.Upgrades.Dispose();
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000EA3C File Offset: 0x0000CC3C
		protected override bool IsPossible(ref InteractionData data)
		{
			int num;
			return !SelectSetting.TryGetFranchiseSetting(base.EntityManager, out num) && base.Require<CSettingSelector>(data.Target, out this.Selector);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000EA74 File Offset: 0x0000CC74
		protected override void Perform(ref InteractionData data)
		{
			int num = ((data.Attempt.Type == InteractionType.Act) ? 1 : (-1));
			NativeArray<CSettingUpgrade> settings = this.Upgrades;
			Season season = Seasons.GetSeason();
			List<RestaurantSetting> list = GameData.Main.Get<RestaurantSetting>().Where(delegate(RestaurantSetting s)
			{
				using (NativeArray<CSettingUpgrade>.Enumerator enumerator = settings.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.SettingID == s.ID)
						{
							return true;
						}
					}
				}
				return s.FixedRunSeason != Season.Normal && s.FixedRunSeason == season;
			}).ToList<RestaurantSetting>();
			int num2 = -1;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].ID == this.Selector.SettingID)
				{
					num2 = i;
					break;
				}
			}
			int num3 = (list.Count + num2 + num) % list.Count;
			this.Selector.SettingID = list[num3].ID;
			Preferences.Set<int>(Pref.SettingLastChoice, this.Selector.SettingID);
			base.SetComponent<CSettingSelector>(data.Target, this.Selector);
			base.Set<HandleLayoutRequests.SLayoutRequest>(default(HandleLayoutRequests.SLayoutRequest));
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000EB6C File Offset: 0x0000CD6C
		public static bool TryGetFranchiseSetting(EntityContext ctx, out int setting_id)
		{
			setting_id = 0;
			SFranchiseSelector sfranchiseSelector;
			if (!ctx.Require<SFranchiseSelector>(out sfranchiseSelector))
			{
				return false;
			}
			CFranchiseItem cfranchiseItem;
			if (!ctx.Require<CFranchiseItem>(sfranchiseSelector.SelectedFranchise, out cfranchiseItem))
			{
				return false;
			}
			foreach (int num in cfranchiseItem.Cards)
			{
				Unlock unlock;
				if (GameData.Main.TryGet<Unlock>(num, out unlock, false) && unlock.ForceFranchiseSetting != null)
				{
					setting_id = unlock.ForceFranchiseSetting.ID;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x000040BC File Offset: 0x000022BC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000222 RID: 546
		private CSettingSelector Selector;

		// Token: 0x04000223 RID: 547
		private EntityQuery HiddenSelectors;

		// Token: 0x04000224 RID: 548
		private EntityQuery VisibleSelectors;

		// Token: 0x04000225 RID: 549
		private EntityQuery SettingUpgrades;

		// Token: 0x04000226 RID: 550
		private NativeArray<CSettingUpgrade> Upgrades;
	}
}
