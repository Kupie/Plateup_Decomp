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
	// Token: 0x0200070E RID: 1806
	public class TagStaples : ShopBuilderFilter
	{
		// Token: 0x0600147D RID: 5245 RVA: 0x00056D77 File Offset: 0x00054F77
		protected override void Initialise()
		{
			base.Initialise();
			this.StaplesQuery = base.GetEntityQuery(new ComponentType[] { typeof(CShopStaple) });
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x00056DA7 File Offset: 0x00054FA7
		protected override void BeforeRun()
		{
			base.BeforeRun();
			this.Staples = this.StaplesQuery.ToComponentDataArray<CShopStaple>(Allocator.TempJob);
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00056DC1 File Offset: 0x00054FC1
		protected override void AfterRun()
		{
			base.AfterRun();
			this.Staples.Dispose();
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x00056DD4 File Offset: 0x00054FD4
		protected override void Filter()
		{
			TagStaples.<>c__DisplayClass5_0 CS$<>8__locals1 = default(TagStaples.<>c__DisplayClass5_0);
			CS$<>8__locals1.staples = this.Staples;
			ForEachLambdaJobDescription entities = base.Entities;
			TagStaples.<>c__DisplayClass_Filter_LambdaJob0 <>c__DisplayClass_Filter_LambdaJob = default(TagStaples.<>c__DisplayClass_Filter_LambdaJob0);
			<>c__DisplayClass_Filter_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Filter_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? TagStaples.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : TagStaples.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<TagStaples.<>c__DisplayClass_Filter_LambdaJob0>(ref <>c__DisplayClass_Filter_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>Filter_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Filter_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x00056E90 File Offset: 0x00055090
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Filter_LambdaJob0_entityQuery = TagStaples.<>GetEntityQuery_ForFilter_LambdaJob0_From(this);
			TagStaples.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem);
			TagStaples.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(TagStaples.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker = new ProfilerMarker("Filter_LambdaJob0");
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x00056EE0 File Offset: 0x000550E0
		public static EntityQuery <>GetEntityQuery_ForFilter_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShopBuilderOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x00056F43 File Offset: 0x00055143
		public static void Initialize$<>c__DisplayClass_Filter_LambdaJob0_RunWithoutJobSystem_0000109C$BurstDirectCall()
		{
			TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.Initialize();
		}

		// Token: 0x0400141F RID: 5151
		private EntityQuery StaplesQuery;

		// Token: 0x04001420 RID: 5152
		private NativeArray<CShopStaple> Staples;

		// Token: 0x04001421 RID: 5153
		private EntityQuery <>Filter_LambdaJob0_entityQuery;

		// Token: 0x04001422 RID: 5154
		private ProfilerMarker <>Filter_LambdaJob0_profilerMarker;

		// Token: 0x02000710 RID: 1808
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_Filter_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001487 RID: 5255 RVA: 0x00056F60 File Offset: 0x00055160
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CShopBuilderOption option)
			{
				if (option.Staple != ShopStapleType.NonStaple)
				{
					return;
				}
				foreach (CShopStaple cshopStaple in this.staples)
				{
					if (option.Appliance == cshopStaple.Appliance)
					{
						option.Staple = ShopStapleType.BonusStaple;
						return;
					}
				}
				if ((option.Tags & ShoppingTags.Basic) != ShoppingTags.None)
				{
					option.Staple = ShopStapleType.FixedStaple;
					return;
				}
				option.Staple = ShopStapleType.NonStaple;
			}

			// Token: 0x06001488 RID: 5256 RVA: 0x00056FE8 File Offset: 0x000551E8
			public void ReadFromDisplayClass(ref TagStaples.<>c__DisplayClass5_0 displayClass)
			{
				this.staples = displayClass.staples;
			}

			// Token: 0x06001489 RID: 5257 RVA: 0x00056FF6 File Offset: 0x000551F6
			public void WriteToDisplayClass(ref TagStaples.<>c__DisplayClass5_0 displayClass)
			{
				displayClass.staples = this.staples;
			}

			// Token: 0x0600148A RID: 5258 RVA: 0x00057004 File Offset: 0x00055204
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TagStaples.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600148B RID: 5259 RVA: 0x00057048 File Offset: 0x00055248
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref TagStaples.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_option.For(i));
				}
			}

			// Token: 0x0600148C RID: 5260 RVA: 0x000570AC File Offset: 0x000552AC
			public void ScheduleTimeInitialize(TagStaples componentSystem, ref TagStaples.<>c__DisplayClass5_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600148D RID: 5261 RVA: 0x000570C4 File Offset: 0x000552C4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600148E RID: 5262 RVA: 0x000570D0 File Offset: 0x000552D0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TagStaples.<>c__DisplayClass_Filter_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TagStaples.<>c__DisplayClass_Filter_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04001424 RID: 5156
			public NativeArray<CShopStaple> staples;

			// Token: 0x04001425 RID: 5157
			private TagStaples.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001426 RID: 5158
			[NativeDisableUnsafePtrRestriction]
			private unsafe TagStaples.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001427 RID: 5159
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04001428 RID: 5160
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000711 RID: 1809
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600148F RID: 5263 RVA: 0x000570F1 File Offset: 0x000552F1
				public void ScheduleTimeInitialize(TagStaples componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_option.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06001490 RID: 5264 RVA: 0x00057110 File Offset: 0x00055310
				public TagStaples.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TagStaples.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001429 RID: 5161
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400142A RID: 5162
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CShopBuilderOption> forParameter_option;

				// Token: 0x02000712 RID: 1810
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400142B RID: 5163
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400142C RID: 5164
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CShopBuilderOption>.Runtime runtime_option;
				}
			}

			// Token: 0x02000713 RID: 1811
			// (Invoke) Token: 0x06001492 RID: 5266
			public unsafe delegate void RunWithoutJobSystem_0000109C$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000714 RID: 1812
			internal static class RunWithoutJobSystem_0000109C$BurstDirectCall
			{
				// Token: 0x06001495 RID: 5269 RVA: 0x00057155 File Offset: 0x00055355
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.Pointer == 0)
					{
						TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.DeferredCompilation, methodof(TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.Pointer;
				}

				// Token: 0x06001496 RID: 5270 RVA: 0x00057184 File Offset: 0x00055384
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06001497 RID: 5271 RVA: 0x0005719C File Offset: 0x0005539C
				public unsafe static void Constructor()
				{
					TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06001498 RID: 5272 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06001499 RID: 5273 RVA: 0x000571AD File Offset: 0x000553AD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000109C$BurstDirectCall()
				{
					TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.Constructor();
				}

				// Token: 0x0600149A RID: 5274 RVA: 0x000571B4 File Offset: 0x000553B4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000109C$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					TagStaples.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400142D RID: 5165
				private static IntPtr Pointer;

				// Token: 0x0400142E RID: 5166
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
