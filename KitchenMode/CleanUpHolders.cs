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
	// Token: 0x0200061D RID: 1565
	[UpdateInGroup(typeof(CleanUpGroup))]
	public class CleanUpHolders : GenericSystemBase
	{
		// Token: 0x060011D2 RID: 4562 RVA: 0x0004D9E4 File Offset: 0x0004BBE4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			ForEachLambdaJobDescription entities2 = base.Entities;
			CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x0004DB24 File Offset: 0x0004BD24
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CleanUpHolders.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = CleanUpHolders.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x0004DBB0 File Offset: 0x0004BDB0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemHolder>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x0004DC14 File Offset: 0x0004BE14
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CHeldBy>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x0004DC77 File Offset: 0x0004BE77
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000E65$BurstDirectCall()
		{
			CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.Initialize();
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x0004DC7E File Offset: 0x0004BE7E
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_00000E6C$BurstDirectCall()
		{
			CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.Initialize();
		}

		// Token: 0x040011AA RID: 4522
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040011AB RID: 4523
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040011AC RID: 4524
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040011AD RID: 4525
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x0200061E RID: 1566
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060011DB RID: 4571 RVA: 0x0004DC88 File Offset: 0x0004BE88
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private void OriginalLambdaBody(Entity e, ref CItemHolder holder)
			{
				if (holder.HeldItem == default(Entity))
				{
					return;
				}
				Entity heldItem = holder.HeldItem;
				if (!this._ComponentDataFromEntity_CHeldBy_0.HasComponent(heldItem))
				{
					holder.HeldItem = default(Entity);
					return;
				}
				if (this._ComponentDataFromEntity_CHeldBy_0[heldItem].Holder != e)
				{
					holder.HeldItem = default(Entity);
				}
			}

			// Token: 0x060011DC RID: 4572 RVA: 0x0004DCF4 File Offset: 0x0004BEF4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060011DD RID: 4573 RVA: 0x0004DD38 File Offset: 0x0004BF38
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x060011DE RID: 4574 RVA: 0x0004DD9C File Offset: 0x0004BF9C
			public void ScheduleTimeInitialize(CleanUpHolders componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this._ComponentDataFromEntity_CHeldBy_0 = componentSystem.GetComponentDataFromEntity<CHeldBy>(true);
			}

			// Token: 0x060011DF RID: 4575 RVA: 0x0004DDBA File Offset: 0x0004BFBA
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060011E0 RID: 4576 RVA: 0x0004DDC4 File Offset: 0x0004BFC4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040011AE RID: 4526
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CHeldBy> _ComponentDataFromEntity_CHeldBy_0;

			// Token: 0x040011AF RID: 4527
			private CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040011B0 RID: 4528
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040011B1 RID: 4529
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040011B2 RID: 4530
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200061F RID: 1567
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060011E1 RID: 4577 RVA: 0x0004DDE5 File Offset: 0x0004BFE5
				public void ScheduleTimeInitialize(CleanUpHolders componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060011E2 RID: 4578 RVA: 0x0004DE04 File Offset: 0x0004C004
				public CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040011B3 RID: 4531
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040011B4 RID: 4532
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x02000620 RID: 1568
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040011B5 RID: 4533
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040011B6 RID: 4534
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;
				}
			}

			// Token: 0x02000621 RID: 1569
			// (Invoke) Token: 0x060011E4 RID: 4580
			public unsafe delegate void RunWithoutJobSystem_00000E65$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000622 RID: 1570
			internal static class RunWithoutJobSystem_00000E65$BurstDirectCall
			{
				// Token: 0x060011E7 RID: 4583 RVA: 0x0004DE49 File Offset: 0x0004C049
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.Pointer == 0)
					{
						CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.DeferredCompilation, methodof(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.Pointer;
				}

				// Token: 0x060011E8 RID: 4584 RVA: 0x0004DE78 File Offset: 0x0004C078
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060011E9 RID: 4585 RVA: 0x0004DE90 File Offset: 0x0004C090
				public unsafe static void Constructor()
				{
					CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060011EA RID: 4586 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060011EB RID: 4587 RVA: 0x0004DEA1 File Offset: 0x0004C0A1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000E65$BurstDirectCall()
				{
					CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.Constructor();
				}

				// Token: 0x060011EC RID: 4588 RVA: 0x0004DEA8 File Offset: 0x0004C0A8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E65$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040011B7 RID: 4535
				private static IntPtr Pointer;

				// Token: 0x040011B8 RID: 4536
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x02000623 RID: 1571
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060011ED RID: 4589 RVA: 0x0004DEDC File Offset: 0x0004C0DC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private void OriginalLambdaBody(Entity e, ref CHeldBy held_by)
			{
				if (held_by.Holder == default(Entity))
				{
					return;
				}
				Entity holder = held_by.Holder;
				if (!this._ComponentDataFromEntity_CItemHolder_0.HasComponent(holder))
				{
					held_by.Holder = default(Entity);
					return;
				}
				if (this._ComponentDataFromEntity_CItemHolder_0[holder].HeldItem != e)
				{
					this._ComponentDataFromEntity_CItemHolder_0[holder] = e;
				}
			}

			// Token: 0x060011EE RID: 4590 RVA: 0x0004DF50 File Offset: 0x0004C150
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060011EF RID: 4591 RVA: 0x0004DF94 File Offset: 0x0004C194
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_held_by.For(i));
				}
			}

			// Token: 0x060011F0 RID: 4592 RVA: 0x0004DFF8 File Offset: 0x0004C1F8
			public void ScheduleTimeInitialize(CleanUpHolders componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this._ComponentDataFromEntity_CItemHolder_0 = componentSystem.GetComponentDataFromEntity<CItemHolder>(false);
			}

			// Token: 0x060011F1 RID: 4593 RVA: 0x0004E016 File Offset: 0x0004C216
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060011F2 RID: 4594 RVA: 0x0004E020 File Offset: 0x0004C220
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040011B9 RID: 4537
			[NoAlias]
			private ComponentDataFromEntity<CItemHolder> _ComponentDataFromEntity_CItemHolder_0;

			// Token: 0x040011BA RID: 4538
			private CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040011BB RID: 4539
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040011BC RID: 4540
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040011BD RID: 4541
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000624 RID: 1572
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060011F3 RID: 4595 RVA: 0x0004E041 File Offset: 0x0004C241
				public void ScheduleTimeInitialize(CleanUpHolders componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_held_by.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060011F4 RID: 4596 RVA: 0x0004E060 File Offset: 0x0004C260
				public CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held_by = this.forParameter_held_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040011BE RID: 4542
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040011BF RID: 4543
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_held_by;

				// Token: 0x02000625 RID: 1573
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040011C0 RID: 4544
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040011C1 RID: 4545
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_held_by;
				}
			}

			// Token: 0x02000626 RID: 1574
			// (Invoke) Token: 0x060011F6 RID: 4598
			public unsafe delegate void RunWithoutJobSystem_00000E6C$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000627 RID: 1575
			internal static class RunWithoutJobSystem_00000E6C$BurstDirectCall
			{
				// Token: 0x060011F9 RID: 4601 RVA: 0x0004E0A5 File Offset: 0x0004C2A5
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.Pointer == 0)
					{
						CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.DeferredCompilation, methodof(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.Pointer;
				}

				// Token: 0x060011FA RID: 4602 RVA: 0x0004E0D4 File Offset: 0x0004C2D4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060011FB RID: 4603 RVA: 0x0004E0EC File Offset: 0x0004C2EC
				public unsafe static void Constructor()
				{
					CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060011FC RID: 4604 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060011FD RID: 4605 RVA: 0x0004E0FD File Offset: 0x0004C2FD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000E6C$BurstDirectCall()
				{
					CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.Constructor();
				}

				// Token: 0x060011FE RID: 4606 RVA: 0x0004E104 File Offset: 0x0004C304
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000E6C$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CleanUpHolders.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040011C2 RID: 4546
				private static IntPtr Pointer;

				// Token: 0x040011C3 RID: 4547
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
