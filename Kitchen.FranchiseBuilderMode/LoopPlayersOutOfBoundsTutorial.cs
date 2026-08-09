using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000017 RID: 23
	public class LoopPlayersOutOfBoundsTutorial : FranchiseBuilderSystem
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00003C44 File Offset: 0x00001E44
		protected override void OnUpdate()
		{
			LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass0_0 CS$<>8__locals1 = default(LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass0_0);
			CS$<>8__locals1.bounds = base.Bounds;
			ForEachLambdaJobDescription entities = base.Entities;
			LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003D00 File Offset: 0x00001F00
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = LoopPlayersOutOfBoundsTutorial.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003D50 File Offset: 0x00001F50
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadOnly<CPlayer>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003DC3 File Offset: 0x00001FC3
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000053$BurstDirectCall()
		{
			LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.Initialize();
		}

		// Token: 0x04000039 RID: 57
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400003A RID: 58
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000019 RID: 25
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600004E RID: 78 RVA: 0x00003DE0 File Offset: 0x00001FE0
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CPosition pos, in CPlayer player)
			{
				if (this.bounds.Contains(pos))
				{
					return;
				}
				if (pos.Position.x > this.bounds.max.x)
				{
					pos.Position = new Vector3(this.bounds.min.x + 0.1f, 0f, pos.Position.z);
				}
				if (pos.Position.x < this.bounds.min.x)
				{
					pos.Position = new Vector3(this.bounds.max.x - 0.1f, 0f, pos.Position.z);
				}
				if (pos.Position.z > this.bounds.max.z)
				{
					pos.Position = new Vector3(pos.Position.x, 0f, this.bounds.min.z + 0.1f);
				}
				if (pos.Position.z < this.bounds.min.z)
				{
					pos.Position = new Vector3(pos.Position.x, 0f, this.bounds.max.z - 0.1f);
				}
				pos.ForceSnap = true;
			}

			// Token: 0x0600004F RID: 79 RVA: 0x00003F45 File Offset: 0x00002145
			public void ReadFromDisplayClass(ref LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass0_0 displayClass)
			{
				this.bounds = displayClass.bounds;
			}

			// Token: 0x06000050 RID: 80 RVA: 0x00003F53 File Offset: 0x00002153
			public void WriteToDisplayClass(ref LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.bounds = this.bounds;
			}

			// Token: 0x06000051 RID: 81 RVA: 0x00003F64 File Offset: 0x00002164
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000052 RID: 82 RVA: 0x00003FA8 File Offset: 0x000021A8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x06000053 RID: 83 RVA: 0x0000401B File Offset: 0x0000221B
			public void ScheduleTimeInitialize(LoopPlayersOutOfBoundsTutorial componentSystem, ref LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000054 RID: 84 RVA: 0x00004033 File Offset: 0x00002233
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000055 RID: 85 RVA: 0x0000403C File Offset: 0x0000223C
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400003C RID: 60
			public Bounds bounds;

			// Token: 0x0400003D RID: 61
			private LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400003E RID: 62
			[NativeDisableUnsafePtrRestriction]
			private unsafe LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400003F RID: 63
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000040 RID: 64
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200001A RID: 26
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000056 RID: 86 RVA: 0x0000405D File Offset: 0x0000225D
				public void ScheduleTimeInitialize(LoopPlayersOutOfBoundsTutorial componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000057 RID: 87 RVA: 0x00004088 File Offset: 0x00002288
				public LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000041 RID: 65
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000042 RID: 66
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000043 RID: 67
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x0200001B RID: 27
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000044 RID: 68
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000045 RID: 69
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000046 RID: 70
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}

			// Token: 0x0200001C RID: 28
			// (Invoke) Token: 0x06000059 RID: 89
			public unsafe delegate void RunWithoutJobSystem_00000053$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200001D RID: 29
			internal static class RunWithoutJobSystem_00000053$BurstDirectCall
			{
				// Token: 0x0600005C RID: 92 RVA: 0x000040E2 File Offset: 0x000022E2
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.Pointer == 0)
					{
						LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.DeferredCompilation, methodof(LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.Pointer;
				}

				// Token: 0x0600005D RID: 93 RVA: 0x00004110 File Offset: 0x00002310
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600005E RID: 94 RVA: 0x00004128 File Offset: 0x00002328
				public unsafe static void Constructor()
				{
					LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600005F RID: 95 RVA: 0x000032EE File Offset: 0x000014EE
				public static void Initialize()
				{
				}

				// Token: 0x06000060 RID: 96 RVA: 0x00004139 File Offset: 0x00002339
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000053$BurstDirectCall()
				{
					LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.Constructor();
				}

				// Token: 0x06000061 RID: 97 RVA: 0x00004140 File Offset: 0x00002340
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000053$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					LoopPlayersOutOfBoundsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000047 RID: 71
				private static IntPtr Pointer;

				// Token: 0x04000048 RID: 72
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
