using System;
using KitchenData;
using Platforms;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200002F RID: 47
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class CreateEndOfDayPopup : StartOfNightSystem
	{
		// Token: 0x0600007A RID: 122 RVA: 0x00004D47 File Offset: 0x00002F47
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[] { typeof(CPlayer) });
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004D78 File Offset: 0x00002F78
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SIsRestartedDay>())
			{
				return;
			}
			if (this._SingletonEntityQuery_SDay_8.GetSingleton<SDay>().Day == 0)
			{
				return;
			}
			SMoney singleton = this._SingletonEntityQuery_SMoney_9.GetSingleton<SMoney>();
			int oldAmount = this._SingletonEntityQuery_SMoneyEarningsTracker_10.GetSingleton<SMoneyEarningsTracker>().OldAmount;
			int num = singleton - oldAmount;
			float num2 = DifficultyHelpers.MoneyRewardPlayerModifier(this.Players.CalculateEntityCount());
			int num3 = Mathf.CeilToInt((float)num * (num2 - 1f));
			singleton.Amount += num3;
			if (num3 != 0)
			{
				MoneyTracker.AddEvent(new EntityContext(base.EntityManager), -1289299678, num3);
			}
			if (base.HasStatus(RestaurantStatus.HeatHasRent))
			{
				int num4 = -base.TileManager.InteriorTileCount() / 10;
				singleton.Amount += num4;
				MoneyTracker.AddEvent(new EntityContext(base.EntityManager), 297587718, num4);
			}
			if (base.HasStatus(RestaurantStatus.HeatLessMoney) && num > 0)
			{
				float num5 = -0.25f;
				int num6 = Mathf.FloorToInt((float)num * num5);
				singleton.Amount += num6;
				MoneyTracker.AddEvent(new EntityContext(base.EntityManager), 676910405, num6);
			}
			base.Set<SMoney>(singleton);
			if (PlatformSettings.IsDemoMode && this._SingletonEntityQuery_SDay_8.GetSingleton<SDay>().Day >= 6)
			{
				base.PopupUtilities.RequestManagedPopup(PopupType.EndDemoPopup);
				return;
			}
			base.PopupUtilities.RequestManagedPopup<CPopupEndDayData>(PopupType.EndDayPopup, new CPopupEndDayData
			{
				Base = num,
				PlayerBonus = num3
			});
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004FA4 File Offset: 0x000031A4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SDay_8 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
			this._SingletonEntityQuery_SMoney_9 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			this._SingletonEntityQuery_SMoneyEarningsTracker_10 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoneyEarningsTracker>() });
		}

		// Token: 0x04000060 RID: 96
		private EntityQuery Players;

		// Token: 0x04000061 RID: 97
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_8;

		// Token: 0x04000062 RID: 98
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoney_9;

		// Token: 0x04000063 RID: 99
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoneyEarningsTracker_10;
	}
}
