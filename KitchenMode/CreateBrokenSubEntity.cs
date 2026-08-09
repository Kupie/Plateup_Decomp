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
	// Token: 0x02000515 RID: 1301
	public class CreateBrokenSubEntity : GameSystemBase
	{
		// Token: 0x06000EC3 RID: 3779 RVA: 0x0003F148 File Offset: 0x0003D348
		protected override void OnUpdate()
		{
			CreateBrokenSubEntity.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CreateBrokenSubEntity.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.broken_id = AssetReference.Broken;
			ForEachLambdaJobDescription entities = base.Entities;
			CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0003F224 File Offset: 0x0003D424
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateBrokenSubEntity.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0003F274 File Offset: 0x0003D474
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CIsBroken>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CHasBrokenSubEntity>(),
				ComponentType.ReadWrite<CIsOnFire>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0003F31A File Offset: 0x0003D51A
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000BCF$BurstDirectCall()
		{
			CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.Initialize();
		}

		// Token: 0x04000E16 RID: 3606
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000E17 RID: 3607
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000517 RID: 1303
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000ECA RID: 3786 RVA: 0x0003F338 File Offset: 0x0003D538
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CPosition pos, in CIsBroken broken)
			{
				Entity entity = this.ecb.CreateEntity();
				this.ecb.AddComponent<CCreateAppliance>(entity, new CCreateAppliance
				{
					ID = this.broken_id
				});
				if (!this._ComponentDataFromEntity_CPermanentlyBroken_0.HasComponent(e))
				{
					this.ecb.AddComponent<CDurationInteractionProxy>(entity, new CDurationInteractionProxy
					{
						Proxy = e
					});
				}
				this.ecb.AddComponent<CBrokenEntity>(entity, default(CBrokenEntity));
				this.ecb.AddComponent<CDoesNotOccupy>(entity, default(CDoesNotOccupy));
				this.ecb.AddComponent<CPosition>(entity, pos);
				this.ecb.AddComponent<CHasBrokenSubEntity>(e, entity);
			}

			// Token: 0x06000ECB RID: 3787 RVA: 0x0003F3EE File Offset: 0x0003D5EE
			public void ReadFromDisplayClass(ref CreateBrokenSubEntity.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.broken_id = displayClass.broken_id;
			}

			// Token: 0x06000ECC RID: 3788 RVA: 0x0003F408 File Offset: 0x0003D608
			public void WriteToDisplayClass(ref CreateBrokenSubEntity.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.broken_id = this.broken_id;
			}

			// Token: 0x06000ECD RID: 3789 RVA: 0x0003F424 File Offset: 0x0003D624
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000ECE RID: 3790 RVA: 0x0003F468 File Offset: 0x0003D668
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPosition ptr = ref runtimes.runtime_pos.For(i);
					CIsBroken cisBroken = runtimes.runtime_broken.For(i);
					this.OriginalLambdaBody(entity, in ptr, in cisBroken);
				}
			}

			// Token: 0x06000ECF RID: 3791 RVA: 0x0003F4E3 File Offset: 0x0003D6E3
			public void ScheduleTimeInitialize(CreateBrokenSubEntity componentSystem, ref CreateBrokenSubEntity.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPermanentlyBroken_0 = componentSystem.GetComponentDataFromEntity<CPermanentlyBroken>(true);
			}

			// Token: 0x06000ED0 RID: 3792 RVA: 0x0003F508 File Offset: 0x0003D708
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000ED1 RID: 3793 RVA: 0x0003F514 File Offset: 0x0003D714
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E1B RID: 3611
			public EntityCommandBuffer ecb;

			// Token: 0x04000E1C RID: 3612
			public int broken_id;

			// Token: 0x04000E1D RID: 3613
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPermanentlyBroken> _ComponentDataFromEntity_CPermanentlyBroken_0;

			// Token: 0x04000E1E RID: 3614
			private CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E1F RID: 3615
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E20 RID: 3616
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000E21 RID: 3617
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000518 RID: 1304
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000ED2 RID: 3794 RVA: 0x0003F535 File Offset: 0x0003D735
				public void ScheduleTimeInitialize(CreateBrokenSubEntity componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_broken.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000ED3 RID: 3795 RVA: 0x0003F560 File Offset: 0x0003D760
				public CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_broken = this.forParameter_broken.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E22 RID: 3618
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000E23 RID: 3619
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000E24 RID: 3620
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CIsBroken> forParameter_broken;

				// Token: 0x02000519 RID: 1305
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000E25 RID: 3621
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000E26 RID: 3622
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000E27 RID: 3623
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CIsBroken>.Runtime runtime_broken;
				}
			}

			// Token: 0x0200051A RID: 1306
			// (Invoke) Token: 0x06000ED5 RID: 3797
			public unsafe delegate void RunWithoutJobSystem_00000BCF$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200051B RID: 1307
			internal static class RunWithoutJobSystem_00000BCF$BurstDirectCall
			{
				// Token: 0x06000ED8 RID: 3800 RVA: 0x0003F5BA File Offset: 0x0003D7BA
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.Pointer == 0)
					{
						CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.DeferredCompilation, methodof(CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.Pointer;
				}

				// Token: 0x06000ED9 RID: 3801 RVA: 0x0003F5E8 File Offset: 0x0003D7E8
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000EDA RID: 3802 RVA: 0x0003F600 File Offset: 0x0003D800
				public unsafe static void Constructor()
				{
					CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000EDB RID: 3803 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000EDC RID: 3804 RVA: 0x0003F611 File Offset: 0x0003D811
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000BCF$BurstDirectCall()
				{
					CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.Constructor();
				}

				// Token: 0x06000EDD RID: 3805 RVA: 0x0003F618 File Offset: 0x0003D818
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BCF$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CreateBrokenSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000E28 RID: 3624
				private static IntPtr Pointer;

				// Token: 0x04000E29 RID: 3625
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
