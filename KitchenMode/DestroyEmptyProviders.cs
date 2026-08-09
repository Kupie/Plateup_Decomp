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
	// Token: 0x020000F8 RID: 248
	public class DestroyEmptyProviders : GameSystemBase
	{
		// Token: 0x060001EB RID: 491 RVA: 0x0000B93C File Offset: 0x00009B3C
		protected override void OnUpdate()
		{
			DestroyEmptyProviders.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DestroyEmptyProviders.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000B9FC File Offset: 0x00009BFC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyEmptyProviders.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000BA4C File Offset: 0x00009C4C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemProvider>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000BAAF File Offset: 0x00009CAF
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000001D3$BurstDirectCall()
		{
			DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.Initialize();
		}

		// Token: 0x04000209 RID: 521
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400020A RID: 522
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000FA RID: 250
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060001F2 RID: 498 RVA: 0x0000BAB6 File Offset: 0x00009CB6
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CItemProvider provider)
			{
				if (provider.DestroyOnEmpty && provider.Available == 0)
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x060001F3 RID: 499 RVA: 0x0000BAD4 File Offset: 0x00009CD4
			public void ReadFromDisplayClass(ref DestroyEmptyProviders.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060001F4 RID: 500 RVA: 0x0000BAE2 File Offset: 0x00009CE2
			public void WriteToDisplayClass(ref DestroyEmptyProviders.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060001F5 RID: 501 RVA: 0x0000BAF0 File Offset: 0x00009CF0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060001F6 RID: 502 RVA: 0x0000BB34 File Offset: 0x00009D34
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_provider.For(i));
				}
			}

			// Token: 0x060001F7 RID: 503 RVA: 0x0000BB98 File Offset: 0x00009D98
			public void ScheduleTimeInitialize(DestroyEmptyProviders componentSystem, ref DestroyEmptyProviders.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x0000BBB0 File Offset: 0x00009DB0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060001F9 RID: 505 RVA: 0x0000BBBC File Offset: 0x00009DBC
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400020C RID: 524
			public EntityCommandBuffer ecb;

			// Token: 0x0400020D RID: 525
			private DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400020E RID: 526
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400020F RID: 527
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000210 RID: 528
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000FB RID: 251
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060001FA RID: 506 RVA: 0x0000BBDD File Offset: 0x00009DDD
				public void ScheduleTimeInitialize(DestroyEmptyProviders componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060001FB RID: 507 RVA: 0x0000BBFC File Offset: 0x00009DFC
				public DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000211 RID: 529
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000212 RID: 530
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x020000FC RID: 252
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000213 RID: 531
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000214 RID: 532
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;
				}
			}

			// Token: 0x020000FD RID: 253
			// (Invoke) Token: 0x060001FD RID: 509
			public unsafe delegate void RunWithoutJobSystem_000001D3$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000FE RID: 254
			internal static class RunWithoutJobSystem_000001D3$BurstDirectCall
			{
				// Token: 0x06000200 RID: 512 RVA: 0x0000BC41 File Offset: 0x00009E41
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.Pointer == 0)
					{
						DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.DeferredCompilation, methodof(DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.Pointer;
				}

				// Token: 0x06000201 RID: 513 RVA: 0x0000BC70 File Offset: 0x00009E70
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000202 RID: 514 RVA: 0x0000BC88 File Offset: 0x00009E88
				public unsafe static void Constructor()
				{
					DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000203 RID: 515 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000204 RID: 516 RVA: 0x0000BC99 File Offset: 0x00009E99
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000001D3$BurstDirectCall()
				{
					DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.Constructor();
				}

				// Token: 0x06000205 RID: 517 RVA: 0x0000BCA0 File Offset: 0x00009EA0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001D3$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DestroyEmptyProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000215 RID: 533
				private static IntPtr Pointer;

				// Token: 0x04000216 RID: 534
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
