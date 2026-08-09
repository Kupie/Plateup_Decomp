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
	// Token: 0x0200051C RID: 1308
	public class CreateFireSubEntity : GameSystemBase
	{
		// Token: 0x06000EDE RID: 3806 RVA: 0x0003F64C File Offset: 0x0003D84C
		protected override void OnUpdate()
		{
			CreateFireSubEntity.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CreateFireSubEntity.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.fire_id = AssetReference.Fire;
			ForEachLambdaJobDescription entities = base.Entities;
			CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0003F71C File Offset: 0x0003D91C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateFireSubEntity.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0003F76C File Offset: 0x0003D96C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CIsOnFire>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHasFireSubEntity>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0003F802 File Offset: 0x0003DA02
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000BDE$BurstDirectCall()
		{
			CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.Initialize();
		}

		// Token: 0x04000E2A RID: 3626
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000E2B RID: 3627
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200051E RID: 1310
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000EE5 RID: 3813 RVA: 0x0003F820 File Offset: 0x0003DA20
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CPosition pos, in CIsOnFire fire)
			{
				Entity entity = this.ecb.CreateEntity();
				this.ecb.AddComponent<CCreateAppliance>(entity, new CCreateAppliance
				{
					ID = this.fire_id
				});
				this.ecb.AddComponent<CDurationInteractionProxy>(entity, new CDurationInteractionProxy
				{
					Proxy = e
				});
				this.ecb.AddComponent<CFire>(entity, default(CFire));
				this.ecb.AddComponent<CDoesNotOccupy>(entity, default(CDoesNotOccupy));
				this.ecb.AddComponent<CPosition>(entity, pos);
				this.ecb.AddComponent<CHasFireSubEntity>(e, entity);
			}

			// Token: 0x06000EE6 RID: 3814 RVA: 0x0003F8C7 File Offset: 0x0003DAC7
			public void ReadFromDisplayClass(ref CreateFireSubEntity.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.fire_id = displayClass.fire_id;
			}

			// Token: 0x06000EE7 RID: 3815 RVA: 0x0003F8E1 File Offset: 0x0003DAE1
			public void WriteToDisplayClass(ref CreateFireSubEntity.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.fire_id = this.fire_id;
			}

			// Token: 0x06000EE8 RID: 3816 RVA: 0x0003F8FC File Offset: 0x0003DAFC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000EE9 RID: 3817 RVA: 0x0003F940 File Offset: 0x0003DB40
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPosition ptr = ref runtimes.runtime_pos.For(i);
					CIsOnFire cisOnFire = runtimes.runtime_fire.For(i);
					this.OriginalLambdaBody(entity, in ptr, in cisOnFire);
				}
			}

			// Token: 0x06000EEA RID: 3818 RVA: 0x0003F9BB File Offset: 0x0003DBBB
			public void ScheduleTimeInitialize(CreateFireSubEntity componentSystem, ref CreateFireSubEntity.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000EEB RID: 3819 RVA: 0x0003F9D3 File Offset: 0x0003DBD3
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000EEC RID: 3820 RVA: 0x0003F9DC File Offset: 0x0003DBDC
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E2E RID: 3630
			public EntityCommandBuffer ecb;

			// Token: 0x04000E2F RID: 3631
			public int fire_id;

			// Token: 0x04000E30 RID: 3632
			private CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E31 RID: 3633
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E32 RID: 3634
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000E33 RID: 3635
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200051F RID: 1311
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000EED RID: 3821 RVA: 0x0003F9FD File Offset: 0x0003DBFD
				public void ScheduleTimeInitialize(CreateFireSubEntity componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_fire.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000EEE RID: 3822 RVA: 0x0003FA28 File Offset: 0x0003DC28
				public CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_fire = this.forParameter_fire.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E34 RID: 3636
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000E35 RID: 3637
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000E36 RID: 3638
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CIsOnFire> forParameter_fire;

				// Token: 0x02000520 RID: 1312
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000E37 RID: 3639
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000E38 RID: 3640
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000E39 RID: 3641
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CIsOnFire>.Runtime runtime_fire;
				}
			}

			// Token: 0x02000521 RID: 1313
			// (Invoke) Token: 0x06000EF0 RID: 3824
			public unsafe delegate void RunWithoutJobSystem_00000BDE$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000522 RID: 1314
			internal static class RunWithoutJobSystem_00000BDE$BurstDirectCall
			{
				// Token: 0x06000EF3 RID: 3827 RVA: 0x0003FA82 File Offset: 0x0003DC82
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.Pointer == 0)
					{
						CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.DeferredCompilation, methodof(CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.Pointer;
				}

				// Token: 0x06000EF4 RID: 3828 RVA: 0x0003FAB0 File Offset: 0x0003DCB0
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000EF5 RID: 3829 RVA: 0x0003FAC8 File Offset: 0x0003DCC8
				public unsafe static void Constructor()
				{
					CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000EF6 RID: 3830 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000EF7 RID: 3831 RVA: 0x0003FAD9 File Offset: 0x0003DCD9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000BDE$BurstDirectCall()
				{
					CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.Constructor();
				}

				// Token: 0x06000EF8 RID: 3832 RVA: 0x0003FAE0 File Offset: 0x0003DCE0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000BDE$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CreateFireSubEntity.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000E3A RID: 3642
				private static IntPtr Pointer;

				// Token: 0x04000E3B RID: 3643
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
