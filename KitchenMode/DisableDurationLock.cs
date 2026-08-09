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
	// Token: 0x02000139 RID: 313
	[UpdateInGroup(typeof(DurationLocks), OrderFirst = true)]
	public class DisableDurationLock : GameSystemBase
	{
		// Token: 0x060002C5 RID: 709 RVA: 0x0000E3E3 File Offset: 0x0000C5E3
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CTakesDuration) }));
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000E414 File Offset: 0x0000C614
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000E4A8 File Offset: 0x0000C6A8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DisableDurationLock.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000E4F8 File Offset: 0x0000C6F8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CTakesDuration>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000E55B File Offset: 0x0000C75B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000265$BurstDirectCall()
		{
			DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.Initialize();
		}

		// Token: 0x040002B5 RID: 693
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002B6 RID: 694
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200013B RID: 315
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002CE RID: 718 RVA: 0x0000E56E File Offset: 0x0000C76E
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration dur)
			{
				dur.IsLocked = false;
			}

			// Token: 0x060002CF RID: 719 RVA: 0x0000E578 File Offset: 0x0000C778
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002D0 RID: 720 RVA: 0x0000E5BC File Offset: 0x0000C7BC
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_dur.For(i));
				}
			}

			// Token: 0x060002D1 RID: 721 RVA: 0x0000E620 File Offset: 0x0000C820
			public void ScheduleTimeInitialize(DisableDurationLock componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060002D2 RID: 722 RVA: 0x0000E631 File Offset: 0x0000C831
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060002D3 RID: 723 RVA: 0x0000E63C File Offset: 0x0000C83C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002B9 RID: 697
			private DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002BA RID: 698
			[NativeDisableUnsafePtrRestriction]
			private unsafe DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002BB RID: 699
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040002BC RID: 700
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200013C RID: 316
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002D4 RID: 724 RVA: 0x0000E65D File Offset: 0x0000C85D
				public void ScheduleTimeInitialize(DisableDurationLock componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_dur.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060002D5 RID: 725 RVA: 0x0000E67C File Offset: 0x0000C87C
				public DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_dur = this.forParameter_dur.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002BD RID: 701
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002BE RID: 702
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_dur;

				// Token: 0x0200013D RID: 317
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040002BF RID: 703
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002C0 RID: 704
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_dur;
				}
			}

			// Token: 0x0200013E RID: 318
			// (Invoke) Token: 0x060002D7 RID: 727
			public unsafe delegate void RunWithoutJobSystem_00000265$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200013F RID: 319
			internal static class RunWithoutJobSystem_00000265$BurstDirectCall
			{
				// Token: 0x060002DA RID: 730 RVA: 0x0000E6C1 File Offset: 0x0000C8C1
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.Pointer == 0)
					{
						DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.DeferredCompilation, methodof(DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.Pointer;
				}

				// Token: 0x060002DB RID: 731 RVA: 0x0000E6F0 File Offset: 0x0000C8F0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060002DC RID: 732 RVA: 0x0000E708 File Offset: 0x0000C908
				public unsafe static void Constructor()
				{
					DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060002DD RID: 733 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060002DE RID: 734 RVA: 0x0000E719 File Offset: 0x0000C919
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000265$BurstDirectCall()
				{
					DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.Constructor();
				}

				// Token: 0x060002DF RID: 735 RVA: 0x0000E720 File Offset: 0x0000C920
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000265$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DisableDurationLock.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040002C1 RID: 705
				private static IntPtr Pointer;

				// Token: 0x040002C2 RID: 706
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
