using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000045 RID: 69
	[UpdateInGroup(typeof(TableUpdatesGroup))]
	public class ManageStartDayWarnings : RestaurantSystem
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00005FCC File Offset: 0x000041CC
		protected override void Initialise()
		{
			base.Initialise();
			this.PreventStartDay = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[]
			{
				typeof(CPreventStartDayPost),
				typeof(CUnlockSelectPopupResult),
				typeof(CUnlockSelectPopup)
			}) });
			this.RequireRecalculation = base.GetEntityQuery(new ComponentType[] { typeof(CRequireStartDayWarningRecalculation) });
			this.TableSets = base.GetEntityQuery(new ComponentType[] { typeof(CTableSet) });
			this.Popups = base.GetEntityQuery(new ComponentType[] { typeof(CPopup) });
			this.CranePlayers = base.GetEntityQuery(new ComponentType[] { typeof(CIsCraneMode) });
			base.RequireSingletonForUpdate<SLargestTableSize>();
			base.RequireSingletonForUpdate<SStartDayWarnings>();
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000060F8 File Offset: 0x000042F8
		protected override void OnUpdate()
		{
			bool flag = base.HasStatus(RestaurantStatus.OneTableMax);
			SLargestTableSize singleton = this._SingletonEntityQuery_SLargestTableSize_13.GetSingleton<SLargestTableSize>();
			SStartDayWarnings singleton2 = this._SingletonEntityQuery_SStartDayWarnings_14.GetSingleton<SStartDayWarnings>();
			base.EntityManager.DestroyEntity(this.RequireRecalculation);
			CreateCustomerSchedule.SAnalysis orDefault = base.GetOrDefault<CreateCustomerSchedule.SAnalysis>();
			singleton2.PopupsOpen = WarningLevel.Error.If(!this.Popups.IsEmpty);
			singleton2.SellingRequiredAppliance = WarningLevel.Error.If(base.Has<CheckSellingRequiredAppliance.SWarning>() || base.Has<CheckSellingRequiredIngredient.SWarning>());
			singleton2.TableSize = WarningLevel.Error.If(singleton.LargestTableSize < orDefault.LargestGroupPossibility);
			singleton2.PlayersNotReady = WarningLevel.Error.If(!base.GetComponent<CPlayersReadyToStart>(this._SingletonEntityQuery_SStartDayWarnings_14.GetSingletonEntity()).Ready);
			singleton2.PostUnopened = WarningLevel.Error.If(!this.PreventStartDay.IsEmpty);
			int num = 0;
			using (NativeArray<CTableSet> nativeArray = this.TableSets.ToComponentDataArray<CTableSet>(Allocator.Temp))
			{
				if (flag)
				{
					foreach (CTableSet ctableSet in nativeArray)
					{
						if (!ctableSet.IsWaitingTable && ctableSet.ChairCount > 0)
						{
							num++;
						}
					}
				}
				singleton2.MoreThanOneTable = WarningLevel.Error.If(flag && num > 1);
				singleton2.PlayersInCraneMode = WarningLevel.Warning.If(!this.CranePlayers.IsEmpty);
				this._SingletonEntityQuery_SStartDayWarnings_15.SetSingleton<SStartDayWarnings>(singleton2);
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00006380 File Offset: 0x00004580
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SLargestTableSize_13 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SLargestTableSize>() });
			this._SingletonEntityQuery_SStartDayWarnings_14 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SStartDayWarnings>() });
			this._SingletonEntityQuery_SStartDayWarnings_15 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SStartDayWarnings>() });
		}

		// Token: 0x04000095 RID: 149
		private EntityQuery PreventStartDay;

		// Token: 0x04000096 RID: 150
		private EntityQuery RequireRecalculation;

		// Token: 0x04000097 RID: 151
		private EntityQuery TableSets;

		// Token: 0x04000098 RID: 152
		private EntityQuery Popups;

		// Token: 0x04000099 RID: 153
		private EntityQuery CranePlayers;

		// Token: 0x0400009A RID: 154
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SLargestTableSize_13;

		// Token: 0x0400009B RID: 155
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SStartDayWarnings_14;

		// Token: 0x0400009C RID: 156
		private EntityQuery _SingletonEntityQuery_SStartDayWarnings_15;
	}
}
