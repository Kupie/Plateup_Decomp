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
	// Token: 0x020000DE RID: 222
	public class UpdateConveyCooldowns : GameSystemBase
	{
		// Token: 0x06000193 RID: 403 RVA: 0x0000A628 File Offset: 0x00008828
		protected override void OnUpdate()
		{
			UpdateConveyCooldowns.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdateConveyCooldowns.<>c__DisplayClass0_0);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000A6E8 File Offset: 0x000088E8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateConveyCooldowns.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000A738 File Offset: 0x00008938
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CConveyCooldown>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000A79B File Offset: 0x0000899B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000193$BurstDirectCall()
		{
			UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.Initialize();
		}

		// Token: 0x040001CC RID: 460
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001CD RID: 461
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000E0 RID: 224
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600019A RID: 410 RVA: 0x0000A7A2 File Offset: 0x000089A2
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CConveyCooldown cooldown)
			{
				cooldown.Remaining -= this.dt;
			}

			// Token: 0x0600019B RID: 411 RVA: 0x0000A7B4 File Offset: 0x000089B4
			public void ReadFromDisplayClass(ref UpdateConveyCooldowns.<>c__DisplayClass0_0 displayClass)
			{
				this.dt = displayClass.dt;
			}

			// Token: 0x0600019C RID: 412 RVA: 0x0000A7C2 File Offset: 0x000089C2
			public void WriteToDisplayClass(ref UpdateConveyCooldowns.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.dt = this.dt;
			}

			// Token: 0x0600019D RID: 413 RVA: 0x0000A7D0 File Offset: 0x000089D0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600019E RID: 414 RVA: 0x0000A814 File Offset: 0x00008A14
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_cooldown.For(i));
				}
			}

			// Token: 0x0600019F RID: 415 RVA: 0x0000A878 File Offset: 0x00008A78
			public void ScheduleTimeInitialize(UpdateConveyCooldowns componentSystem, ref UpdateConveyCooldowns.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060001A0 RID: 416 RVA: 0x0000A890 File Offset: 0x00008A90
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060001A1 RID: 417 RVA: 0x0000A89C File Offset: 0x00008A9C
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040001CF RID: 463
			public float dt;

			// Token: 0x040001D0 RID: 464
			private UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040001D1 RID: 465
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040001D2 RID: 466
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040001D3 RID: 467
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000E1 RID: 225
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060001A2 RID: 418 RVA: 0x0000A8BD File Offset: 0x00008ABD
				public void ScheduleTimeInitialize(UpdateConveyCooldowns componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_cooldown.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060001A3 RID: 419 RVA: 0x0000A8DC File Offset: 0x00008ADC
				public UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cooldown = this.forParameter_cooldown.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040001D4 RID: 468
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040001D5 RID: 469
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CConveyCooldown> forParameter_cooldown;

				// Token: 0x020000E2 RID: 226
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040001D6 RID: 470
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040001D7 RID: 471
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CConveyCooldown>.Runtime runtime_cooldown;
				}
			}

			// Token: 0x020000E3 RID: 227
			// (Invoke) Token: 0x060001A5 RID: 421
			public unsafe delegate void RunWithoutJobSystem_00000193$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000E4 RID: 228
			internal static class RunWithoutJobSystem_00000193$BurstDirectCall
			{
				// Token: 0x060001A8 RID: 424 RVA: 0x0000A921 File Offset: 0x00008B21
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.Pointer == 0)
					{
						UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.DeferredCompilation, methodof(UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.Pointer;
				}

				// Token: 0x060001A9 RID: 425 RVA: 0x0000A950 File Offset: 0x00008B50
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060001AA RID: 426 RVA: 0x0000A968 File Offset: 0x00008B68
				public unsafe static void Constructor()
				{
					UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060001AB RID: 427 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060001AC RID: 428 RVA: 0x0000A979 File Offset: 0x00008B79
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000193$BurstDirectCall()
				{
					UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.Constructor();
				}

				// Token: 0x060001AD RID: 429 RVA: 0x0000A980 File Offset: 0x00008B80
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000193$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateConveyCooldowns.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040001D8 RID: 472
				private static IntPtr Pointer;

				// Token: 0x040001D9 RID: 473
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
