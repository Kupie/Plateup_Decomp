using System;
using KitchenMods;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000BB RID: 187
	[UpdateAfter(typeof(AdvanceTime))]
	[UpdateInGroup(typeof(TimeManagementGroup))]
	public class StartNewDay : NightSystem
	{
		// Token: 0x06000278 RID: 632 RVA: 0x0000AFDC File Offset: 0x000091DC
		protected override void Initialise()
		{
			base.Initialise();
			this.CarriedAppliances = base.GetEntityQuery(new ComponentType[] { typeof(CHeldAppliance) });
			this.PreventStartDay = base.GetEntityQuery(new ComponentType[] { typeof(CPreventStartDayPost) });
			this.RequireRecalculation = base.GetEntityQuery(new ComponentType[] { typeof(CRequireStartDayWarningRecalculation) });
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000B068 File Offset: 0x00009268
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SGameOver>())
			{
				return;
			}
			if (base.Time.IsPaused)
			{
				return;
			}
			if (!this.RequireRecalculation.IsEmpty || !this.CarriedAppliances.IsEmpty || !this.PreventStartDay.IsEmpty)
			{
				return;
			}
			if (!base.HasSingleton<SStartDayWarnings>())
			{
				return;
			}
			SStartDayWarnings singleton = this._SingletonEntityQuery_SStartDayWarnings_18.GetSingleton<SStartDayWarnings>();
			if (!base.Has<StartNewDay.STriggerStartDay>())
			{
				if (singleton.TableSize.IsBlocking())
				{
					return;
				}
				if (singleton.PlayersNotReady.IsBlocking())
				{
					return;
				}
				if (singleton.MoreThanOneTable.IsBlocking())
				{
					return;
				}
			}
			if (singleton.PostUnopened.IsBlocking())
			{
				return;
			}
			if (ModPreload.IsModded && !base.HasSingleton<SModdedRun>())
			{
				base.Set<SModdedRun>();
			}
			base.Clear<StartNewDay.STriggerStartDay>();
			base.Clear<SStartDayWarnings>();
			if (!base.Has<SPracticeMode>())
			{
				EntityContext entityContext = new EntityContext(base.World.EntityManager);
				Persistence.FullWorld.Save(base.World.EntityManager, entityContext.Get<SSelectedLocation>().Selected.Slot);
			}
			this.BecomeDay();
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000B1E0 File Offset: 0x000093E0
		protected void BecomeDay()
		{
			int day = this._SingletonEntityQuery_SDay_19.GetSingleton<SDay>().Day;
			this._SingletonEntityQuery_SDay_20.SetSingleton<SDay>(new SDay
			{
				Day = day + 1
			});
			base.Set<SIsDayFirstUpdate>();
			base.Set<SIsDayTime>();
			base.Clear<SIsNightTime>();
			if (!base.HasSingleton<SPerformTableUpdate>())
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPerformTableUpdate) });
				base.EntityManager.SetComponentData<SPerformTableUpdate>(entity, new SPerformTableUpdate
				{
					EnforcePaths = true,
					PathingSource = SPerformTableUpdate.DefaultPathingSource
				});
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000B2E0 File Offset: 0x000094E0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SStartDayWarnings_18 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SStartDayWarnings>() });
			this._SingletonEntityQuery_SDay_19 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
			this._SingletonEntityQuery_SDay_20 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SDay>() });
		}

		// Token: 0x040001A5 RID: 421
		private EntityQuery CarriedAppliances;

		// Token: 0x040001A6 RID: 422
		private EntityQuery PreventStartDay;

		// Token: 0x040001A7 RID: 423
		private EntityQuery RequireRecalculation;

		// Token: 0x040001A8 RID: 424
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SStartDayWarnings_18;

		// Token: 0x040001A9 RID: 425
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_19;

		// Token: 0x040001AA RID: 426
		private EntityQuery _SingletonEntityQuery_SDay_20;

		// Token: 0x020000BC RID: 188
		public struct STriggerStartDay : IComponentData
		{
		}
	}
}
