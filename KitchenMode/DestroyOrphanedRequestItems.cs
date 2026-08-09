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
	// Token: 0x02000628 RID: 1576
	public class DestroyOrphanedRequestItems : GameSystemBase
	{
		// Token: 0x060011FF RID: 4607 RVA: 0x0004E138 File Offset: 0x0004C338
		protected override void OnUpdate()
		{
			DestroyOrphanedRequestItems.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DestroyOrphanedRequestItems.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x0004E204 File Offset: 0x0004C404
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyOrphanedRequestItems.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x0004E254 File Offset: 0x0004C454
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CRequestItemOf>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x0004E2B7 File Offset: 0x0004C4B7
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000E7B$BurstDirectCall()
		{
			DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.Initialize();
		}

		// Token: 0x040011C4 RID: 4548
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040011C5 RID: 4549
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200062A RID: 1578
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001206 RID: 4614 RVA: 0x0004E2BE File Offset: 0x0004C4BE
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CRequestItemOf request)
			{
				if (!this._ComponentDataFromEntity_CCustomerGroup_0.HasComponent(request.Group))
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x06001207 RID: 4615 RVA: 0x0004E2E0 File Offset: 0x0004C4E0
			public void ReadFromDisplayClass(ref DestroyOrphanedRequestItems.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06001208 RID: 4616 RVA: 0x0004E2EE File Offset: 0x0004C4EE
			public void WriteToDisplayClass(ref DestroyOrphanedRequestItems.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06001209 RID: 4617 RVA: 0x0004E2FC File Offset: 0x0004C4FC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600120A RID: 4618 RVA: 0x0004E340 File Offset: 0x0004C540
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_request.For(i));
				}
			}

			// Token: 0x0600120B RID: 4619 RVA: 0x0004E3A4 File Offset: 0x0004C5A4
			public void ScheduleTimeInitialize(DestroyOrphanedRequestItems componentSystem, ref DestroyOrphanedRequestItems.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CCustomerGroup_0 = componentSystem.GetComponentDataFromEntity<CCustomerGroup>(true);
			}

			// Token: 0x0600120C RID: 4620 RVA: 0x0004E3C9 File Offset: 0x0004C5C9
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600120D RID: 4621 RVA: 0x0004E3D4 File Offset: 0x0004C5D4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040011C8 RID: 4552
			public EntityCommandBuffer ecb;

			// Token: 0x040011C9 RID: 4553
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CCustomerGroup> _ComponentDataFromEntity_CCustomerGroup_0;

			// Token: 0x040011CA RID: 4554
			private DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040011CB RID: 4555
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040011CC RID: 4556
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040011CD RID: 4557
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200062B RID: 1579
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600120E RID: 4622 RVA: 0x0004E3F5 File Offset: 0x0004C5F5
				public void ScheduleTimeInitialize(DestroyOrphanedRequestItems componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_request.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600120F RID: 4623 RVA: 0x0004E414 File Offset: 0x0004C614
				public DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_request = this.forParameter_request.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040011CE RID: 4558
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040011CF RID: 4559
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CRequestItemOf> forParameter_request;

				// Token: 0x0200062C RID: 1580
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040011D0 RID: 4560
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040011D1 RID: 4561
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CRequestItemOf>.Runtime runtime_request;
				}
			}

			// Token: 0x0200062D RID: 1581
			// (Invoke) Token: 0x06001211 RID: 4625
			public unsafe delegate void RunWithoutJobSystem_00000E7B$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200062E RID: 1582
			internal static class RunWithoutJobSystem_00000E7B$BurstDirectCall
			{
				// Token: 0x06001214 RID: 4628 RVA: 0x0004E459 File Offset: 0x0004C659
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.Pointer == 0)
					{
						DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.DeferredCompilation, methodof(DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.Pointer;
				}

				// Token: 0x06001215 RID: 4629 RVA: 0x0004E488 File Offset: 0x0004C688
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06001216 RID: 4630 RVA: 0x0004E4A0 File Offset: 0x0004C6A0
				public unsafe static void Constructor()
				{
					DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06001217 RID: 4631 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06001218 RID: 4632 RVA: 0x0004E4B1 File Offset: 0x0004C6B1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000E7B$BurstDirectCall()
				{
					DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.Constructor();
				}

				// Token: 0x06001219 RID: 4633 RVA: 0x0004E4B8 File Offset: 0x0004C6B8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000E7B$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DestroyOrphanedRequestItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040011D2 RID: 4562
				private static IntPtr Pointer;

				// Token: 0x040011D3 RID: 4563
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
