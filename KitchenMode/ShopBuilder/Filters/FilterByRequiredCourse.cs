using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen.ShopBuilder.Filters
{
	// Token: 0x020006F9 RID: 1785
	[UpdateAfter(typeof(TagStaples))]
	public class FilterByRequiredCourse : ShopBuilderFilter
	{
		// Token: 0x06001422 RID: 5154 RVA: 0x00055EF3 File Offset: 0x000540F3
		protected override void Initialise()
		{
			base.Initialise();
			this.MenuItems = base.GetEntityQuery(new ComponentType[] { typeof(CMenuItem) });
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x00055F23 File Offset: 0x00054123
		protected override void OnDestroy()
		{
			base.OnDestroy();
			this.CurrentPhases.Dispose();
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x00055F36 File Offset: 0x00054136
		protected override void OnStartOfDay()
		{
			this.BuildCache();
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x00055F40 File Offset: 0x00054140
		protected override void Filter()
		{
			FilterByRequiredCourse.<>c__DisplayClass6_0 CS$<>8__locals1 = default(FilterByRequiredCourse.<>c__DisplayClass6_0);
			CS$<>8__locals1.sys_ref = this;
			CS$<>8__locals1.current_phases = this.CurrentPhases;
			CS$<>8__locals1.app_cache = base.World.GetOrCreateSystem<CreateShopOptions>().CachedApplianceInfo;
			CS$<>8__locals1.requires_plates = this.RestaurantRequiresPlates;
			ForEachLambdaJobDescription entities = base.Entities;
			FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0 <>c__DisplayClass_Filter_LambdaJob = default(FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0);
			<>c__DisplayClass_Filter_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Filter_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0>(ref <>c__DisplayClass_Filter_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>Filter_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Filter_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0005603C File Offset: 0x0005423C
		private static bool IsRequired(ShopBuilderApplianceInfo app, NativeHashSet<int> current_phases)
		{
			if (app.RequiresPhaseForShop.Count == 0)
			{
				return true;
			}
			foreach (int num in app.RequiresPhaseForShop)
			{
				if (current_phases.Contains(num))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x000560AC File Offset: 0x000542AC
		private void BuildCache()
		{
			using (NativeArray<CMenuItem> nativeArray = this.MenuItems.ToComponentDataArray<CMenuItem>(Allocator.Temp))
			{
				this.CurrentPhases.Clear();
				this.RestaurantRequiresPlates = false;
				foreach (CMenuItem cmenuItem in nativeArray)
				{
					Dish dish;
					if (GameData.Main.TryGet<Dish>(cmenuItem.SourceDish, out dish, false))
					{
						this.RestaurantRequiresPlates |= cmenuItem.Phase == MenuPhase.Main && !dish.IsMainThatDoesNotNeedPlates;
						if (dish.RequiresCleaning)
						{
							this.CurrentPhases.Add((int)cmenuItem.Phase);
						}
					}
				}
			}
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00056198 File Offset: 0x00054398
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Filter_LambdaJob0_entityQuery = FilterByRequiredCourse.<>GetEntityQuery_ForFilter_LambdaJob0_From(this);
			FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem);
			FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker = new ProfilerMarker("Filter_LambdaJob0");
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x000561E8 File Offset: 0x000543E8
		public static EntityQuery <>GetEntityQuery_ForFilter_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShopBuilderOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x0005624B File Offset: 0x0005444B
		public static void Initialize$<>c__DisplayClass_Filter_LambdaJob0_RunWithoutJobSystem_00001067$BurstDirectCall()
		{
			FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.Initialize();
		}

		// Token: 0x040013E7 RID: 5095
		private EntityQuery MenuItems;

		// Token: 0x040013E8 RID: 5096
		private NativeHashSet<int> CurrentPhases = new NativeHashSet<int>(8, Allocator.Persistent);

		// Token: 0x040013E9 RID: 5097
		private bool RestaurantRequiresPlates;

		// Token: 0x040013EA RID: 5098
		private EntityQuery <>Filter_LambdaJob0_entityQuery;

		// Token: 0x040013EB RID: 5099
		private ProfilerMarker <>Filter_LambdaJob0_profilerMarker;

		// Token: 0x020006FB RID: 1787
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_Filter_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600142E RID: 5166 RVA: 0x00056268 File Offset: 0x00054468
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CShopBuilderOption option)
			{
				if (option.IsRemoved)
				{
					return;
				}
				if (option.Staple == ShopStapleType.BonusStaple)
				{
					return;
				}
				ShopBuilderApplianceInfo shopBuilderApplianceInfo;
				if (!this.app_cache.TryGetValue(option.Appliance, out shopBuilderApplianceInfo))
				{
					return;
				}
				option.IsRemoved |= !FilterByRequiredCourse.IsRequired(shopBuilderApplianceInfo, this.current_phases);
				option.IsRemoved |= shopBuilderApplianceInfo.SellOnlyIfPlatesNeeded && !this.requires_plates;
				option.FilteredBy = this.sys_ref;
			}

			// Token: 0x0600142F RID: 5167 RVA: 0x000562E1 File Offset: 0x000544E1
			public void ReadFromDisplayClass(ref FilterByRequiredCourse.<>c__DisplayClass6_0 displayClass)
			{
				this.app_cache = displayClass.app_cache;
				this.current_phases = displayClass.current_phases;
				this.requires_plates = displayClass.requires_plates;
				this.sys_ref = displayClass.sys_ref;
			}

			// Token: 0x06001430 RID: 5168 RVA: 0x00056313 File Offset: 0x00054513
			public void WriteToDisplayClass(ref FilterByRequiredCourse.<>c__DisplayClass6_0 displayClass)
			{
				displayClass.app_cache = this.app_cache;
				displayClass.current_phases = this.current_phases;
				displayClass.requires_plates = this.requires_plates;
				displayClass.sys_ref = this.sys_ref;
			}

			// Token: 0x06001431 RID: 5169 RVA: 0x00056348 File Offset: 0x00054548
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06001432 RID: 5170 RVA: 0x0005638C File Offset: 0x0005458C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_option.For(i));
				}
			}

			// Token: 0x06001433 RID: 5171 RVA: 0x000563F0 File Offset: 0x000545F0
			public void ScheduleTimeInitialize(FilterByRequiredCourse componentSystem, ref FilterByRequiredCourse.<>c__DisplayClass6_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06001434 RID: 5172 RVA: 0x00056408 File Offset: 0x00054608
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06001435 RID: 5173 RVA: 0x00056414 File Offset: 0x00054614
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040013F0 RID: 5104
			public NativeHashMap<int, ShopBuilderApplianceInfo> app_cache;

			// Token: 0x040013F1 RID: 5105
			public NativeHashSet<int> current_phases;

			// Token: 0x040013F2 RID: 5106
			public bool requires_plates;

			// Token: 0x040013F3 RID: 5107
			public SystemReference sys_ref;

			// Token: 0x040013F4 RID: 5108
			private FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040013F5 RID: 5109
			[NativeDisableUnsafePtrRestriction]
			private unsafe FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040013F6 RID: 5110
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040013F7 RID: 5111
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020006FC RID: 1788
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001436 RID: 5174 RVA: 0x00056435 File Offset: 0x00054635
				public void ScheduleTimeInitialize(FilterByRequiredCourse componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_option.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06001437 RID: 5175 RVA: 0x00056454 File Offset: 0x00054654
				public FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040013F8 RID: 5112
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040013F9 RID: 5113
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CShopBuilderOption> forParameter_option;

				// Token: 0x020006FD RID: 1789
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040013FA RID: 5114
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040013FB RID: 5115
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CShopBuilderOption>.Runtime runtime_option;
				}
			}

			// Token: 0x020006FE RID: 1790
			// (Invoke) Token: 0x06001439 RID: 5177
			public unsafe delegate void RunWithoutJobSystem_00001067$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020006FF RID: 1791
			internal static class RunWithoutJobSystem_00001067$BurstDirectCall
			{
				// Token: 0x0600143C RID: 5180 RVA: 0x00056499 File Offset: 0x00054699
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.Pointer == 0)
					{
						FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.DeferredCompilation, methodof(FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.Pointer;
				}

				// Token: 0x0600143D RID: 5181 RVA: 0x000564C8 File Offset: 0x000546C8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600143E RID: 5182 RVA: 0x000564E0 File Offset: 0x000546E0
				public unsafe static void Constructor()
				{
					FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600143F RID: 5183 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06001440 RID: 5184 RVA: 0x000564F1 File Offset: 0x000546F1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00001067$BurstDirectCall()
				{
					FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.Constructor();
				}

				// Token: 0x06001441 RID: 5185 RVA: 0x000564F8 File Offset: 0x000546F8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001067$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					FilterByRequiredCourse.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040013FC RID: 5116
				private static IntPtr Pointer;

				// Token: 0x040013FD RID: 5117
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
