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
	// Token: 0x02000145 RID: 325
	[UpdateInGroup(typeof(DurationLocks))]
	public class LockDurationByProvidedItem : GameSystemBase
	{
		// Token: 0x060002ED RID: 749 RVA: 0x0000EAF0 File Offset: 0x0000CCF0
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[]
			{
				typeof(CTakesDuration),
				typeof(CItemProvider),
				typeof(CDurationRequiresProvider)
			}));
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000EB58 File Offset: 0x0000CD58
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000EBEC File Offset: 0x0000CDEC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = LockDurationByProvidedItem.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000EC3C File Offset: 0x0000CE3C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CItemProvider>(),
				ComponentType.ReadOnly<CDurationRequiresProvider>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000ECBF File Offset: 0x0000CEBF
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000281$BurstDirectCall()
		{
			LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.Initialize();
		}

		// Token: 0x040002D2 RID: 722
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002D3 RID: 723
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000147 RID: 327
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002F6 RID: 758 RVA: 0x0000ECD2 File Offset: 0x0000CED2
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration, in CItemProvider provider, in CDurationRequiresProvider requires)
			{
				duration.IsLocked = duration.IsLocked || (provider.Maximum != 0 && provider.Available < requires.MinimumItems) || provider.ProvidedItem != requires.RequiredItem;
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x0000ED10 File Offset: 0x0000CF10
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002F8 RID: 760 RVA: 0x0000ED54 File Offset: 0x0000CF54
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_provider.For(i), runtimes.runtime_requires.For(i));
				}
			}

			// Token: 0x060002F9 RID: 761 RVA: 0x0000EDD6 File Offset: 0x0000CFD6
			public void ScheduleTimeInitialize(LockDurationByProvidedItem componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060002FA RID: 762 RVA: 0x0000EDE7 File Offset: 0x0000CFE7
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060002FB RID: 763 RVA: 0x0000EDF0 File Offset: 0x0000CFF0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002D6 RID: 726
			private LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002D7 RID: 727
			[NativeDisableUnsafePtrRestriction]
			private unsafe LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002D8 RID: 728
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040002D9 RID: 729
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000148 RID: 328
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002FC RID: 764 RVA: 0x0000EE11 File Offset: 0x0000D011
				public void ScheduleTimeInitialize(LockDurationByProvidedItem componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_requires.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060002FD RID: 765 RVA: 0x0000EE48 File Offset: 0x0000D048
				public LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_requires = this.forParameter_requires.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002DA RID: 730
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002DB RID: 731
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x040002DC RID: 732
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x040002DD RID: 733
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CDurationRequiresProvider> forParameter_requires;

				// Token: 0x02000149 RID: 329
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040002DE RID: 734
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002DF RID: 735
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x040002E0 RID: 736
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;

					// Token: 0x040002E1 RID: 737
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CDurationRequiresProvider>.Runtime runtime_requires;
				}
			}

			// Token: 0x0200014A RID: 330
			// (Invoke) Token: 0x060002FF RID: 767
			public unsafe delegate void RunWithoutJobSystem_00000281$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200014B RID: 331
			internal static class RunWithoutJobSystem_00000281$BurstDirectCall
			{
				// Token: 0x06000302 RID: 770 RVA: 0x0000EEB7 File Offset: 0x0000D0B7
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.Pointer == 0)
					{
						LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.DeferredCompilation, methodof(LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.Pointer;
				}

				// Token: 0x06000303 RID: 771 RVA: 0x0000EEE4 File Offset: 0x0000D0E4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000304 RID: 772 RVA: 0x0000EEFC File Offset: 0x0000D0FC
				public unsafe static void Constructor()
				{
					LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000305 RID: 773 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000306 RID: 774 RVA: 0x0000EF0D File Offset: 0x0000D10D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000281$BurstDirectCall()
				{
					LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.Constructor();
				}

				// Token: 0x06000307 RID: 775 RVA: 0x0000EF14 File Offset: 0x0000D114
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000281$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					LockDurationByProvidedItem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040002E2 RID: 738
				private static IntPtr Pointer;

				// Token: 0x040002E3 RID: 739
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
