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
	// Token: 0x0200000B RID: 11
	[UpdateInGroup(typeof(DestructionGroup))]
	public class DespawnCustomerGroupsTutorial : TutorialSystem
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002C50 File Offset: 0x00000E50
		protected override void OnUpdate()
		{
			DespawnCustomerGroupsTutorial.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DespawnCustomerGroupsTutorial.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.DestructionGroup);
			CS$<>8__locals1.bounds = new Bounds(Vector3.zero, new Vector3(20f, 10f, 20f));
			ForEachLambdaJobDescription entities = base.Entities;
			DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002D44 File Offset: 0x00000F44
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DespawnCustomerGroupsTutorial.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002D94 File Offset: 0x00000F94
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CGroupLeaving>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002E07 File Offset: 0x00001007
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000002B$BurstDirectCall()
		{
			DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.Initialize();
		}

		// Token: 0x04000012 RID: 18
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000013 RID: 19
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200000D RID: 13
		[NoAlias]
		[DOTSCompilerGenerated]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000026 RID: 38 RVA: 0x00002E24 File Offset: 0x00001024
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CGroupMember> group, in CGroupLeaving leaving)
			{
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CGroupMember> dynamicBuffer = group;
					if (num2 >= dynamicBuffer.Length)
					{
						goto Block_2;
					}
					dynamicBuffer = group;
					CGroupMember cgroupMember = dynamicBuffer[num];
					CPosition cposition = this._ComponentDataFromEntity_CPosition_0[cgroupMember];
					if (this.bounds.Contains(cposition))
					{
						break;
					}
					num++;
				}
				return;
				Block_2:
				this.ecb.DestroyEntity(e);
				int num3 = 0;
				for (;;)
				{
					int num4 = num3;
					DynamicBuffer<CGroupMember> dynamicBuffer = group;
					if (num4 >= dynamicBuffer.Length)
					{
						break;
					}
					dynamicBuffer = group;
					CGroupMember cgroupMember2 = dynamicBuffer[num3];
					this.ecb.DestroyEntity(cgroupMember2);
					num3++;
				}
			}

			// Token: 0x06000027 RID: 39 RVA: 0x00002ECE File Offset: 0x000010CE
			public void ReadFromDisplayClass(ref DespawnCustomerGroupsTutorial.<>c__DisplayClass0_0 displayClass)
			{
				this.bounds = displayClass.bounds;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00002EE8 File Offset: 0x000010E8
			public void WriteToDisplayClass(ref DespawnCustomerGroupsTutorial.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.bounds = this.bounds;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000029 RID: 41 RVA: 0x00002F04 File Offset: 0x00001104
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600002A RID: 42 RVA: 0x00002F48 File Offset: 0x00001148
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					CGroupLeaving cgroupLeaving = runtimes.runtime_leaving.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, in cgroupLeaving);
				}
			}

			// Token: 0x0600002B RID: 43 RVA: 0x00002FCB File Offset: 0x000011CB
			public void ScheduleTimeInitialize(DespawnCustomerGroupsTutorial componentSystem, ref DespawnCustomerGroupsTutorial.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x0600002C RID: 44 RVA: 0x00002FF0 File Offset: 0x000011F0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600002D RID: 45 RVA: 0x00002FFC File Offset: 0x000011FC
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000017 RID: 23
			public Bounds bounds;

			// Token: 0x04000018 RID: 24
			public EntityCommandBuffer ecb;

			// Token: 0x04000019 RID: 25
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x0400001A RID: 26
			private DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400001B RID: 27
			[NativeDisableUnsafePtrRestriction]
			private unsafe DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400001C RID: 28
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400001D RID: 29
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200000E RID: 14
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600002E RID: 46 RVA: 0x0000301D File Offset: 0x0000121D
				public void ScheduleTimeInitialize(DespawnCustomerGroupsTutorial componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_leaving.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600002F RID: 47 RVA: 0x00003048 File Offset: 0x00001248
				public DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_leaving = this.forParameter_leaving.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400001E RID: 30
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400001F RID: 31
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x04000020 RID: 32
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CGroupLeaving> forParameter_leaving;

				// Token: 0x0200000F RID: 15
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000021 RID: 33
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000022 RID: 34
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;

					// Token: 0x04000023 RID: 35
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CGroupLeaving>.Runtime runtime_leaving;
				}
			}

			// Token: 0x02000010 RID: 16
			// (Invoke) Token: 0x06000031 RID: 49
			public unsafe delegate void RunWithoutJobSystem_0000002B$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000011 RID: 17
			internal static class RunWithoutJobSystem_0000002B$BurstDirectCall
			{
				// Token: 0x06000034 RID: 52 RVA: 0x000030A2 File Offset: 0x000012A2
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.Pointer == 0)
					{
						DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.DeferredCompilation, methodof(DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.Pointer;
				}

				// Token: 0x06000035 RID: 53 RVA: 0x000030D0 File Offset: 0x000012D0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000036 RID: 54 RVA: 0x000030E8 File Offset: 0x000012E8
				public unsafe static void Constructor()
				{
					DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000037 RID: 55 RVA: 0x00002E0E File Offset: 0x0000100E
				public static void Initialize()
				{
				}

				// Token: 0x06000038 RID: 56 RVA: 0x000030F9 File Offset: 0x000012F9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000002B$BurstDirectCall()
				{
					DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.Constructor();
				}

				// Token: 0x06000039 RID: 57 RVA: 0x00003100 File Offset: 0x00001300
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000002B$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DespawnCustomerGroupsTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000024 RID: 36
				private static IntPtr Pointer;

				// Token: 0x04000025 RID: 37
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
