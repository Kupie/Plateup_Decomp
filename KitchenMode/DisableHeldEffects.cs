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
	// Token: 0x02000185 RID: 389
	[UpdateInGroup(typeof(ActivateEffectsGroup), OrderLast = true)]
	public class DisableHeldEffects : GameSystemBase
	{
		// Token: 0x060003DD RID: 989 RVA: 0x00011468 File Offset: 0x0000F668
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x000114FC File Offset: 0x0000F6FC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DisableHeldEffects.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0001154C File Offset: 0x0000F74C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CAppliesEffect>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x000115BF File Offset: 0x0000F7BF
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000310$BurstDirectCall()
		{
			DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.Initialize();
		}

		// Token: 0x04000373 RID: 883
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000374 RID: 884
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000187 RID: 391
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060003E5 RID: 997 RVA: 0x000115D2 File Offset: 0x0000F7D2
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CAppliesEffect effect, in CHeldBy held_by)
			{
				effect.IsActive = false;
			}

			// Token: 0x060003E6 RID: 998 RVA: 0x000115DC File Offset: 0x0000F7DC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060003E7 RID: 999 RVA: 0x00011620 File Offset: 0x0000F820
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_effect.For(i), runtimes.runtime_held_by.For(i));
				}
			}

			// Token: 0x060003E8 RID: 1000 RVA: 0x00011693 File Offset: 0x0000F893
			public void ScheduleTimeInitialize(DisableHeldEffects componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060003E9 RID: 1001 RVA: 0x000116A4 File Offset: 0x0000F8A4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060003EA RID: 1002 RVA: 0x000116B0 File Offset: 0x0000F8B0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000377 RID: 887
			private DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000378 RID: 888
			[NativeDisableUnsafePtrRestriction]
			private unsafe DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000379 RID: 889
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400037A RID: 890
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000188 RID: 392
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060003EB RID: 1003 RVA: 0x000116D1 File Offset: 0x0000F8D1
				public void ScheduleTimeInitialize(DisableHeldEffects componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_effect.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_held_by.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060003EC RID: 1004 RVA: 0x000116FC File Offset: 0x0000F8FC
				public DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_effect = this.forParameter_effect.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held_by = this.forParameter_held_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400037B RID: 891
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400037C RID: 892
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAppliesEffect> forParameter_effect;

				// Token: 0x0400037D RID: 893
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_held_by;

				// Token: 0x02000189 RID: 393
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400037E RID: 894
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400037F RID: 895
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAppliesEffect>.Runtime runtime_effect;

					// Token: 0x04000380 RID: 896
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_held_by;
				}
			}

			// Token: 0x0200018A RID: 394
			// (Invoke) Token: 0x060003EE RID: 1006
			public unsafe delegate void RunWithoutJobSystem_00000310$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200018B RID: 395
			internal static class RunWithoutJobSystem_00000310$BurstDirectCall
			{
				// Token: 0x060003F1 RID: 1009 RVA: 0x00011756 File Offset: 0x0000F956
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.Pointer == 0)
					{
						DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.DeferredCompilation, methodof(DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.Pointer;
				}

				// Token: 0x060003F2 RID: 1010 RVA: 0x00011784 File Offset: 0x0000F984
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060003F3 RID: 1011 RVA: 0x0001179C File Offset: 0x0000F99C
				public unsafe static void Constructor()
				{
					DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060003F4 RID: 1012 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060003F5 RID: 1013 RVA: 0x000117AD File Offset: 0x0000F9AD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000310$BurstDirectCall()
				{
					DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.Constructor();
				}

				// Token: 0x060003F6 RID: 1014 RVA: 0x000117B4 File Offset: 0x0000F9B4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000310$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DisableHeldEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000381 RID: 897
				private static IntPtr Pointer;

				// Token: 0x04000382 RID: 898
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
