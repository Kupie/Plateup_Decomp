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
	// Token: 0x020004A2 RID: 1186
	public class UpdateLifetimes : GenericSystemBase
	{
		// Token: 0x06000D54 RID: 3412 RVA: 0x0003AD20 File Offset: 0x00038F20
		protected override void OnUpdate()
		{
			UpdateLifetimes.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdateLifetimes.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0003ADF8 File Offset: 0x00038FF8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateLifetimes.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0003AE48 File Offset: 0x00039048
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CLifetime>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x0003AEAB File Offset: 0x000390AB
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000C70$BurstDirectCall()
		{
			UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.Initialize();
		}

		// Token: 0x04000C06 RID: 3078
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000C07 RID: 3079
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020004A4 RID: 1188
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000D5B RID: 3419 RVA: 0x0003AEB2 File Offset: 0x000390B2
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CLifetime lifetime)
			{
				lifetime.RemainingLife -= this.dt;
				if (lifetime.RemainingLife <= 0f)
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x06000D5C RID: 3420 RVA: 0x0003AEDD File Offset: 0x000390DD
			public void ReadFromDisplayClass(ref UpdateLifetimes.<>c__DisplayClass0_0 displayClass)
			{
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000D5D RID: 3421 RVA: 0x0003AEF7 File Offset: 0x000390F7
			public void WriteToDisplayClass(ref UpdateLifetimes.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000D5E RID: 3422 RVA: 0x0003AF14 File Offset: 0x00039114
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000D5F RID: 3423 RVA: 0x0003AF58 File Offset: 0x00039158
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_lifetime.For(i));
				}
			}

			// Token: 0x06000D60 RID: 3424 RVA: 0x0003AFBC File Offset: 0x000391BC
			public void ScheduleTimeInitialize(UpdateLifetimes componentSystem, ref UpdateLifetimes.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000D61 RID: 3425 RVA: 0x0003AFD4 File Offset: 0x000391D4
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000D62 RID: 3426 RVA: 0x0003AFE0 File Offset: 0x000391E0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C0A RID: 3082
			public float dt;

			// Token: 0x04000C0B RID: 3083
			public EntityCommandBuffer ecb;

			// Token: 0x04000C0C RID: 3084
			private UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C0D RID: 3085
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C0E RID: 3086
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000C0F RID: 3087
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020004A5 RID: 1189
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000D63 RID: 3427 RVA: 0x0003B001 File Offset: 0x00039201
				public void ScheduleTimeInitialize(UpdateLifetimes componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_lifetime.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000D64 RID: 3428 RVA: 0x0003B020 File Offset: 0x00039220
				public UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_lifetime = this.forParameter_lifetime.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C10 RID: 3088
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C11 RID: 3089
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CLifetime> forParameter_lifetime;

				// Token: 0x020004A6 RID: 1190
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000C12 RID: 3090
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C13 RID: 3091
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CLifetime>.Runtime runtime_lifetime;
				}
			}

			// Token: 0x020004A7 RID: 1191
			// (Invoke) Token: 0x06000D66 RID: 3430
			public unsafe delegate void RunWithoutJobSystem_00000C70$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020004A8 RID: 1192
			internal static class RunWithoutJobSystem_00000C70$BurstDirectCall
			{
				// Token: 0x06000D69 RID: 3433 RVA: 0x0003B065 File Offset: 0x00039265
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.Pointer == 0)
					{
						UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.DeferredCompilation, methodof(UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.Pointer;
				}

				// Token: 0x06000D6A RID: 3434 RVA: 0x0003B094 File Offset: 0x00039294
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000D6B RID: 3435 RVA: 0x0003B0AC File Offset: 0x000392AC
				public unsafe static void Constructor()
				{
					UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000D6C RID: 3436 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06000D6D RID: 3437 RVA: 0x0003B0BD File Offset: 0x000392BD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000C70$BurstDirectCall()
				{
					UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.Constructor();
				}

				// Token: 0x06000D6E RID: 3438 RVA: 0x0003B0C4 File Offset: 0x000392C4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000C70$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateLifetimes.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000C14 RID: 3092
				private static IntPtr Pointer;

				// Token: 0x04000C15 RID: 3093
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
