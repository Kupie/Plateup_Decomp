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
	// Token: 0x02000247 RID: 583
	public class RescueGameOverAppliance : GameSystemBase
	{
		// Token: 0x06000634 RID: 1588 RVA: 0x00019E88 File Offset: 0x00018088
		protected override void OnUpdate()
		{
			RescueGameOverAppliance.<>c__DisplayClass0_0 CS$<>8__locals1 = default(RescueGameOverAppliance.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00019F48 File Offset: 0x00018148
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RescueGameOverAppliance.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00019F98 File Offset: 0x00018198
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPreventGameOver>(),
				ComponentType.ReadOnly<CPreventGameOverConsumed>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001A00B File Offset: 0x0001820B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000004F0$BurstDirectCall()
		{
			RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.Initialize();
		}

		// Token: 0x04000569 RID: 1385
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400056A RID: 1386
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000249 RID: 585
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600063B RID: 1595 RVA: 0x0001A012 File Offset: 0x00018212
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CPreventGameOver prevent, in CPreventGameOverConsumed consumed)
			{
				this.ecb.RemoveComponent<CPreventGameOver>(e);
				this.ecb.AddComponent<CIsBroken>(e);
				this.ecb.AddComponent<CPermanentlyBroken>(e);
			}

			// Token: 0x0600063C RID: 1596 RVA: 0x0001A038 File Offset: 0x00018238
			public void ReadFromDisplayClass(ref RescueGameOverAppliance.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600063D RID: 1597 RVA: 0x0001A046 File Offset: 0x00018246
			public void WriteToDisplayClass(ref RescueGameOverAppliance.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600063E RID: 1598 RVA: 0x0001A054 File Offset: 0x00018254
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600063F RID: 1599 RVA: 0x0001A098 File Offset: 0x00018298
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					CPreventGameOver cpreventGameOver = runtimes.runtime_prevent.For(i);
					CPreventGameOverConsumed cpreventGameOverConsumed = runtimes.runtime_consumed.For(i);
					this.OriginalLambdaBody(entity, in cpreventGameOver, in cpreventGameOverConsumed);
				}
			}

			// Token: 0x06000640 RID: 1600 RVA: 0x0001A11B File Offset: 0x0001831B
			public void ScheduleTimeInitialize(RescueGameOverAppliance componentSystem, ref RescueGameOverAppliance.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000641 RID: 1601 RVA: 0x0001A133 File Offset: 0x00018333
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000642 RID: 1602 RVA: 0x0001A13C File Offset: 0x0001833C
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400056C RID: 1388
			public EntityCommandBuffer ecb;

			// Token: 0x0400056D RID: 1389
			private RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400056E RID: 1390
			[NativeDisableUnsafePtrRestriction]
			private unsafe RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400056F RID: 1391
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000570 RID: 1392
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200024A RID: 586
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000643 RID: 1603 RVA: 0x0001A15D File Offset: 0x0001835D
				public void ScheduleTimeInitialize(RescueGameOverAppliance componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_prevent.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_consumed.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000644 RID: 1604 RVA: 0x0001A188 File Offset: 0x00018388
				public RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_prevent = this.forParameter_prevent.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_consumed = this.forParameter_consumed.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000571 RID: 1393
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000572 RID: 1394
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CPreventGameOver> forParameter_prevent;

				// Token: 0x04000573 RID: 1395
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData_Tag<CPreventGameOverConsumed> forParameter_consumed;

				// Token: 0x0200024B RID: 587
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000574 RID: 1396
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000575 RID: 1397
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CPreventGameOver>.Runtime runtime_prevent;

					// Token: 0x04000576 RID: 1398
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CPreventGameOverConsumed>.Runtime runtime_consumed;
				}
			}

			// Token: 0x0200024C RID: 588
			// (Invoke) Token: 0x06000646 RID: 1606
			public unsafe delegate void RunWithoutJobSystem_000004F0$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200024D RID: 589
			internal static class RunWithoutJobSystem_000004F0$BurstDirectCall
			{
				// Token: 0x06000649 RID: 1609 RVA: 0x0001A1E2 File Offset: 0x000183E2
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.Pointer == 0)
					{
						RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.DeferredCompilation, methodof(RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.Pointer;
				}

				// Token: 0x0600064A RID: 1610 RVA: 0x0001A210 File Offset: 0x00018410
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600064B RID: 1611 RVA: 0x0001A228 File Offset: 0x00018428
				public unsafe static void Constructor()
				{
					RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600064C RID: 1612 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600064D RID: 1613 RVA: 0x0001A239 File Offset: 0x00018439
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000004F0$BurstDirectCall()
				{
					RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.Constructor();
				}

				// Token: 0x0600064E RID: 1614 RVA: 0x0001A240 File Offset: 0x00018440
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000004F0$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RescueGameOverAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000577 RID: 1399
				private static IntPtr Pointer;

				// Token: 0x04000578 RID: 1400
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
