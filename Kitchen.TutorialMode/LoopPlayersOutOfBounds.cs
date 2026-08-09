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
	// Token: 0x02000012 RID: 18
	public class LoopPlayersOutOfBounds : TutorialSystem
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00003134 File Offset: 0x00001334
		protected override void OnUpdate()
		{
			LoopPlayersOutOfBounds.<>c__DisplayClass0_0 CS$<>8__locals1 = default(LoopPlayersOutOfBounds.<>c__DisplayClass0_0);
			CS$<>8__locals1.bounds = base.Bounds;
			CS$<>8__locals1.bounds.Expand(new Vector3(3f, 0f, 2f));
			CS$<>8__locals1.bounds.Encapsulate(new Vector3(0f, 0f, CS$<>8__locals1.bounds.max.z + 3f));
			ForEachLambdaJobDescription entities = base.Entities;
			LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003248 File Offset: 0x00001448
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = LoopPlayersOutOfBounds.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003298 File Offset: 0x00001498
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

		// Token: 0x0600003E RID: 62 RVA: 0x0000330B File Offset: 0x0000150B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000003A$BurstDirectCall()
		{
			LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.Initialize();
		}

		// Token: 0x04000026 RID: 38
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000027 RID: 39
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000014 RID: 20
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000041 RID: 65 RVA: 0x00003328 File Offset: 0x00001528
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CPosition pos, in CPlayer player)
			{
				if (this.bounds.Contains(pos) || pos.ForceSnap)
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

			// Token: 0x06000042 RID: 66 RVA: 0x00003495 File Offset: 0x00001695
			public void ReadFromDisplayClass(ref LoopPlayersOutOfBounds.<>c__DisplayClass0_0 displayClass)
			{
				this.bounds = displayClass.bounds;
			}

			// Token: 0x06000043 RID: 67 RVA: 0x000034A3 File Offset: 0x000016A3
			public void WriteToDisplayClass(ref LoopPlayersOutOfBounds.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.bounds = this.bounds;
			}

			// Token: 0x06000044 RID: 68 RVA: 0x000034B4 File Offset: 0x000016B4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000045 RID: 69 RVA: 0x000034F8 File Offset: 0x000016F8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x06000046 RID: 70 RVA: 0x0000356B File Offset: 0x0000176B
			public void ScheduleTimeInitialize(LoopPlayersOutOfBounds componentSystem, ref LoopPlayersOutOfBounds.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000047 RID: 71 RVA: 0x00003583 File Offset: 0x00001783
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000048 RID: 72 RVA: 0x0000358C File Offset: 0x0000178C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000029 RID: 41
			public Bounds bounds;

			// Token: 0x0400002A RID: 42
			private LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400002B RID: 43
			[NativeDisableUnsafePtrRestriction]
			private unsafe LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400002C RID: 44
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400002D RID: 45
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000015 RID: 21
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000049 RID: 73 RVA: 0x000035AD File Offset: 0x000017AD
				public void ScheduleTimeInitialize(LoopPlayersOutOfBounds componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600004A RID: 74 RVA: 0x000035D8 File Offset: 0x000017D8
				public LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400002E RID: 46
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400002F RID: 47
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000030 RID: 48
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x02000016 RID: 22
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000031 RID: 49
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000032 RID: 50
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000033 RID: 51
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}

			// Token: 0x02000017 RID: 23
			// (Invoke) Token: 0x0600004C RID: 76
			public unsafe delegate void RunWithoutJobSystem_0000003A$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000018 RID: 24
			internal static class RunWithoutJobSystem_0000003A$BurstDirectCall
			{
				// Token: 0x0600004F RID: 79 RVA: 0x00003632 File Offset: 0x00001832
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.Pointer == 0)
					{
						LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.DeferredCompilation, methodof(LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.Pointer;
				}

				// Token: 0x06000050 RID: 80 RVA: 0x00003660 File Offset: 0x00001860
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000051 RID: 81 RVA: 0x00003678 File Offset: 0x00001878
				public unsafe static void Constructor()
				{
					LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000052 RID: 82 RVA: 0x00002E0E File Offset: 0x0000100E
				public static void Initialize()
				{
				}

				// Token: 0x06000053 RID: 83 RVA: 0x00003689 File Offset: 0x00001889
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000003A$BurstDirectCall()
				{
					LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.Constructor();
				}

				// Token: 0x06000054 RID: 84 RVA: 0x00003690 File Offset: 0x00001890
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000003A$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					LoopPlayersOutOfBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000034 RID: 52
				private static IntPtr Pointer;

				// Token: 0x04000035 RID: 53
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
