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
	// Token: 0x02000014 RID: 20
	[UpdateInGroup(typeof(DestructionGroup))]
	public class DespawnCustomerGroups : RestaurantSystem
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00003674 File Offset: 0x00001874
		protected override void OnUpdate()
		{
			DespawnCustomerGroups.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DespawnCustomerGroups.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.DestructionGroup);
			CS$<>8__locals1.bounds = new Bounds(Vector3.zero, new Vector3(20f, 10f, 20f));
			ForEachLambdaJobDescription entities = base.Entities;
			DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003768 File Offset: 0x00001968
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DespawnCustomerGroups.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000037B8 File Offset: 0x000019B8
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

		// Token: 0x0600002A RID: 42 RVA: 0x0000382B File Offset: 0x00001A2B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000032$BurstDirectCall()
		{
			DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.Initialize();
		}

		// Token: 0x0400001C RID: 28
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400001D RID: 29
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000016 RID: 22
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600002D RID: 45 RVA: 0x00003848 File Offset: 0x00001A48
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

			// Token: 0x0600002E RID: 46 RVA: 0x000038F2 File Offset: 0x00001AF2
			public void ReadFromDisplayClass(ref DespawnCustomerGroups.<>c__DisplayClass0_0 displayClass)
			{
				this.bounds = displayClass.bounds;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600002F RID: 47 RVA: 0x0000390C File Offset: 0x00001B0C
			public void WriteToDisplayClass(ref DespawnCustomerGroups.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.bounds = this.bounds;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000030 RID: 48 RVA: 0x00003928 File Offset: 0x00001B28
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000031 RID: 49 RVA: 0x0000396C File Offset: 0x00001B6C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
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

			// Token: 0x06000032 RID: 50 RVA: 0x000039EF File Offset: 0x00001BEF
			public void ScheduleTimeInitialize(DespawnCustomerGroups componentSystem, ref DespawnCustomerGroups.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x06000033 RID: 51 RVA: 0x00003A14 File Offset: 0x00001C14
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000034 RID: 52 RVA: 0x00003A20 File Offset: 0x00001C20
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000021 RID: 33
			public Bounds bounds;

			// Token: 0x04000022 RID: 34
			public EntityCommandBuffer ecb;

			// Token: 0x04000023 RID: 35
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x04000024 RID: 36
			private DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000025 RID: 37
			[NativeDisableUnsafePtrRestriction]
			private unsafe DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000026 RID: 38
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000027 RID: 39
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000017 RID: 23
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000035 RID: 53 RVA: 0x00003A41 File Offset: 0x00001C41
				public void ScheduleTimeInitialize(DespawnCustomerGroups componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_leaving.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000036 RID: 54 RVA: 0x00003A6C File Offset: 0x00001C6C
				public DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_leaving = this.forParameter_leaving.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000028 RID: 40
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000029 RID: 41
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x0400002A RID: 42
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CGroupLeaving> forParameter_leaving;

				// Token: 0x02000018 RID: 24
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400002B RID: 43
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400002C RID: 44
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;

					// Token: 0x0400002D RID: 45
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CGroupLeaving>.Runtime runtime_leaving;
				}
			}

			// Token: 0x02000019 RID: 25
			// (Invoke) Token: 0x06000038 RID: 56
			public unsafe delegate void RunWithoutJobSystem_00000032$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200001A RID: 26
			internal static class RunWithoutJobSystem_00000032$BurstDirectCall
			{
				// Token: 0x0600003B RID: 59 RVA: 0x00003AC6 File Offset: 0x00001CC6
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.Pointer == 0)
					{
						DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.DeferredCompilation, methodof(DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.Pointer;
				}

				// Token: 0x0600003C RID: 60 RVA: 0x00003AF4 File Offset: 0x00001CF4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600003D RID: 61 RVA: 0x00003B0C File Offset: 0x00001D0C
				public unsafe static void Constructor()
				{
					DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600003E RID: 62 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x0600003F RID: 63 RVA: 0x00003B1D File Offset: 0x00001D1D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000032$BurstDirectCall()
				{
					DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.Constructor();
				}

				// Token: 0x06000040 RID: 64 RVA: 0x00003B24 File Offset: 0x00001D24
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000032$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DespawnCustomerGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400002E RID: 46
				private static IntPtr Pointer;

				// Token: 0x0400002F RID: 47
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
