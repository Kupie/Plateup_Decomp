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
	// Token: 0x02000700 RID: 1792
	public class FilterByTheme : ShopBuilderFilter
	{
		// Token: 0x06001442 RID: 5186 RVA: 0x0005652B File Offset: 0x0005472B
		protected override void BeforeRun()
		{
			base.BeforeRun();
			this.Status = base.GetOrDefault<SGlobalStatusList>();
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x00056540 File Offset: 0x00054740
		protected override void Filter()
		{
			FilterByTheme.<>c__DisplayClass2_0 CS$<>8__locals1 = default(FilterByTheme.<>c__DisplayClass2_0);
			CS$<>8__locals1.sys_ref = this;
			CS$<>8__locals1.status = this.Status;
			ForEachLambdaJobDescription entities = base.Entities;
			FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0 <>c__DisplayClass_Filter_LambdaJob = default(FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0);
			<>c__DisplayClass_Filter_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Filter_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0>(ref <>c__DisplayClass_Filter_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>Filter_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Filter_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0005660C File Offset: 0x0005480C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Filter_LambdaJob0_entityQuery = FilterByTheme.<>GetEntityQuery_ForFilter_LambdaJob0_From(this);
			FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem);
			FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker = new ProfilerMarker("Filter_LambdaJob0");
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x0005665C File Offset: 0x0005485C
		public static EntityQuery <>GetEntityQuery_ForFilter_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShopBuilderOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x000566BF File Offset: 0x000548BF
		public static void Initialize$<>c__DisplayClass_Filter_LambdaJob0_RunWithoutJobSystem_00001077$BurstDirectCall()
		{
			FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.Initialize();
		}

		// Token: 0x040013FE RID: 5118
		private SGlobalStatusList Status;

		// Token: 0x040013FF RID: 5119
		private EntityQuery <>Filter_LambdaJob0_entityQuery;

		// Token: 0x04001400 RID: 5120
		private ProfilerMarker <>Filter_LambdaJob0_profilerMarker;

		// Token: 0x02000702 RID: 1794
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_Filter_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600144A RID: 5194 RVA: 0x000566C6 File Offset: 0x000548C6
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CShopBuilderOption option)
			{
				if (option.IsRemoved)
				{
					return;
				}
				if (option.DecorationRequired != DecorationType.Null && !this.status.Theme.Contains(option.DecorationRequired))
				{
					option.IsRemoved = true;
					option.FilteredBy = this.sys_ref;
				}
			}

			// Token: 0x0600144B RID: 5195 RVA: 0x00056704 File Offset: 0x00054904
			public void ReadFromDisplayClass(ref FilterByTheme.<>c__DisplayClass2_0 displayClass)
			{
				this.status = displayClass.status;
				this.sys_ref = displayClass.sys_ref;
			}

			// Token: 0x0600144C RID: 5196 RVA: 0x0005671E File Offset: 0x0005491E
			public void WriteToDisplayClass(ref FilterByTheme.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.status = this.status;
				displayClass.sys_ref = this.sys_ref;
			}

			// Token: 0x0600144D RID: 5197 RVA: 0x00056738 File Offset: 0x00054938
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600144E RID: 5198 RVA: 0x0005677C File Offset: 0x0005497C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_option.For(i));
				}
			}

			// Token: 0x0600144F RID: 5199 RVA: 0x000567E0 File Offset: 0x000549E0
			public void ScheduleTimeInitialize(FilterByTheme componentSystem, ref FilterByTheme.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06001450 RID: 5200 RVA: 0x000567F8 File Offset: 0x000549F8
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06001451 RID: 5201 RVA: 0x00056804 File Offset: 0x00054A04
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04001403 RID: 5123
			public SGlobalStatusList status;

			// Token: 0x04001404 RID: 5124
			public SystemReference sys_ref;

			// Token: 0x04001405 RID: 5125
			private FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001406 RID: 5126
			[NativeDisableUnsafePtrRestriction]
			private unsafe FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001407 RID: 5127
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04001408 RID: 5128
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000703 RID: 1795
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001452 RID: 5202 RVA: 0x00056825 File Offset: 0x00054A25
				public void ScheduleTimeInitialize(FilterByTheme componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_option.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06001453 RID: 5203 RVA: 0x00056844 File Offset: 0x00054A44
				public FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001409 RID: 5129
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400140A RID: 5130
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CShopBuilderOption> forParameter_option;

				// Token: 0x02000704 RID: 1796
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400140B RID: 5131
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400140C RID: 5132
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CShopBuilderOption>.Runtime runtime_option;
				}
			}

			// Token: 0x02000705 RID: 1797
			// (Invoke) Token: 0x06001455 RID: 5205
			public unsafe delegate void RunWithoutJobSystem_00001077$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000706 RID: 1798
			internal static class RunWithoutJobSystem_00001077$BurstDirectCall
			{
				// Token: 0x06001458 RID: 5208 RVA: 0x00056889 File Offset: 0x00054A89
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.Pointer == 0)
					{
						FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.DeferredCompilation, methodof(FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.Pointer;
				}

				// Token: 0x06001459 RID: 5209 RVA: 0x000568B8 File Offset: 0x00054AB8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600145A RID: 5210 RVA: 0x000568D0 File Offset: 0x00054AD0
				public unsafe static void Constructor()
				{
					FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600145B RID: 5211 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600145C RID: 5212 RVA: 0x000568E1 File Offset: 0x00054AE1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00001077$BurstDirectCall()
				{
					FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.Constructor();
				}

				// Token: 0x0600145D RID: 5213 RVA: 0x000568E8 File Offset: 0x00054AE8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_00001077$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					FilterByTheme.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400140D RID: 5133
				private static IntPtr Pointer;

				// Token: 0x0400140E RID: 5134
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
