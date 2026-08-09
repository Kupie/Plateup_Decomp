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

namespace Kitchen
{
	// Token: 0x020003BE RID: 958
	public class DeterminePrepTime : GameSystemBase
	{
		// Token: 0x06000A54 RID: 2644 RVA: 0x0002A748 File Offset: 0x00028948
		protected override void OnUpdate()
		{
			DeterminePrepTime.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DeterminePrepTime.<>c__DisplayClass0_0);
			CS$<>8__locals1.time = 0f;
			ForEachLambdaJobDescription entities = base.Entities;
			DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (base.HasStatus(RestaurantStatus.PreparationTime))
			{
				CS$<>8__locals1.time += 0.2f;
			}
			base.Set<SPrepTime>(new SPrepTime
			{
				PrepTime = CS$<>8__locals1.time
			});
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0002A854 File Offset: 0x00028A54
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DeterminePrepTime.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0002A8A4 File Offset: 0x00028AA4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CProvidesPrepTime>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0002A907 File Offset: 0x00028B07
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000082C$BurstDirectCall()
		{
			DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.Initialize();
		}

		// Token: 0x040009EA RID: 2538
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040009EB RID: 2539
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003C0 RID: 960
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000A5B RID: 2651 RVA: 0x0002A90E File Offset: 0x00028B0E
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CProvidesPrepTime prep)
			{
				this.time += prep.Time;
			}

			// Token: 0x06000A5C RID: 2652 RVA: 0x0002A923 File Offset: 0x00028B23
			public void ReadFromDisplayClass(ref DeterminePrepTime.<>c__DisplayClass0_0 displayClass)
			{
				this.time = displayClass.time;
			}

			// Token: 0x06000A5D RID: 2653 RVA: 0x0002A931 File Offset: 0x00028B31
			public void WriteToDisplayClass(ref DeterminePrepTime.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.time = this.time;
			}

			// Token: 0x06000A5E RID: 2654 RVA: 0x0002A940 File Offset: 0x00028B40
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000A5F RID: 2655 RVA: 0x0002A984 File Offset: 0x00028B84
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_prep.For(i));
				}
			}

			// Token: 0x06000A60 RID: 2656 RVA: 0x0002A9E8 File Offset: 0x00028BE8
			public void ScheduleTimeInitialize(DeterminePrepTime componentSystem, ref DeterminePrepTime.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000A61 RID: 2657 RVA: 0x0002AA00 File Offset: 0x00028C00
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000A62 RID: 2658 RVA: 0x0002AA0C File Offset: 0x00028C0C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040009ED RID: 2541
			public float time;

			// Token: 0x040009EE RID: 2542
			private DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040009EF RID: 2543
			[NativeDisableUnsafePtrRestriction]
			private unsafe DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040009F0 RID: 2544
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040009F1 RID: 2545
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020003C1 RID: 961
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000A63 RID: 2659 RVA: 0x0002AA2D File Offset: 0x00028C2D
				public void ScheduleTimeInitialize(DeterminePrepTime componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_prep.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000A64 RID: 2660 RVA: 0x0002AA4C File Offset: 0x00028C4C
				public DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_prep = this.forParameter_prep.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040009F2 RID: 2546
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040009F3 RID: 2547
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CProvidesPrepTime> forParameter_prep;

				// Token: 0x020003C2 RID: 962
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040009F4 RID: 2548
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040009F5 RID: 2549
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CProvidesPrepTime>.Runtime runtime_prep;
				}
			}

			// Token: 0x020003C3 RID: 963
			// (Invoke) Token: 0x06000A66 RID: 2662
			public unsafe delegate void RunWithoutJobSystem_0000082C$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020003C4 RID: 964
			internal static class RunWithoutJobSystem_0000082C$BurstDirectCall
			{
				// Token: 0x06000A69 RID: 2665 RVA: 0x0002AA91 File Offset: 0x00028C91
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.Pointer == 0)
					{
						DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.DeferredCompilation, methodof(DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.Pointer;
				}

				// Token: 0x06000A6A RID: 2666 RVA: 0x0002AAC0 File Offset: 0x00028CC0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000A6B RID: 2667 RVA: 0x0002AAD8 File Offset: 0x00028CD8
				public unsafe static void Constructor()
				{
					DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000A6C RID: 2668 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000A6D RID: 2669 RVA: 0x0002AAE9 File Offset: 0x00028CE9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000082C$BurstDirectCall()
				{
					DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.Constructor();
				}

				// Token: 0x06000A6E RID: 2670 RVA: 0x0002AAF0 File Offset: 0x00028CF0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000082C$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DeterminePrepTime.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040009F6 RID: 2550
				private static IntPtr Pointer;

				// Token: 0x040009F7 RID: 2551
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
