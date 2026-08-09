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
	// Token: 0x02000179 RID: 377
	[UpdateInGroup(typeof(ActivateEffectsGroup))]
	public class DetermineAtNightEffects : GameSystemBase
	{
		// Token: 0x060003B4 RID: 948 RVA: 0x00010CD8 File Offset: 0x0000EED8
		protected override void OnUpdate()
		{
			DetermineAtNightEffects.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DetermineAtNightEffects.<>c__DisplayClass0_0);
			float timeOfDay = this._SingletonEntityQuery_STime_0.GetSingleton<STime>().TimeOfDay;
			CS$<>8__locals1.is_night = timeOfDay > 0.66f;
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00010DBC File Offset: 0x0000EFBC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineAtNightEffects.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_STime_0 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<STime>() });
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00010E34 File Offset: 0x0000F034
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CAppliesEffect>(),
				ComponentType.ReadOnly<CEffectAtNight>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00010EA7 File Offset: 0x0000F0A7
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000002F4$BurstDirectCall()
		{
			DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.Initialize();
		}

		// Token: 0x04000353 RID: 851
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000354 RID: 852
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000355 RID: 853
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_STime_0;

		// Token: 0x0200017B RID: 379
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060003BB RID: 955 RVA: 0x00010EAE File Offset: 0x0000F0AE
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CAppliesEffect effect, in CEffectAtNight night)
			{
				effect.IsActive = this.is_night != night.DaytimeOnly;
			}

			// Token: 0x060003BC RID: 956 RVA: 0x00010EC7 File Offset: 0x0000F0C7
			public void ReadFromDisplayClass(ref DetermineAtNightEffects.<>c__DisplayClass0_0 displayClass)
			{
				this.is_night = displayClass.is_night;
			}

			// Token: 0x060003BD RID: 957 RVA: 0x00010ED5 File Offset: 0x0000F0D5
			public void WriteToDisplayClass(ref DetermineAtNightEffects.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.is_night = this.is_night;
			}

			// Token: 0x060003BE RID: 958 RVA: 0x00010EE4 File Offset: 0x0000F0E4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060003BF RID: 959 RVA: 0x00010F28 File Offset: 0x0000F128
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_effect.For(i), runtimes.runtime_night.For(i));
				}
			}

			// Token: 0x060003C0 RID: 960 RVA: 0x00010F9B File Offset: 0x0000F19B
			public void ScheduleTimeInitialize(DetermineAtNightEffects componentSystem, ref DetermineAtNightEffects.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060003C1 RID: 961 RVA: 0x00010FB3 File Offset: 0x0000F1B3
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060003C2 RID: 962 RVA: 0x00010FBC File Offset: 0x0000F1BC
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000357 RID: 855
			public bool is_night;

			// Token: 0x04000358 RID: 856
			private DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000359 RID: 857
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400035A RID: 858
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400035B RID: 859
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200017C RID: 380
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060003C3 RID: 963 RVA: 0x00010FDD File Offset: 0x0000F1DD
				public void ScheduleTimeInitialize(DetermineAtNightEffects componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_effect.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_night.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060003C4 RID: 964 RVA: 0x00011008 File Offset: 0x0000F208
				public DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_effect = this.forParameter_effect.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_night = this.forParameter_night.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400035C RID: 860
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400035D RID: 861
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAppliesEffect> forParameter_effect;

				// Token: 0x0400035E RID: 862
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CEffectAtNight> forParameter_night;

				// Token: 0x0200017D RID: 381
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400035F RID: 863
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000360 RID: 864
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAppliesEffect>.Runtime runtime_effect;

					// Token: 0x04000361 RID: 865
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CEffectAtNight>.Runtime runtime_night;
				}
			}

			// Token: 0x0200017E RID: 382
			// (Invoke) Token: 0x060003C6 RID: 966
			public unsafe delegate void RunWithoutJobSystem_000002F4$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200017F RID: 383
			internal static class RunWithoutJobSystem_000002F4$BurstDirectCall
			{
				// Token: 0x060003C9 RID: 969 RVA: 0x00011062 File Offset: 0x0000F262
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.Pointer == 0)
					{
						DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.DeferredCompilation, methodof(DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.Pointer;
				}

				// Token: 0x060003CA RID: 970 RVA: 0x00011090 File Offset: 0x0000F290
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060003CB RID: 971 RVA: 0x000110A8 File Offset: 0x0000F2A8
				public unsafe static void Constructor()
				{
					DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060003CC RID: 972 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060003CD RID: 973 RVA: 0x000110B9 File Offset: 0x0000F2B9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000002F4$BurstDirectCall()
				{
					DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.Constructor();
				}

				// Token: 0x060003CE RID: 974 RVA: 0x000110C0 File Offset: 0x0000F2C0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002F4$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DetermineAtNightEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000362 RID: 866
				private static IntPtr Pointer;

				// Token: 0x04000363 RID: 867
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
