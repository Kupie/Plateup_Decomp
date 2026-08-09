using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000D8 RID: 216
	public class SetDefaultSettingSelector : FranchiseSystem
	{
		// Token: 0x06000257 RID: 599 RVA: 0x0000EC8C File Offset: 0x0000CE8C
		protected override void Initialise()
		{
			base.Initialise();
			this.SettingUpgrades = base.GetEntityQuery(new ComponentType[] { typeof(CSettingUpgrade) });
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000ECBC File Offset: 0x0000CEBC
		protected override void OnUpdate()
		{
			SetDefaultSettingSelector.<>c__DisplayClass2_0 CS$<>8__locals1 = default(SetDefaultSettingSelector.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			if (SelectSetting.TryGetFranchiseSetting(base.EntityManager, out CS$<>8__locals1.franchise_setting))
			{
				SetDefaultSettingSelector.<>c__DisplayClass2_1 CS$<>8__locals2 = default(SetDefaultSettingSelector.<>c__DisplayClass2_1);
				CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
				CS$<>8__locals2.has_made_changes = false;
				ForEachLambdaJobDescription entities = base.Entities;
				SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals2);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals2);
				if (CS$<>8__locals2.has_made_changes)
				{
					base.Set<HandleLayoutRequests.SLayoutRequest>(default(HandleLayoutRequests.SLayoutRequest));
				}
				return;
			}
			CS$<>8__locals1.has_made_changes_again = false;
			if (this.SettingUpgrades.IsEmpty)
			{
				return;
			}
			CS$<>8__locals1.last_chosen_setting = Preferences.Get<int>(Pref.SettingLastChoice);
			CS$<>8__locals1.season = Seasons.GetSeason();
			CS$<>8__locals1.upgrades = this.SettingUpgrades.ToComponentDataArray<CSettingUpgrade>(Allocator.Temp);
			try
			{
				ForEachLambdaJobDescription entities2 = base.Entities;
				SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1);
				<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob1_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
				if (CS$<>8__locals1.has_made_changes_again)
				{
					base.Set<HandleLayoutRequests.SLayoutRequest>(default(HandleLayoutRequests.SLayoutRequest));
				}
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.upgrades).Dispose();
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000EF00 File Offset: 0x0000D100
		private bool CanUseSetting(NativeArray<CSettingUpgrade> upgrades, int setting_id, Season season)
		{
			using (NativeArray<CSettingUpgrade>.Enumerator enumerator = upgrades.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.SettingID == setting_id)
					{
						return true;
					}
				}
			}
			RestaurantSetting restaurantSetting;
			return season != Season.Normal && GameData.Main.TryGet<RestaurantSetting>(setting_id, out restaurantSetting, false) && restaurantSetting.FixedRunSeason == season;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000EF74 File Offset: 0x0000D174
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SetDefaultSettingSelector.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = SetDefaultSettingSelector.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000EFE4 File Offset: 0x0000D1E4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CSettingSelector>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000F048 File Offset: 0x0000D248
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CSettingSelector>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000229 RID: 553
		private EntityQuery SettingUpgrades;

		// Token: 0x0400022A RID: 554
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400022B RID: 555
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0400022C RID: 556
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x0400022D RID: 557
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x020000DB RID: 219
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000262 RID: 610 RVA: 0x0000F0BE File Offset: 0x0000D2BE
			internal void OriginalLambdaBody(Entity e, ref CSettingSelector selector)
			{
				if (this.franchise_setting == selector.SettingID)
				{
					return;
				}
				selector.SettingID = this.franchise_setting;
				this.has_made_changes = true;
			}

			// Token: 0x06000263 RID: 611 RVA: 0x0000F0E4 File Offset: 0x0000D2E4
			public void ReadFromDisplayClass(ref SetDefaultSettingSelector.<>c__DisplayClass2_1 displayClass)
			{
				this.franchise_setting = displayClass.CS$<>8__locals1.franchise_setting;
				this.has_made_changes = displayClass.has_made_changes;
			}

			// Token: 0x06000264 RID: 612 RVA: 0x0000F103 File Offset: 0x0000D303
			public void WriteToDisplayClass(ref SetDefaultSettingSelector.<>c__DisplayClass2_1 displayClass)
			{
				displayClass.CS$<>8__locals1.franchise_setting = this.franchise_setting;
				displayClass.has_made_changes = this.has_made_changes;
			}

			// Token: 0x06000265 RID: 613 RVA: 0x0000F124 File Offset: 0x0000D324
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000266 RID: 614 RVA: 0x0000F168 File Offset: 0x0000D368
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_selector.For(i));
				}
			}

			// Token: 0x06000267 RID: 615 RVA: 0x0000F1CC File Offset: 0x0000D3CC
			public void ScheduleTimeInitialize(SetDefaultSettingSelector componentSystem, ref SetDefaultSettingSelector.<>c__DisplayClass2_1 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000268 RID: 616 RVA: 0x0000F1E4 File Offset: 0x0000D3E4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000236 RID: 566
			public int franchise_setting;

			// Token: 0x04000237 RID: 567
			public bool has_made_changes;

			// Token: 0x04000238 RID: 568
			private SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000239 RID: 569
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400023A RID: 570
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000DC RID: 220
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000269 RID: 617 RVA: 0x0000F205 File Offset: 0x0000D405
				public void ScheduleTimeInitialize(SetDefaultSettingSelector componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_selector.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600026A RID: 618 RVA: 0x0000F224 File Offset: 0x0000D424
				public SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400023B RID: 571
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400023C RID: 572
				private LambdaParameterValueProvider_IComponentData<CSettingSelector> forParameter_selector;

				// Token: 0x020000DD RID: 221
				public struct Runtimes
				{
					// Token: 0x0400023D RID: 573
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400023E RID: 574
					public LambdaParameterValueProvider_IComponentData<CSettingSelector>.Runtime runtime_selector;
				}
			}
		}

		// Token: 0x020000DE RID: 222
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x0600026B RID: 619 RVA: 0x0000F26C File Offset: 0x0000D46C
			internal void OriginalLambdaBody(Entity e, ref CSettingSelector selector)
			{
				if (this.<>4__this.CanUseSetting(this.upgrades, selector.SettingID, this.season))
				{
					return;
				}
				RestaurantSetting restaurantSetting;
				if (GameData.Main.TryGet<RestaurantSetting>(this.last_chosen_setting, out restaurantSetting, false) && this.<>4__this.CanUseSetting(this.upgrades, restaurantSetting.ID, this.season))
				{
					selector.SettingID = restaurantSetting.ID;
				}
				else
				{
					selector.SettingID = this.upgrades.Random<CSettingUpgrade>().SettingID;
				}
				this.has_made_changes_again = true;
			}

			// Token: 0x0600026C RID: 620 RVA: 0x0000F2F8 File Offset: 0x0000D4F8
			public void ReadFromDisplayClass(ref SetDefaultSettingSelector.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.upgrades = displayClass.upgrades;
				this.season = displayClass.season;
				this.last_chosen_setting = displayClass.last_chosen_setting;
				this.has_made_changes_again = displayClass.has_made_changes_again;
			}

			// Token: 0x0600026D RID: 621 RVA: 0x0000F336 File Offset: 0x0000D536
			public void WriteToDisplayClass(ref SetDefaultSettingSelector.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.upgrades = this.upgrades;
				displayClass.season = this.season;
				displayClass.last_chosen_setting = this.last_chosen_setting;
				displayClass.has_made_changes_again = this.has_made_changes_again;
			}

			// Token: 0x0600026E RID: 622 RVA: 0x0000F374 File Offset: 0x0000D574
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600026F RID: 623 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_selector.For(i));
				}
			}

			// Token: 0x06000270 RID: 624 RVA: 0x0000F41C File Offset: 0x0000D61C
			public void ScheduleTimeInitialize(SetDefaultSettingSelector componentSystem, ref SetDefaultSettingSelector.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000271 RID: 625 RVA: 0x0000F434 File Offset: 0x0000D634
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400023F RID: 575
			public SetDefaultSettingSelector <>4__this;

			// Token: 0x04000240 RID: 576
			public NativeArray<CSettingUpgrade> upgrades;

			// Token: 0x04000241 RID: 577
			public Season season;

			// Token: 0x04000242 RID: 578
			public int last_chosen_setting;

			// Token: 0x04000243 RID: 579
			public bool has_made_changes_again;

			// Token: 0x04000244 RID: 580
			private SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000245 RID: 581
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000246 RID: 582
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000DF RID: 223
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000272 RID: 626 RVA: 0x0000F455 File Offset: 0x0000D655
				public void ScheduleTimeInitialize(SetDefaultSettingSelector componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_selector.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000273 RID: 627 RVA: 0x0000F474 File Offset: 0x0000D674
				public SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetDefaultSettingSelector.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000247 RID: 583
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000248 RID: 584
				private LambdaParameterValueProvider_IComponentData<CSettingSelector> forParameter_selector;

				// Token: 0x020000E0 RID: 224
				public struct Runtimes
				{
					// Token: 0x04000249 RID: 585
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400024A RID: 586
					public LambdaParameterValueProvider_IComponentData<CSettingSelector>.Runtime runtime_selector;
				}
			}
		}
	}
}
