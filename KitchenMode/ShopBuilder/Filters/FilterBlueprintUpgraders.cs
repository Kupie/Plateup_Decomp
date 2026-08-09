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
	// Token: 0x020006EB RID: 1771
	public class FilterBlueprintUpgraders : ShopBuilderFilter
	{
		// Token: 0x060013E5 RID: 5093 RVA: 0x00055424 File Offset: 0x00053624
		protected override void Initialise()
		{
			base.Initialise();
			this.Appliances = base.GetEntityQuery(new ComponentType[] { typeof(CAppliance) });
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x00055454 File Offset: 0x00053654
		protected override void BeforeRun()
		{
			base.BeforeRun();
			this.AllOwnedAppliances = this.Appliances.ToComponentDataArray<CAppliance>(Allocator.TempJob);
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0005546E File Offset: 0x0005366E
		protected override void AfterRun()
		{
			base.AfterRun();
			this.AllOwnedAppliances.Dispose();
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x00055484 File Offset: 0x00053684
		protected override void Filter()
		{
			FilterBlueprintUpgraders.<>c__DisplayClass5_0 CS$<>8__locals1 = default(FilterBlueprintUpgraders.<>c__DisplayClass5_0);
			CS$<>8__locals1.sys_ref = this;
			CS$<>8__locals1.owned = this.AllOwnedAppliances;
			CS$<>8__locals1.app_cache = base.World.GetOrCreateSystem<CreateShopOptions>().CachedApplianceInfo;
			ForEachLambdaJobDescription entities = base.Entities;
			FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0 <>c__DisplayClass_Filter_LambdaJob = default(FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0);
			<>c__DisplayClass_Filter_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Filter_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0>(ref <>c__DisplayClass_Filter_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>Filter_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Filter_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x00055574 File Offset: 0x00053774
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Filter_LambdaJob0_entityQuery = FilterBlueprintUpgraders.<>GetEntityQuery_ForFilter_LambdaJob0_From(this);
			FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem);
			FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker = new ProfilerMarker("Filter_LambdaJob0");
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x000555C4 File Offset: 0x000537C4
		public static EntityQuery <>GetEntityQuery_ForFilter_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShopBuilderOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x00055627 File Offset: 0x00053827
		public static void Initialize$<>c__DisplayClass_Filter_LambdaJob0_RunWithoutJobSystem_00001040$BurstDirectCall()
		{
			FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.Initialize();
		}

		// Token: 0x040013BF RID: 5055
		private EntityQuery Appliances;

		// Token: 0x040013C0 RID: 5056
		private NativeArray<CAppliance> AllOwnedAppliances;

		// Token: 0x040013C1 RID: 5057
		private EntityQuery <>Filter_LambdaJob0_entityQuery;

		// Token: 0x040013C2 RID: 5058
		private ProfilerMarker <>Filter_LambdaJob0_profilerMarker;

		// Token: 0x020006ED RID: 1773
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_Filter_LambdaJob0 : IJobChunk
		{
			// Token: 0x060013EF RID: 5103 RVA: 0x00055644 File Offset: 0x00053844
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CShopBuilderOption option)
			{
				if ((option.Tags & ShoppingTags.BlueprintUpgrader) == ShoppingTags.None)
				{
					return;
				}
				foreach (CAppliance cappliance in this.owned)
				{
					ShopBuilderApplianceInfo shopBuilderApplianceInfo;
					if (this.app_cache.TryGetValue(cappliance.ID, out shopBuilderApplianceInfo) && (shopBuilderApplianceInfo.ShoppingTags & ShoppingTags.BlueprintUpgrader) != ShoppingTags.None && cappliance.ID != option.Appliance)
					{
						option.IsRemoved = true;
						option.FilteredBy = this.sys_ref;
						break;
					}
				}
			}

			// Token: 0x060013F0 RID: 5104 RVA: 0x000556E8 File Offset: 0x000538E8
			public void ReadFromDisplayClass(ref FilterBlueprintUpgraders.<>c__DisplayClass5_0 displayClass)
			{
				this.owned = displayClass.owned;
				this.app_cache = displayClass.app_cache;
				this.sys_ref = displayClass.sys_ref;
			}

			// Token: 0x060013F1 RID: 5105 RVA: 0x0005570E File Offset: 0x0005390E
			public void WriteToDisplayClass(ref FilterBlueprintUpgraders.<>c__DisplayClass5_0 displayClass)
			{
				displayClass.owned = this.owned;
				displayClass.app_cache = this.app_cache;
				displayClass.sys_ref = this.sys_ref;
			}

			// Token: 0x060013F2 RID: 5106 RVA: 0x00055734 File Offset: 0x00053934
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060013F3 RID: 5107 RVA: 0x00055778 File Offset: 0x00053978
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_option.For(i));
				}
			}

			// Token: 0x060013F4 RID: 5108 RVA: 0x000557DC File Offset: 0x000539DC
			public void ScheduleTimeInitialize(FilterBlueprintUpgraders componentSystem, ref FilterBlueprintUpgraders.<>c__DisplayClass5_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060013F5 RID: 5109 RVA: 0x000557F4 File Offset: 0x000539F4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060013F6 RID: 5110 RVA: 0x00055800 File Offset: 0x00053A00
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040013C6 RID: 5062
			public NativeArray<CAppliance> owned;

			// Token: 0x040013C7 RID: 5063
			public NativeHashMap<int, ShopBuilderApplianceInfo> app_cache;

			// Token: 0x040013C8 RID: 5064
			public SystemReference sys_ref;

			// Token: 0x040013C9 RID: 5065
			private FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040013CA RID: 5066
			[NativeDisableUnsafePtrRestriction]
			private unsafe FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040013CB RID: 5067
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040013CC RID: 5068
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020006EE RID: 1774
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060013F7 RID: 5111 RVA: 0x00055821 File Offset: 0x00053A21
				public void ScheduleTimeInitialize(FilterBlueprintUpgraders componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_option.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060013F8 RID: 5112 RVA: 0x00055840 File Offset: 0x00053A40
				public FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040013CD RID: 5069
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040013CE RID: 5070
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CShopBuilderOption> forParameter_option;

				// Token: 0x020006EF RID: 1775
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040013CF RID: 5071
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040013D0 RID: 5072
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CShopBuilderOption>.Runtime runtime_option;
				}
			}

			// Token: 0x020006F0 RID: 1776
			// (Invoke) Token: 0x060013FA RID: 5114
			public unsafe delegate void RunWithoutJobSystem_00001040$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020006F1 RID: 1777
			internal static class RunWithoutJobSystem_00001040$BurstDirectCall
			{
				// Token: 0x060013FD RID: 5117 RVA: 0x00055885 File Offset: 0x00053A85
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.Pointer == 0)
					{
						FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.DeferredCompilation, methodof(FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.Pointer;
				}

				// Token: 0x060013FE RID: 5118 RVA: 0x000558B4 File Offset: 0x00053AB4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060013FF RID: 5119 RVA: 0x000558CC File Offset: 0x00053ACC
				public unsafe static void Constructor()
				{
					FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06001400 RID: 5120 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06001401 RID: 5121 RVA: 0x000558DD File Offset: 0x00053ADD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00001040$BurstDirectCall()
				{
					FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.Constructor();
				}

				// Token: 0x06001402 RID: 5122 RVA: 0x000558E4 File Offset: 0x00053AE4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001040$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					FilterBlueprintUpgraders.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040013D1 RID: 5073
				private static IntPtr Pointer;

				// Token: 0x040013D2 RID: 5074
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
