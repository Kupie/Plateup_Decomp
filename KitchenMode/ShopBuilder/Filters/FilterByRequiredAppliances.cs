using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen.ShopBuilder.Filters
{
	// Token: 0x020006F2 RID: 1778
	[UpdateAfter(typeof(TagStaples))]
	public class FilterByRequiredAppliances : ShopBuilderFilter
	{
		// Token: 0x06001403 RID: 5123 RVA: 0x00055917 File Offset: 0x00053B17
		protected override void Initialise()
		{
			base.Initialise();
			this.Appliances = base.GetEntityQuery(new ComponentType[] { typeof(CAppliance) });
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00055947 File Offset: 0x00053B47
		protected override void OnDestroy()
		{
			base.OnDestroy();
			this.OwnedApplianceIDs.Dispose();
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x0005595C File Offset: 0x00053B5C
		protected override void BeforeRun()
		{
			base.BeforeRun();
			using (NativeArray<CAppliance> nativeArray = this.Appliances.ToComponentDataArray<CAppliance>(Allocator.TempJob))
			{
				this.OwnedApplianceIDs.Clear();
				foreach (CAppliance cappliance in nativeArray)
				{
					this.OwnedApplianceIDs.Add(cappliance.ID);
				}
			}
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x000559F0 File Offset: 0x00053BF0
		protected override void Filter()
		{
			FilterByRequiredAppliances.<>c__DisplayClass5_0 CS$<>8__locals1 = default(FilterByRequiredAppliances.<>c__DisplayClass5_0);
			CS$<>8__locals1.sys_ref = this;
			CS$<>8__locals1.owned_apps = this.OwnedApplianceIDs;
			CS$<>8__locals1.app_cache = base.World.GetOrCreateSystem<CreateShopOptions>().CachedApplianceInfo;
			ForEachLambdaJobDescription entities = base.Entities;
			FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0 <>c__DisplayClass_Filter_LambdaJob = default(FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0);
			<>c__DisplayClass_Filter_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Filter_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0>(ref <>c__DisplayClass_Filter_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>Filter_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Filter_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x00055AD8 File Offset: 0x00053CD8
		private static bool HasRequirements(ShopBuilderApplianceInfo app, NativeHashSet<int> owned_apps)
		{
			if (app.SellOnlyAsDuplicate && !owned_apps.Contains(app.ID))
			{
				return false;
			}
			if (app.SellOnlyAsUnique && owned_apps.Contains(app.ID))
			{
				return false;
			}
			if (app.RequiresForShop.Count == 0)
			{
				return true;
			}
			foreach (int num in app.RequiresForShop)
			{
				if (owned_apps.Contains(num))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x00055B94 File Offset: 0x00053D94
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Filter_LambdaJob0_entityQuery = FilterByRequiredAppliances.<>GetEntityQuery_ForFilter_LambdaJob0_From(this);
			FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem);
			FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker = new ProfilerMarker("Filter_LambdaJob0");
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x00055BE4 File Offset: 0x00053DE4
		public static EntityQuery <>GetEntityQuery_ForFilter_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShopBuilderOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x00055C47 File Offset: 0x00053E47
		public static void Initialize$<>c__DisplayClass_Filter_LambdaJob0_RunWithoutJobSystem_00001053$BurstDirectCall()
		{
			FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.Initialize();
		}

		// Token: 0x040013D3 RID: 5075
		private EntityQuery Appliances;

		// Token: 0x040013D4 RID: 5076
		private NativeHashSet<int> OwnedApplianceIDs = new NativeHashSet<int>(128, Allocator.Persistent);

		// Token: 0x040013D5 RID: 5077
		private EntityQuery <>Filter_LambdaJob0_entityQuery;

		// Token: 0x040013D6 RID: 5078
		private ProfilerMarker <>Filter_LambdaJob0_profilerMarker;

		// Token: 0x020006F4 RID: 1780
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_Filter_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600140E RID: 5134 RVA: 0x00055C64 File Offset: 0x00053E64
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CShopBuilderOption option)
			{
				if (option.IsRemoved)
				{
					return;
				}
				if (option.Staple == ShopStapleType.BonusStaple || option.Staple == ShopStapleType.WhenMissing)
				{
					return;
				}
				ShopBuilderApplianceInfo shopBuilderApplianceInfo;
				if (!this.app_cache.TryGetValue(option.Appliance, out shopBuilderApplianceInfo))
				{
					return;
				}
				if (!FilterByRequiredAppliances.HasRequirements(shopBuilderApplianceInfo, this.owned_apps))
				{
					option.IsRemoved = true;
					option.FilteredBy = this.sys_ref;
				}
			}

			// Token: 0x0600140F RID: 5135 RVA: 0x00055CC4 File Offset: 0x00053EC4
			public void ReadFromDisplayClass(ref FilterByRequiredAppliances.<>c__DisplayClass5_0 displayClass)
			{
				this.app_cache = displayClass.app_cache;
				this.owned_apps = displayClass.owned_apps;
				this.sys_ref = displayClass.sys_ref;
			}

			// Token: 0x06001410 RID: 5136 RVA: 0x00055CEA File Offset: 0x00053EEA
			public void WriteToDisplayClass(ref FilterByRequiredAppliances.<>c__DisplayClass5_0 displayClass)
			{
				displayClass.app_cache = this.app_cache;
				displayClass.owned_apps = this.owned_apps;
				displayClass.sys_ref = this.sys_ref;
			}

			// Token: 0x06001411 RID: 5137 RVA: 0x00055D10 File Offset: 0x00053F10
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06001412 RID: 5138 RVA: 0x00055D54 File Offset: 0x00053F54
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_option.For(i));
				}
			}

			// Token: 0x06001413 RID: 5139 RVA: 0x00055DB8 File Offset: 0x00053FB8
			public void ScheduleTimeInitialize(FilterByRequiredAppliances componentSystem, ref FilterByRequiredAppliances.<>c__DisplayClass5_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06001414 RID: 5140 RVA: 0x00055DD0 File Offset: 0x00053FD0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06001415 RID: 5141 RVA: 0x00055DDC File Offset: 0x00053FDC
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040013DA RID: 5082
			public NativeHashMap<int, ShopBuilderApplianceInfo> app_cache;

			// Token: 0x040013DB RID: 5083
			public NativeHashSet<int> owned_apps;

			// Token: 0x040013DC RID: 5084
			public SystemReference sys_ref;

			// Token: 0x040013DD RID: 5085
			private FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040013DE RID: 5086
			[NativeDisableUnsafePtrRestriction]
			private unsafe FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040013DF RID: 5087
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040013E0 RID: 5088
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020006F5 RID: 1781
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001416 RID: 5142 RVA: 0x00055DFD File Offset: 0x00053FFD
				public void ScheduleTimeInitialize(FilterByRequiredAppliances componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_option.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06001417 RID: 5143 RVA: 0x00055E1C File Offset: 0x0005401C
				public FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040013E1 RID: 5089
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040013E2 RID: 5090
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CShopBuilderOption> forParameter_option;

				// Token: 0x020006F6 RID: 1782
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040013E3 RID: 5091
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040013E4 RID: 5092
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CShopBuilderOption>.Runtime runtime_option;
				}
			}

			// Token: 0x020006F7 RID: 1783
			// (Invoke) Token: 0x06001419 RID: 5145
			public unsafe delegate void RunWithoutJobSystem_00001053$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020006F8 RID: 1784
			internal static class RunWithoutJobSystem_00001053$BurstDirectCall
			{
				// Token: 0x0600141C RID: 5148 RVA: 0x00055E61 File Offset: 0x00054061
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.Pointer == 0)
					{
						FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.DeferredCompilation, methodof(FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.Pointer;
				}

				// Token: 0x0600141D RID: 5149 RVA: 0x00055E90 File Offset: 0x00054090
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600141E RID: 5150 RVA: 0x00055EA8 File Offset: 0x000540A8
				public unsafe static void Constructor()
				{
					FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600141F RID: 5151 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06001420 RID: 5152 RVA: 0x00055EB9 File Offset: 0x000540B9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00001053$BurstDirectCall()
				{
					FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.Constructor();
				}

				// Token: 0x06001421 RID: 5153 RVA: 0x00055EC0 File Offset: 0x000540C0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001053$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					FilterByRequiredAppliances.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040013E5 RID: 5093
				private static IntPtr Pointer;

				// Token: 0x040013E6 RID: 5094
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
