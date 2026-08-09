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
	// Token: 0x020002CF RID: 719
	[UpdateAfter(typeof(TagStaples))]
	public class FilterByRequirements : ShopBuilderFilter
	{
		// Token: 0x060008A8 RID: 2216 RVA: 0x0002A353 File Offset: 0x00028553
		protected override void Initialise()
		{
			base.Initialise();
			this.ProvidersQuery = base.GetEntityQuery(new ComponentType[] { typeof(CItemProvider) });
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0002A384 File Offset: 0x00028584
		protected override void BeforeRun()
		{
			base.BeforeRun();
			using (NativeArray<Entity> nativeArray = this.ProvidersQuery.ToEntityArray(Allocator.TempJob))
			{
				using (NativeArray<CItemProvider> nativeArray2 = this.ProvidersQuery.ToComponentDataArray<CItemProvider>(Allocator.TempJob))
				{
					this.HasRefreshableProvider = false;
					for (int i = 0; i < nativeArray2.Length; i++)
					{
						Entity entity = nativeArray[i];
						if (nativeArray2[i].AllowRefreshes && !base.Has<CRequiresSpecificRefresher>(entity))
						{
							this.HasRefreshableProvider = true;
							break;
						}
					}
				}
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0002A430 File Offset: 0x00028630
		protected override void Filter()
		{
			FilterByRequirements.<>c__DisplayClass4_0 CS$<>8__locals1 = default(FilterByRequirements.<>c__DisplayClass4_0);
			CS$<>8__locals1.sys_ref = this;
			CS$<>8__locals1.has_refreshable_provider = this.HasRefreshableProvider;
			ForEachLambdaJobDescription entities = base.Entities;
			FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0 <>c__DisplayClass_Filter_LambdaJob = default(FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0);
			<>c__DisplayClass_Filter_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Filter_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0>(ref <>c__DisplayClass_Filter_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>Filter_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Filter_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0002A504 File Offset: 0x00028704
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Filter_LambdaJob0_entityQuery = FilterByRequirements.<>GetEntityQuery_ForFilter_LambdaJob0_From(this);
			FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem);
			FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker = new ProfilerMarker("Filter_LambdaJob0");
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0002A554 File Offset: 0x00028754
		public static EntityQuery <>GetEntityQuery_ForFilter_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShopBuilderOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0002A5B7 File Offset: 0x000287B7
		public static void Initialize$<>c__DisplayClass_Filter_LambdaJob0_RunWithoutJobSystem_0000075A$BurstDirectCall()
		{
			FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.Initialize();
		}

		// Token: 0x04000745 RID: 1861
		private EntityQuery ProvidersQuery;

		// Token: 0x04000746 RID: 1862
		private bool HasRefreshableProvider;

		// Token: 0x04000747 RID: 1863
		private EntityQuery <>Filter_LambdaJob0_entityQuery;

		// Token: 0x04000748 RID: 1864
		private ProfilerMarker <>Filter_LambdaJob0_profilerMarker;

		// Token: 0x020002D1 RID: 721
		[NoAlias]
		[DOTSCompilerGenerated]
		[BurstCompile]
		private struct <>c__DisplayClass_Filter_LambdaJob0 : IJobChunk
		{
			// Token: 0x060008B1 RID: 2225 RVA: 0x0002A5D4 File Offset: 0x000287D4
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
				ShopRequirementFilter filter = option.Filter;
				if (filter == ShopRequirementFilter.None)
				{
					return;
				}
				if (filter != ShopRequirementFilter.RefreshableProvider)
				{
					return;
				}
				if (!this.has_refreshable_provider)
				{
					option.IsRemoved = true;
					option.FilteredBy = this.sys_ref;
				}
			}

			// Token: 0x060008B2 RID: 2226 RVA: 0x0002A61F File Offset: 0x0002881F
			public void ReadFromDisplayClass(ref FilterByRequirements.<>c__DisplayClass4_0 displayClass)
			{
				this.has_refreshable_provider = displayClass.has_refreshable_provider;
				this.sys_ref = displayClass.sys_ref;
			}

			// Token: 0x060008B3 RID: 2227 RVA: 0x0002A639 File Offset: 0x00028839
			public void WriteToDisplayClass(ref FilterByRequirements.<>c__DisplayClass4_0 displayClass)
			{
				displayClass.has_refreshable_provider = this.has_refreshable_provider;
				displayClass.sys_ref = this.sys_ref;
			}

			// Token: 0x060008B4 RID: 2228 RVA: 0x0002A654 File Offset: 0x00028854
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060008B5 RID: 2229 RVA: 0x0002A698 File Offset: 0x00028898
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_option.For(i));
				}
			}

			// Token: 0x060008B6 RID: 2230 RVA: 0x0002A6FC File Offset: 0x000288FC
			public void ScheduleTimeInitialize(FilterByRequirements componentSystem, ref FilterByRequirements.<>c__DisplayClass4_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060008B7 RID: 2231 RVA: 0x0002A714 File Offset: 0x00028914
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060008B8 RID: 2232 RVA: 0x0002A720 File Offset: 0x00028920
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400074B RID: 1867
			public bool has_refreshable_provider;

			// Token: 0x0400074C RID: 1868
			public SystemReference sys_ref;

			// Token: 0x0400074D RID: 1869
			private FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400074E RID: 1870
			[NativeDisableUnsafePtrRestriction]
			private unsafe FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400074F RID: 1871
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000750 RID: 1872
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020002D2 RID: 722
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060008B9 RID: 2233 RVA: 0x0002A741 File Offset: 0x00028941
				public void ScheduleTimeInitialize(FilterByRequirements componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_option.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060008BA RID: 2234 RVA: 0x0002A760 File Offset: 0x00028960
				public FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000751 RID: 1873
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000752 RID: 1874
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CShopBuilderOption> forParameter_option;

				// Token: 0x020002D3 RID: 723
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000753 RID: 1875
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000754 RID: 1876
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CShopBuilderOption>.Runtime runtime_option;
				}
			}

			// Token: 0x020002D4 RID: 724
			// (Invoke) Token: 0x060008BC RID: 2236
			public unsafe delegate void RunWithoutJobSystem_0000075A$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020002D5 RID: 725
			internal static class RunWithoutJobSystem_0000075A$BurstDirectCall
			{
				// Token: 0x060008BF RID: 2239 RVA: 0x0002A7A5 File Offset: 0x000289A5
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.Pointer == 0)
					{
						FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.DeferredCompilation, methodof(FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.Pointer;
				}

				// Token: 0x060008C0 RID: 2240 RVA: 0x0002A7D4 File Offset: 0x000289D4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060008C1 RID: 2241 RVA: 0x0002A7EC File Offset: 0x000289EC
				public unsafe static void Constructor()
				{
					FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060008C2 RID: 2242 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060008C3 RID: 2243 RVA: 0x0002A7FD File Offset: 0x000289FD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000075A$BurstDirectCall()
				{
					FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.Constructor();
				}

				// Token: 0x060008C4 RID: 2244 RVA: 0x0002A804 File Offset: 0x00028A04
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000075A$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					FilterByRequirements.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000755 RID: 1877
				private static IntPtr Pointer;

				// Token: 0x04000756 RID: 1878
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
