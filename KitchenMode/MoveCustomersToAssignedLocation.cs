using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000436 RID: 1078
	public class MoveCustomersToAssignedLocation : GameSystemBase
	{
		// Token: 0x06000BE1 RID: 3041 RVA: 0x000317F0 File Offset: 0x0002F9F0
		protected override void OnUpdate()
		{
			MoveCustomersToAssignedLocation.<>c__DisplayClass0_0 CS$<>8__locals1 = default(MoveCustomersToAssignedLocation.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00031944 File Offset: 0x0002FB44
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MoveCustomersToAssignedLocation.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = MoveCustomersToAssignedLocation.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x000319C0 File Offset: 0x0002FBC0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CAssignedTable>(),
				ComponentType.ReadOnly<CUpdateGroupInstruction>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00031A44 File Offset: 0x0002FC44
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAssignedStand>(),
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CUpdateGroupInstruction>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00031AC7 File Offset: 0x0002FCC7
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000097F$BurstDirectCall()
		{
			MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.Initialize();
		}

		// Token: 0x04000B40 RID: 2880
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000B41 RID: 2881
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000B42 RID: 2882
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000B43 RID: 2883
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000438 RID: 1080
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000BEA RID: 3050 RVA: 0x00031AF8 File Offset: 0x0002FCF8
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CGroupMember> group, in CAssignedTable table, in CUpdateGroupInstruction update)
			{
				DynamicBuffer<CTablePlace> dynamicBuffer = this._BufferFromEntity_CTablePlace_0[table];
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CGroupMember> dynamicBuffer2 = group;
					if (num2 >= dynamicBuffer2.Length)
					{
						break;
					}
					CPosition cposition = dynamicBuffer[num];
					dynamicBuffer2 = group;
					this.ecb.AddComponent<CMoveToLocation>(dynamicBuffer2[num], new CMoveToLocation
					{
						Location = cposition + cposition.Forward(0.1f),
						DesiredFacing = cposition + cposition.Forward(1f),
						StoppingDistance = 0f,
						Chair = dynamicBuffer[num].Chair
					});
					num++;
				}
				this.ecb.RemoveComponent<CUpdateGroupInstruction>(e);
			}

			// Token: 0x06000BEB RID: 3051 RVA: 0x00031BDB File Offset: 0x0002FDDB
			public void ReadFromDisplayClass(ref MoveCustomersToAssignedLocation.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000BEC RID: 3052 RVA: 0x00031BE9 File Offset: 0x0002FDE9
			public void WriteToDisplayClass(ref MoveCustomersToAssignedLocation.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000BED RID: 3053 RVA: 0x00031BF8 File Offset: 0x0002FDF8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000BEE RID: 3054 RVA: 0x00031C3C File Offset: 0x0002FE3C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					ref CAssignedTable ptr = ref runtimes.runtime_table.For(i);
					CUpdateGroupInstruction cupdateGroupInstruction = runtimes.runtime_update.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, in ptr, in cupdateGroupInstruction);
				}
			}

			// Token: 0x06000BEF RID: 3055 RVA: 0x00031CCE File Offset: 0x0002FECE
			public void ScheduleTimeInitialize(MoveCustomersToAssignedLocation componentSystem, ref MoveCustomersToAssignedLocation.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._BufferFromEntity_CTablePlace_0 = componentSystem.GetBufferFromEntity<CTablePlace>(false);
			}

			// Token: 0x06000BF0 RID: 3056 RVA: 0x00031CF3 File Offset: 0x0002FEF3
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000BF1 RID: 3057 RVA: 0x00031CFC File Offset: 0x0002FEFC
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000B46 RID: 2886
			public EntityCommandBuffer ecb;

			// Token: 0x04000B47 RID: 2887
			[NoAlias]
			private BufferFromEntity<CTablePlace> _BufferFromEntity_CTablePlace_0;

			// Token: 0x04000B48 RID: 2888
			private MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000B49 RID: 2889
			[NativeDisableUnsafePtrRestriction]
			private unsafe MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000B4A RID: 2890
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000B4B RID: 2891
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000439 RID: 1081
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000BF2 RID: 3058 RVA: 0x00031D1D File Offset: 0x0002FF1D
				public void ScheduleTimeInitialize(MoveCustomersToAssignedLocation componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_update.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000BF3 RID: 3059 RVA: 0x00031D54 File Offset: 0x0002FF54
				public MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table = this.forParameter_table.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_update = this.forParameter_update.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000B4C RID: 2892
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000B4D RID: 2893
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x04000B4E RID: 2894
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table;

				// Token: 0x04000B4F RID: 2895
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CUpdateGroupInstruction> forParameter_update;

				// Token: 0x0200043A RID: 1082
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000B50 RID: 2896
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000B51 RID: 2897
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;

					// Token: 0x04000B52 RID: 2898
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table;

					// Token: 0x04000B53 RID: 2899
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CUpdateGroupInstruction>.Runtime runtime_update;
				}
			}

			// Token: 0x0200043B RID: 1083
			// (Invoke) Token: 0x06000BF5 RID: 3061
			public unsafe delegate void RunWithoutJobSystem_0000097F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200043C RID: 1084
			internal static class RunWithoutJobSystem_0000097F$BurstDirectCall
			{
				// Token: 0x06000BF8 RID: 3064 RVA: 0x00031DC3 File Offset: 0x0002FFC3
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.Pointer == 0)
					{
						MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.DeferredCompilation, methodof(MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.Pointer;
				}

				// Token: 0x06000BF9 RID: 3065 RVA: 0x00031DF0 File Offset: 0x0002FFF0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000BFA RID: 3066 RVA: 0x00031E08 File Offset: 0x00030008
				public unsafe static void Constructor()
				{
					MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000BFB RID: 3067 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000BFC RID: 3068 RVA: 0x00031E19 File Offset: 0x00030019
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000097F$BurstDirectCall()
				{
					MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.Constructor();
				}

				// Token: 0x06000BFD RID: 3069 RVA: 0x00031E20 File Offset: 0x00030020
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000097F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000B54 RID: 2900
				private static IntPtr Pointer;

				// Token: 0x04000B55 RID: 2901
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x0200043D RID: 1085
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000BFE RID: 3070 RVA: 0x00031E54 File Offset: 0x00030054
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CGroupMember> group_members, in CAssignedStand stand, in CUpdateGroupInstruction update)
			{
				CHostStandQueueLocation chostStandQueueLocation;
				if (!this.<>4__this.Require<CHostStandQueueLocation>(stand, out chostStandQueueLocation))
				{
					return;
				}
				CPosition cposition;
				if (!this.<>4__this.Require<CPosition>(stand, out cposition))
				{
					return;
				}
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CGroupMember> dynamicBuffer = group_members;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					float num3 = 0.3f;
					float num4 = 6.2831855f;
					dynamicBuffer = group_members;
					float num5 = num4 / (float)dynamicBuffer.Length * (float)num;
					Vector3 vector = new Vector3(num3 * math.sin(num5), 0f, num3 * math.cos(num5));
					dynamicBuffer = group_members;
					this.ecb.SetComponent<CMoveToLocation>(dynamicBuffer[num], new CMoveToLocation
					{
						Location = chostStandQueueLocation.Location + vector,
						DesiredFacing = cposition,
						StoppingDistance = 0.25f
					});
					num++;
				}
				this.ecb.RemoveComponent<CUpdateGroupInstruction>(e);
			}

			// Token: 0x06000BFF RID: 3071 RVA: 0x00031F59 File Offset: 0x00030159
			public void ReadFromDisplayClass(ref MoveCustomersToAssignedLocation.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000C00 RID: 3072 RVA: 0x00031F73 File Offset: 0x00030173
			public void WriteToDisplayClass(ref MoveCustomersToAssignedLocation.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000C01 RID: 3073 RVA: 0x00031F90 File Offset: 0x00030190
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000C02 RID: 3074 RVA: 0x00031FD4 File Offset: 0x000301D4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group_members.For(i);
					ref CAssignedStand ptr = ref runtimes.runtime_stand.For(i);
					CUpdateGroupInstruction cupdateGroupInstruction = runtimes.runtime_update.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, in ptr, in cupdateGroupInstruction);
				}
			}

			// Token: 0x06000C03 RID: 3075 RVA: 0x00032066 File Offset: 0x00030266
			public void ScheduleTimeInitialize(MoveCustomersToAssignedLocation componentSystem, ref MoveCustomersToAssignedLocation.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000C04 RID: 3076 RVA: 0x00032080 File Offset: 0x00030280
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000B56 RID: 2902
			public MoveCustomersToAssignedLocation <>4__this;

			// Token: 0x04000B57 RID: 2903
			public EntityCommandBuffer ecb;

			// Token: 0x04000B58 RID: 2904
			private MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000B59 RID: 2905
			[NativeDisableUnsafePtrRestriction]
			private unsafe MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000B5A RID: 2906
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200043E RID: 1086
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000C05 RID: 3077 RVA: 0x000320A1 File Offset: 0x000302A1
				public void ScheduleTimeInitialize(MoveCustomersToAssignedLocation componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group_members.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_stand.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_update.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000C06 RID: 3078 RVA: 0x000320D8 File Offset: 0x000302D8
				public MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MoveCustomersToAssignedLocation.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group_members = this.forParameter_group_members.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_stand = this.forParameter_stand.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_update = this.forParameter_update.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000B5B RID: 2907
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000B5C RID: 2908
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group_members;

				// Token: 0x04000B5D RID: 2909
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAssignedStand> forParameter_stand;

				// Token: 0x04000B5E RID: 2910
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CUpdateGroupInstruction> forParameter_update;

				// Token: 0x0200043F RID: 1087
				public struct Runtimes
				{
					// Token: 0x04000B5F RID: 2911
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000B60 RID: 2912
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group_members;

					// Token: 0x04000B61 RID: 2913
					public LambdaParameterValueProvider_IComponentData<CAssignedStand>.Runtime runtime_stand;

					// Token: 0x04000B62 RID: 2914
					public LambdaParameterValueProvider_IComponentData_Tag<CUpdateGroupInstruction>.Runtime runtime_update;
				}
			}
		}
	}
}
