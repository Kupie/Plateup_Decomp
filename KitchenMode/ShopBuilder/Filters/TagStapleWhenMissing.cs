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
	// Token: 0x02000707 RID: 1799
	[UpdateBefore(typeof(TagStaples))]
	public class TagStapleWhenMissing : ShopBuilderFilter
	{
		// Token: 0x0600145E RID: 5214 RVA: 0x0005691B File Offset: 0x00054B1B
		protected override void Initialise()
		{
			base.Initialise();
			this.Appliances = base.GetEntityQuery(new ComponentType[] { typeof(CAppliance) });
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0005694B File Offset: 0x00054B4B
		protected override void BeforeRun()
		{
			base.BeforeRun();
			this.AllOwnedAppliances = this.Appliances.ToComponentDataArray<CAppliance>(Allocator.TempJob);
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x00056965 File Offset: 0x00054B65
		protected override void AfterRun()
		{
			base.AfterRun();
			this.AllOwnedAppliances.Dispose();
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x00056978 File Offset: 0x00054B78
		protected override void Filter()
		{
			TagStapleWhenMissing.<>c__DisplayClass5_0 CS$<>8__locals1 = default(TagStapleWhenMissing.<>c__DisplayClass5_0);
			CS$<>8__locals1.appliances = this.AllOwnedAppliances;
			ForEachLambdaJobDescription entities = base.Entities;
			TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0 <>c__DisplayClass_Filter_LambdaJob = default(TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0);
			<>c__DisplayClass_Filter_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Filter_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0>(ref <>c__DisplayClass_Filter_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>Filter_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Filter_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x00056A34 File Offset: 0x00054C34
		private static bool HasAlready(int app, NativeArray<CAppliance> appliances)
		{
			foreach (CAppliance cappliance in appliances)
			{
				if (app == cappliance.ID)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x00056A8C File Offset: 0x00054C8C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Filter_LambdaJob0_entityQuery = TagStapleWhenMissing.<>GetEntityQuery_ForFilter_LambdaJob0_From(this);
			TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem);
			TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>Filter_LambdaJob0_profilerMarker = new ProfilerMarker("Filter_LambdaJob0");
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x00056ADC File Offset: 0x00054CDC
		public static EntityQuery <>GetEntityQuery_ForFilter_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShopBuilderOption>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x00056B3F File Offset: 0x00054D3F
		public static void Initialize$<>c__DisplayClass_Filter_LambdaJob0_RunWithoutJobSystem_0000108A$BurstDirectCall()
		{
			TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.Initialize();
		}

		// Token: 0x0400140F RID: 5135
		private EntityQuery Appliances;

		// Token: 0x04001410 RID: 5136
		private NativeArray<CAppliance> AllOwnedAppliances;

		// Token: 0x04001411 RID: 5137
		private EntityQuery <>Filter_LambdaJob0_entityQuery;

		// Token: 0x04001412 RID: 5138
		private ProfilerMarker <>Filter_LambdaJob0_profilerMarker;

		// Token: 0x02000709 RID: 1801
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_Filter_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001469 RID: 5225 RVA: 0x00056B46 File Offset: 0x00054D46
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CShopBuilderOption option)
			{
				if (option.Staple != ShopStapleType.NonStaple || !option.StapleWhenMissing)
				{
					return;
				}
				if (!TagStapleWhenMissing.HasAlready(option.Appliance, this.appliances))
				{
					option.Staple = ShopStapleType.WhenMissing;
				}
			}

			// Token: 0x0600146A RID: 5226 RVA: 0x00056B76 File Offset: 0x00054D76
			public void ReadFromDisplayClass(ref TagStapleWhenMissing.<>c__DisplayClass5_0 displayClass)
			{
				this.appliances = displayClass.appliances;
			}

			// Token: 0x0600146B RID: 5227 RVA: 0x00056B84 File Offset: 0x00054D84
			public void WriteToDisplayClass(ref TagStapleWhenMissing.<>c__DisplayClass5_0 displayClass)
			{
				displayClass.appliances = this.appliances;
			}

			// Token: 0x0600146C RID: 5228 RVA: 0x00056B94 File Offset: 0x00054D94
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600146D RID: 5229 RVA: 0x00056BD8 File Offset: 0x00054DD8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_option.For(i));
				}
			}

			// Token: 0x0600146E RID: 5230 RVA: 0x00056C3C File Offset: 0x00054E3C
			public void ScheduleTimeInitialize(TagStapleWhenMissing componentSystem, ref TagStapleWhenMissing.<>c__DisplayClass5_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600146F RID: 5231 RVA: 0x00056C54 File Offset: 0x00054E54
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06001470 RID: 5232 RVA: 0x00056C60 File Offset: 0x00054E60
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04001414 RID: 5140
			public NativeArray<CAppliance> appliances;

			// Token: 0x04001415 RID: 5141
			private TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001416 RID: 5142
			[NativeDisableUnsafePtrRestriction]
			private unsafe TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001417 RID: 5143
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04001418 RID: 5144
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200070A RID: 1802
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001471 RID: 5233 RVA: 0x00056C81 File Offset: 0x00054E81
				public void ScheduleTimeInitialize(TagStapleWhenMissing componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_option.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06001472 RID: 5234 RVA: 0x00056CA0 File Offset: 0x00054EA0
				public TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_option = this.forParameter_option.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001419 RID: 5145
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400141A RID: 5146
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CShopBuilderOption> forParameter_option;

				// Token: 0x0200070B RID: 1803
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400141B RID: 5147
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400141C RID: 5148
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CShopBuilderOption>.Runtime runtime_option;
				}
			}

			// Token: 0x0200070C RID: 1804
			// (Invoke) Token: 0x06001474 RID: 5236
			public unsafe delegate void RunWithoutJobSystem_0000108A$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200070D RID: 1805
			internal static class RunWithoutJobSystem_0000108A$BurstDirectCall
			{
				// Token: 0x06001477 RID: 5239 RVA: 0x00056CE5 File Offset: 0x00054EE5
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.Pointer == 0)
					{
						TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.DeferredCompilation, methodof(TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.Pointer;
				}

				// Token: 0x06001478 RID: 5240 RVA: 0x00056D14 File Offset: 0x00054F14
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06001479 RID: 5241 RVA: 0x00056D2C File Offset: 0x00054F2C
				public unsafe static void Constructor()
				{
					TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600147A RID: 5242 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600147B RID: 5243 RVA: 0x00056D3D File Offset: 0x00054F3D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000108A$BurstDirectCall()
				{
					TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.Constructor();
				}

				// Token: 0x0600147C RID: 5244 RVA: 0x00056D44 File Offset: 0x00054F44
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem_0000108A$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					TagStapleWhenMissing.<>c__DisplayClass_Filter_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400141D RID: 5149
				private static IntPtr Pointer;

				// Token: 0x0400141E RID: 5150
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
