using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using KitchenData;
using MessagePack;
using Platforms;
using TMPro;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005BD RID: 1469
	[Serializable]
	public class DayDisplayView : UpdatableObjectView<DayDisplayView.ViewData>
	{
		// Token: 0x060010AB RID: 4267 RVA: 0x00046768 File Offset: 0x00044968
		private void Update()
		{
			this.RunTimer.gameObject.SetActive(this.ShowTimer);
			if (this.ShowTimer)
			{
				if (this.Data.AlwaysShowRunTimerEnabled)
				{
					long num = this.Stopwatch.ElapsedMilliseconds + this.StopwatchOffset;
					if (num < 0L)
					{
						num = 0L;
					}
					TimeSpan timeSpan = TimeSpan.FromMilliseconds((double)num);
					this.RunTimer.text = string.Format("<mspace=0.8em>{0}\n<size=60%><mspace=0.8em><sprite name=\"moon\"> <size=80%><mspace=0.8em>{1:00}</mspace>:<mspace=0.8em>{2:00}</mspace>:<mspace=0.8em>{3:00}</mspace>.<mspace=0.8em>{4:000}</mspace>", new object[]
					{
						this.Data.SpeedrunScore.ToMonospacedString(),
						Math.Floor(timeSpan.TotalHours),
						timeSpan.Minutes,
						timeSpan.Seconds,
						timeSpan.Milliseconds
					});
					return;
				}
				this.RunTimer.text = this.Data.SpeedrunScore.ToMonospacedString() ?? "";
			}
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x00046860 File Offset: 0x00044A60
		protected override void UpdateData(DayDisplayView.ViewData view_data)
		{
			this.Data = view_data;
			if (view_data.LivesplitIsRunning && view_data.LivesplitScore > 0L)
			{
				this.Stopwatch.Start();
			}
			else
			{
				this.Stopwatch.Stop();
			}
			this.StopwatchOffset = view_data.LivesplitScore / 10000L - this.Stopwatch.ElapsedMilliseconds;
			this.ShowTimer = view_data.HasRunTimer && (view_data.IsSpeedrun || view_data.AlwaysShowRunTimerEnabled || view_data.IsSpeedrunMode);
			RestaurantSetting restaurantSetting;
			if ((GameInfo.CurrentSetting == null || GameInfo.CurrentSetting.ID != view_data.CurrentSetting) && GameData.Main.TryGet<RestaurantSetting>(view_data.CurrentSetting, out restaurantSetting, false))
			{
				GameInfo.CurrentSetting = restaurantSetting;
			}
			GameInfo.CurrentDay = view_data.Day;
			GameInfo.IsPreparationTime = view_data.IsNight;
			if (view_data.IsPractice)
			{
				this.Day.text = GameData.Main.GlobalLocalisation["PRACTICE"];
				this.Preparation.text = "";
			}
			else
			{
				int num = (view_data.IsNight ? (view_data.Day + 1) : view_data.Day);
				string text = ((num > ProgressionHelpers.FinalDay) ? GameData.Main.GlobalLocalisation["OVERTIME"] : GameData.Main.GlobalLocalisation["DAY"]);
				if (num > ProgressionHelpers.FinalDay)
				{
					num -= ProgressionHelpers.FinalDay;
				}
				this.Day.text = string.Format("{0} {1}", text, num);
				this.Preparation.text = (view_data.IsNight ? GameData.Main.GlobalLocalisation["PREPARATION"] : "");
			}
			if (view_data.Tier > 0)
			{
				this.Tier.text = string.Format("{0} {1}", GameData.Main.GlobalLocalisation["TIER"], view_data.Tier);
			}
			else
			{
				this.Tier.text = "";
			}
			if (view_data.Heat > 0)
			{
				TextMeshPro day = this.Day;
				day.text += string.Format(" <sprite name=\"{0}heat\">", view_data.Heat);
			}
			else if (view_data.Heat < 0)
			{
				TextMeshPro day2 = this.Day;
				day2.text += string.Format(" <sprite name=\"{0}chill\">", Mathf.Abs(view_data.Heat));
			}
			bool flag = (Session.NetworkedPlayState != NetworkedPlayState.Client || PlatformSettings.AllowUGC) && view_data.ShowSeed;
			if (this.Seed != null && (view_data.Seed != this.CurrentSeed || flag != this.SeedIsDisplayed || view_data.SeedAffectsEverything != this.CurrentSeedAffectsEverything || view_data.IsSpeedrunMode != this.CurrentIsSpeedrunMode))
			{
				this.CurrentSeed = view_data.Seed;
				this.SeedIsDisplayed = flag;
				this.CurrentSeedAffectsEverything = view_data.SeedAffectsEverything;
				this.CurrentIsSpeedrunMode = view_data.IsSpeedrunMode;
				bool flag2 = flag && view_data.Seed.IsSet;
				this.Seed.gameObject.SetActive(flag2 || view_data.SeedAffectsEverything);
				this.SeedLoading.SetActive(false);
				this.Seed.text = (flag2 ? (GameData.Main.Parse("$seed$") + view_data.Seed.StrValue) : "");
				if (!view_data.SeedAffectsEverything)
				{
					TextMeshPro seed = this.Seed;
					seed.text += " <size=80%><sprite name=\"map\"></size>";
				}
			}
		}

		// Token: 0x04000FDE RID: 4062
		[Header("References")]
		[SerializeField]
		private TextMeshPro Day;

		// Token: 0x04000FDF RID: 4063
		[SerializeField]
		private TextMeshPro Preparation;

		// Token: 0x04000FE0 RID: 4064
		[SerializeField]
		private TextMeshPro Tier;

		// Token: 0x04000FE1 RID: 4065
		[SerializeField]
		private TextMeshPro Seed;

		// Token: 0x04000FE2 RID: 4066
		[SerializeField]
		private GameObject SeedLoading;

		// Token: 0x04000FE3 RID: 4067
		[SerializeField]
		private TextMeshPro RunTimer;

		// Token: 0x04000FE4 RID: 4068
		[SerializeField]
		[Header("State")]
		private Seed CurrentSeed;

		// Token: 0x04000FE5 RID: 4069
		[SerializeField]
		private bool SeedIsDisplayed;

		// Token: 0x04000FE6 RID: 4070
		[SerializeField]
		private bool CurrentSeedAffectsEverything;

		// Token: 0x04000FE7 RID: 4071
		[SerializeField]
		private bool CurrentIsSpeedrunMode;

		// Token: 0x04000FE8 RID: 4072
		[SerializeField]
		private Stopwatch Stopwatch = new Stopwatch();

		// Token: 0x04000FE9 RID: 4073
		[SerializeField]
		private long StopwatchOffset;

		// Token: 0x04000FEA RID: 4074
		[SerializeField]
		private bool ShowTimer;

		// Token: 0x04000FEB RID: 4075
		[SerializeField]
		private DayDisplayView.ViewData Data;

		// Token: 0x020005BE RID: 1470
		[Obsolete]
		public struct CLiveSplitTime : IComponentData
		{
			// Token: 0x04000FEC RID: 4076
			public long ElapsedMS;

			// Token: 0x04000FED RID: 4077
			public bool IsRunning;
		}

		// Token: 0x020005BF RID: 1471
		public class UpdateView : BurstIncrementalViewSystemBase<DayDisplayView.ViewData>
		{
			// Token: 0x060010AE RID: 4270 RVA: 0x00046C15 File Offset: 0x00044E15
			protected override void Initialise()
			{
				base.Initialise();
				base.RequireSingletonForUpdate<SKitchenStatus>();
			}

			// Token: 0x060010AF RID: 4271 RVA: 0x00046C24 File Offset: 0x00044E24
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<DayDisplayView.ViewData>.BurstContext bctx)
			{
				DayDisplayView.UpdateView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(DayDisplayView.UpdateView.<>c__DisplayClass1_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.day = this._SingletonEntityQuery_SDay_16.GetSingleton<SDay>();
				CS$<>8__locals1.is_practice = base.Has<SPracticeMode>();
				CS$<>8__locals1.is_night = base.Has<SIsNightTime>();
				Entity singletonEntity = this._SingletonEntityQuery_SLayout_17.GetSingletonEntity();
				CFranchiseTier cfranchiseTier;
				CS$<>8__locals1.tier = (base.Require<CFranchiseTier>(singletonEntity, out cfranchiseTier) ? cfranchiseTier.Tier : 0);
				SRunHeat srunHeat;
				CS$<>8__locals1.heat = (base.Require<SRunHeat>(singletonEntity, out srunHeat) ? srunHeat.Level : 0);
				CSetting csetting;
				CS$<>8__locals1.setting = (base.Require<CSetting>(singletonEntity, out csetting) ? csetting.RestaurantSetting : 0);
				CS$<>8__locals1.show_seed = base.Has<CShowSeed>(singletonEntity);
				base.Require<SFixedSeed>(out CS$<>8__locals1.fixed_seed);
				SSpeedrunDuration sspeedrunDuration;
				CS$<>8__locals1.show_run_timer = base.Require<SSpeedrunDuration>(out sspeedrunDuration);
				CS$<>8__locals1.speedrun_score = (CS$<>8__locals1.show_run_timer ? SpeedrunScore.FromSeconds(Mathf.Round(sspeedrunDuration.Seconds)) : default(SpeedrunScore));
				SLiveSplitStartTime sliveSplitStartTime;
				bool flag = base.Require<SLiveSplitStartTime>(out sliveSplitStartTime);
				CS$<>8__locals1.livesplit_time = ((!flag || sliveSplitStartTime.StartTime <= 0L) ? (-10000L) : ((sliveSplitStartTime.FinishTime > 0L) ? (sliveSplitStartTime.FinishTime - sliveSplitStartTime.StartTime) : (DateTime.UtcNow.Ticks - sliveSplitStartTime.StartTime)));
				CS$<>8__locals1.livesplit_running = sliveSplitStartTime.FinishTime <= 0L;
				bool flag2;
				CS$<>8__locals1.send_seed_affects_everything = Preferences.TryGet<bool>(Pref.SeedsAffectEverything, out flag2) && flag2;
				Preferences.TryGet<bool>(Pref.SpeedrunMode, out CS$<>8__locals1.is_speedrun_mode);
				Preferences.TryGet<bool>(Pref.AlwaysShowRunTimer, out CS$<>8__locals1.always_show_run_timer);
				Preferences.TryGet<bool>(Pref.LiveSplitEnabled, out CS$<>8__locals1.livesplit_mode);
				CS$<>8__locals1.is_speedrun = base.Has<CSpeedrun>();
				ForEachLambdaJobDescription entities = base.Entities;
				DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x060010B1 RID: 4273 RVA: 0x00046F68 File Offset: 0x00045168
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = DayDisplayView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
				this._SingletonEntityQuery_SDay_16 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
				this._SingletonEntityQuery_SLayout_17 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SLayout>() });
			}

			// Token: 0x060010B2 RID: 4274 RVA: 0x00047004 File Offset: 0x00045204
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CDayDisplay>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x060010B3 RID: 4275 RVA: 0x00047077 File Offset: 0x00045277
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000D73$BurstDirectCall()
			{
				DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.Initialize();
			}

			// Token: 0x04000FEE RID: 4078
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x04000FEF RID: 4079
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x04000FF0 RID: 4080
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SDay_16;

			// Token: 0x04000FF1 RID: 4081
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SLayout_17;

			// Token: 0x020005C1 RID: 1473
			[NoAlias]
			[BurstCompile]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x060010B6 RID: 4278 RVA: 0x00047094 File Offset: 0x00045294
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CDayDisplay time_display)
				{
					this.bctx.ProposeUpdate(linked_view, new DayDisplayView.ViewData
					{
						Day = this.day.Day,
						IsPractice = this.is_practice,
						IsNight = this.is_night,
						Tier = this.tier,
						Heat = this.heat,
						Seed = this.fixed_seed.Seed,
						ShowSeed = this.show_seed,
						CurrentSetting = this.setting,
						HasRunTimer = this.show_run_timer,
						IsSpeedrun = this.is_speedrun,
						SpeedrunScore = this.speedrun_score,
						LivesplitScore = this.livesplit_time,
						SeedAffectsEverything = this.send_seed_affects_everything,
						IsSpeedrunMode = this.is_speedrun_mode,
						LivesplitIsRunning = this.livesplit_running,
						AlwaysShowRunTimerEnabled = this.always_show_run_timer,
						LiveSplitOptionEnabled = this.livesplit_mode
					}, 0);
				}

				// Token: 0x060010B7 RID: 4279 RVA: 0x000471A8 File Offset: 0x000453A8
				public void ReadFromDisplayClass(ref DayDisplayView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this.bctx = displayClass.bctx;
					this.day = displayClass.day;
					this.is_practice = displayClass.is_practice;
					this.is_night = displayClass.is_night;
					this.tier = displayClass.tier;
					this.heat = displayClass.heat;
					this.fixed_seed = displayClass.fixed_seed;
					this.show_seed = displayClass.show_seed;
					this.setting = displayClass.setting;
					this.show_run_timer = displayClass.show_run_timer;
					this.is_speedrun = displayClass.is_speedrun;
					this.speedrun_score = displayClass.speedrun_score;
					this.livesplit_time = displayClass.livesplit_time;
					this.send_seed_affects_everything = displayClass.send_seed_affects_everything;
					this.is_speedrun_mode = displayClass.is_speedrun_mode;
					this.livesplit_running = displayClass.livesplit_running;
					this.always_show_run_timer = displayClass.always_show_run_timer;
					this.livesplit_mode = displayClass.livesplit_mode;
				}

				// Token: 0x060010B8 RID: 4280 RVA: 0x00047290 File Offset: 0x00045490
				public void WriteToDisplayClass(ref DayDisplayView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.bctx = this.bctx;
					displayClass.day = this.day;
					displayClass.is_practice = this.is_practice;
					displayClass.is_night = this.is_night;
					displayClass.tier = this.tier;
					displayClass.heat = this.heat;
					displayClass.fixed_seed = this.fixed_seed;
					displayClass.show_seed = this.show_seed;
					displayClass.setting = this.setting;
					displayClass.show_run_timer = this.show_run_timer;
					displayClass.is_speedrun = this.is_speedrun;
					displayClass.speedrun_score = this.speedrun_score;
					displayClass.livesplit_time = this.livesplit_time;
					displayClass.send_seed_affects_everything = this.send_seed_affects_everything;
					displayClass.is_speedrun_mode = this.is_speedrun_mode;
					displayClass.livesplit_running = this.livesplit_running;
					displayClass.always_show_run_timer = this.always_show_run_timer;
					displayClass.livesplit_mode = this.livesplit_mode;
				}

				// Token: 0x060010B9 RID: 4281 RVA: 0x00047378 File Offset: 0x00045578
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060010BA RID: 4282 RVA: 0x000473BC File Offset: 0x000455BC
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						CDayDisplay cdayDisplay = runtimes.runtime_time_display.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in cdayDisplay);
					}
				}

				// Token: 0x060010BB RID: 4283 RVA: 0x00047446 File Offset: 0x00045646
				public void ScheduleTimeInitialize(DayDisplayView.UpdateView componentSystem, ref DayDisplayView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060010BC RID: 4284 RVA: 0x0004745E File Offset: 0x0004565E
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x060010BD RID: 4285 RVA: 0x00047468 File Offset: 0x00045668
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04001004 RID: 4100
				public BurstIncrementalViewSystemBase<DayDisplayView.ViewData>.BurstContext bctx;

				// Token: 0x04001005 RID: 4101
				public SDay day;

				// Token: 0x04001006 RID: 4102
				public bool is_practice;

				// Token: 0x04001007 RID: 4103
				public bool is_night;

				// Token: 0x04001008 RID: 4104
				public int tier;

				// Token: 0x04001009 RID: 4105
				public int heat;

				// Token: 0x0400100A RID: 4106
				public SFixedSeed fixed_seed;

				// Token: 0x0400100B RID: 4107
				public bool show_seed;

				// Token: 0x0400100C RID: 4108
				public int setting;

				// Token: 0x0400100D RID: 4109
				public bool show_run_timer;

				// Token: 0x0400100E RID: 4110
				public bool is_speedrun;

				// Token: 0x0400100F RID: 4111
				public SpeedrunScore speedrun_score;

				// Token: 0x04001010 RID: 4112
				public long livesplit_time;

				// Token: 0x04001011 RID: 4113
				public bool send_seed_affects_everything;

				// Token: 0x04001012 RID: 4114
				public bool is_speedrun_mode;

				// Token: 0x04001013 RID: 4115
				public bool livesplit_running;

				// Token: 0x04001014 RID: 4116
				public bool always_show_run_timer;

				// Token: 0x04001015 RID: 4117
				public bool livesplit_mode;

				// Token: 0x04001016 RID: 4118
				private DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04001017 RID: 4119
				[NativeDisableUnsafePtrRestriction]
				private unsafe DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04001018 RID: 4120
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04001019 RID: 4121
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020005C2 RID: 1474
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060010BE RID: 4286 RVA: 0x00047489 File Offset: 0x00045689
					public void ScheduleTimeInitialize(DayDisplayView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_time_display.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060010BF RID: 4287 RVA: 0x000474C0 File Offset: 0x000456C0
					public DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_time_display = this.forParameter_time_display.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400101A RID: 4122
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400101B RID: 4123
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400101C RID: 4124
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400101D RID: 4125
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CDayDisplay> forParameter_time_display;

					// Token: 0x020005C3 RID: 1475
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x0400101E RID: 4126
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400101F RID: 4127
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04001020 RID: 4128
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04001021 RID: 4129
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData_Tag<CDayDisplay>.Runtime runtime_time_display;
					}
				}

				// Token: 0x020005C4 RID: 1476
				// (Invoke) Token: 0x060010C1 RID: 4289
				public unsafe delegate void RunWithoutJobSystem_00000D73$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020005C5 RID: 1477
				internal static class RunWithoutJobSystem_00000D73$BurstDirectCall
				{
					// Token: 0x060010C4 RID: 4292 RVA: 0x00047531 File Offset: 0x00045731
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.Pointer == 0)
						{
							DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.DeferredCompilation, methodof(DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.Pointer;
					}

					// Token: 0x060010C5 RID: 4293 RVA: 0x00047560 File Offset: 0x00045760
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060010C6 RID: 4294 RVA: 0x00047578 File Offset: 0x00045778
					public unsafe static void Constructor()
					{
						DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060010C7 RID: 4295 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060010C8 RID: 4296 RVA: 0x00047589 File Offset: 0x00045789
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000D73$BurstDirectCall()
					{
						DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.Constructor();
					}

					// Token: 0x060010C9 RID: 4297 RVA: 0x00047590 File Offset: 0x00045790
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D73$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						DayDisplayView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04001022 RID: 4130
					private static IntPtr Pointer;

					// Token: 0x04001023 RID: 4131
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020005C6 RID: 1478
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<DayDisplayView.ViewData>
		{
			// Token: 0x060010CA RID: 4298 RVA: 0x000475C4 File Offset: 0x000457C4
			public bool IsChangedFrom(DayDisplayView.ViewData check)
			{
				return this.Day != check.Day || this.IsPractice != check.IsPractice || this.IsNight != check.IsNight || this.Tier != check.Tier || this.Heat != check.Heat || this.Seed.IntValue != check.Seed.IntValue || this.CurrentSetting != check.CurrentSetting || this.HasRunTimer != check.HasRunTimer || this.IsSpeedrun != check.IsSpeedrun || !this.SpeedrunScore.Equals(check.SpeedrunScore) || this.ShowSeed != check.ShowSeed || this.SeedAffectsEverything != check.SeedAffectsEverything || this.IsSpeedrunMode != check.IsSpeedrunMode || (float)Math.Abs(this.LivesplitScore - check.LivesplitScore) > 5000f || this.LivesplitIsRunning != check.LivesplitIsRunning || this.AlwaysShowRunTimerEnabled != check.AlwaysShowRunTimerEnabled || this.LiveSplitOptionEnabled != check.LiveSplitOptionEnabled;
			}

			// Token: 0x04001024 RID: 4132
			[Key(0)]
			public int Day;

			// Token: 0x04001025 RID: 4133
			[Key(1)]
			public bool IsPractice;

			// Token: 0x04001026 RID: 4134
			[Key(2)]
			public bool IsNight;

			// Token: 0x04001027 RID: 4135
			[Key(3)]
			public int Tier;

			// Token: 0x04001028 RID: 4136
			[Key(4)]
			public Seed Seed;

			// Token: 0x04001029 RID: 4137
			[Key(5)]
			public int CurrentSetting;

			// Token: 0x0400102A RID: 4138
			[Key(6)]
			public bool HasRunTimer;

			// Token: 0x0400102B RID: 4139
			[Key(7)]
			public bool IsSpeedrun;

			// Token: 0x0400102C RID: 4140
			[Key(8)]
			public SpeedrunScore SpeedrunScore;

			// Token: 0x0400102D RID: 4141
			[Key(9)]
			public bool ShowSeed;

			// Token: 0x0400102E RID: 4142
			[Key(10)]
			public bool SeedAffectsEverything;

			// Token: 0x0400102F RID: 4143
			[Key(11)]
			public bool IsSpeedrunMode;

			// Token: 0x04001030 RID: 4144
			[Key(12)]
			public long LivesplitScore;

			// Token: 0x04001031 RID: 4145
			[Key(13)]
			public bool LivesplitIsRunning;

			// Token: 0x04001032 RID: 4146
			[Key(14)]
			public int Heat;

			// Token: 0x04001033 RID: 4147
			[Key(15)]
			public bool AlwaysShowRunTimerEnabled;

			// Token: 0x04001034 RID: 4148
			[Key(16)]
			public bool LiveSplitOptionEnabled;
		}
	}
}
