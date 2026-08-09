using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200010D RID: 269
	public class SetInteractionMode : FranchiseSystem
	{
		// Token: 0x060002FF RID: 767 RVA: 0x00012198 File Offset: 0x00010398
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001222C File Offset: 0x0001042C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SetInteractionMode.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0001227C File Offset: 0x0001047C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlayer>(),
				ComponentType.ReadWrite<CIsInteractor>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x000122EF File Offset: 0x000104EF
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000002DA$BurstDirectCall()
		{
			SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.Initialize();
		}

		// Token: 0x040002C1 RID: 705
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002C2 RID: 706
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200010F RID: 271
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000307 RID: 775 RVA: 0x00012302 File Offset: 0x00010502
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CIsInteractor interactor)
			{
				interactor.Mode = InteractionMode.Items;
			}

			// Token: 0x06000308 RID: 776 RVA: 0x0001230C File Offset: 0x0001050C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000309 RID: 777 RVA: 0x00012350 File Offset: 0x00010550
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_interactor.For(i));
				}
			}

			// Token: 0x0600030A RID: 778 RVA: 0x000123B4 File Offset: 0x000105B4
			public void ScheduleTimeInitialize(SetInteractionMode componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600030B RID: 779 RVA: 0x000123C5 File Offset: 0x000105C5
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600030C RID: 780 RVA: 0x000123D0 File Offset: 0x000105D0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002C5 RID: 709
			private SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002C6 RID: 710
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002C7 RID: 711
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040002C8 RID: 712
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000110 RID: 272
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600030D RID: 781 RVA: 0x000123F1 File Offset: 0x000105F1
				public void ScheduleTimeInitialize(SetInteractionMode componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interactor.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600030E RID: 782 RVA: 0x00012410 File Offset: 0x00010610
				public SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interactor = this.forParameter_interactor.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002C9 RID: 713
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002CA RID: 714
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CIsInteractor> forParameter_interactor;

				// Token: 0x02000111 RID: 273
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040002CB RID: 715
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002CC RID: 716
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CIsInteractor>.Runtime runtime_interactor;
				}
			}

			// Token: 0x02000112 RID: 274
			// (Invoke) Token: 0x06000310 RID: 784
			public unsafe delegate void RunWithoutJobSystem_000002DA$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000113 RID: 275
			internal static class RunWithoutJobSystem_000002DA$BurstDirectCall
			{
				// Token: 0x06000313 RID: 787 RVA: 0x00012455 File Offset: 0x00010655
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.Pointer == 0)
					{
						SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.DeferredCompilation, methodof(SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.Pointer;
				}

				// Token: 0x06000314 RID: 788 RVA: 0x00012484 File Offset: 0x00010684
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000315 RID: 789 RVA: 0x0001249C File Offset: 0x0001069C
				public unsafe static void Constructor()
				{
					SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000316 RID: 790 RVA: 0x00002B13 File Offset: 0x00000D13
				public static void Initialize()
				{
				}

				// Token: 0x06000317 RID: 791 RVA: 0x000124AD File Offset: 0x000106AD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000002DA$BurstDirectCall()
				{
					SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.Constructor();
				}

				// Token: 0x06000318 RID: 792 RVA: 0x000124B4 File Offset: 0x000106B4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002DA$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					SetInteractionMode.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040002CD RID: 717
				private static IntPtr Pointer;

				// Token: 0x040002CE RID: 718
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
