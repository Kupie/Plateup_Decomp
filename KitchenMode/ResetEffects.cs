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
	// Token: 0x020001E6 RID: 486
	[UpdateInGroup(typeof(EffectsGroup), OrderFirst = true)]
	public class ResetEffects : GameEffectSystemBase
	{
		// Token: 0x060004DD RID: 1245 RVA: 0x00014D40 File Offset: 0x00012F40
		protected override void OnUpdate()
		{
			ResetEffects.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ResetEffects.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
			ForEachLambdaJobDescription entities2 = base.Entities;
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			ForEachLambdaJobDescription entities3 = base.Entities;
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2 <>c__DisplayClass_OnUpdate_LambdaJob3 = default(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2);
			<>c__DisplayClass_OnUpdate_LambdaJob3.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery3 = this.<>OnUpdate_LambdaJob2_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate3 = (JobsUtility.JobCompilerEnabled ? ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst : ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob2_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2>(ref <>c__DisplayClass_OnUpdate_LambdaJob3, entityQuery3, jobChunkRunWithoutJobSystemDelegate3);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob2_profilerMarker.End();
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00014F44 File Offset: 0x00013144
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ResetEffects.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = ResetEffects.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			this.<>OnUpdate_LambdaJob2_entityQuery = ResetEffects.<>GetEntityQuery_ForOnUpdate_LambdaJob2_From(this);
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem);
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob2_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob2");
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001500C File Offset: 0x0001320C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CAppliance>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CAffectedBy>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00015094 File Offset: 0x00013294
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAppliesEffect>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x000150F8 File Offset: 0x000132F8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob2_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAffectedBy>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001515B File Offset: 0x0001335B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000003CF$BurstDirectCall()
		{
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.Initialize();
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00015162 File Offset: 0x00013362
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_000003D6$BurstDirectCall()
		{
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.Initialize();
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00015169 File Offset: 0x00013369
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob2_RunWithoutJobSystem_000003DD$BurstDirectCall()
		{
			ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.Initialize();
		}

		// Token: 0x04000452 RID: 1106
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000453 RID: 1107
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000454 RID: 1108
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000455 RID: 1109
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x04000456 RID: 1110
		private EntityQuery <>OnUpdate_LambdaJob2_entityQuery;

		// Token: 0x04000457 RID: 1111
		private ProfilerMarker <>OnUpdate_LambdaJob2_profilerMarker;

		// Token: 0x020001E9 RID: 489
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060004EC RID: 1260 RVA: 0x0001517C File Offset: 0x0001337C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CAppliance appliance)
			{
				this.ecb.AddComponent<CAffectedBy.Marker>(e);
				this.ecb.AddBuffer<CAffectedBy>(e);
			}

			// Token: 0x060004ED RID: 1261 RVA: 0x00015197 File Offset: 0x00013397
			public void ReadFromDisplayClass(ref ResetEffects.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060004EE RID: 1262 RVA: 0x000151A5 File Offset: 0x000133A5
			public void WriteToDisplayClass(ref ResetEffects.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060004EF RID: 1263 RVA: 0x000151B4 File Offset: 0x000133B4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060004F0 RID: 1264 RVA: 0x000151F8 File Offset: 0x000133F8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_appliance.For(i));
				}
			}

			// Token: 0x060004F1 RID: 1265 RVA: 0x0001525C File Offset: 0x0001345C
			public void ScheduleTimeInitialize(ResetEffects componentSystem, ref ResetEffects.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060004F2 RID: 1266 RVA: 0x00015274 File Offset: 0x00013474
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060004F3 RID: 1267 RVA: 0x00015280 File Offset: 0x00013480
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400045C RID: 1116
			public EntityCommandBuffer ecb;

			// Token: 0x0400045D RID: 1117
			private ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400045E RID: 1118
			[NativeDisableUnsafePtrRestriction]
			private unsafe ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400045F RID: 1119
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000460 RID: 1120
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001EA RID: 490
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060004F4 RID: 1268 RVA: 0x000152A1 File Offset: 0x000134A1
				public void ScheduleTimeInitialize(ResetEffects componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060004F5 RID: 1269 RVA: 0x000152C0 File Offset: 0x000134C0
				public ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000461 RID: 1121
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000462 RID: 1122
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

				// Token: 0x020001EB RID: 491
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000463 RID: 1123
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000464 RID: 1124
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;
				}
			}

			// Token: 0x020001EC RID: 492
			// (Invoke) Token: 0x060004F7 RID: 1271
			public unsafe delegate void RunWithoutJobSystem_000003CF$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001ED RID: 493
			internal static class RunWithoutJobSystem_000003CF$BurstDirectCall
			{
				// Token: 0x060004FA RID: 1274 RVA: 0x00015305 File Offset: 0x00013505
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.Pointer == 0)
					{
						ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.DeferredCompilation, methodof(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.Pointer;
				}

				// Token: 0x060004FB RID: 1275 RVA: 0x00015334 File Offset: 0x00013534
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060004FC RID: 1276 RVA: 0x0001534C File Offset: 0x0001354C
				public unsafe static void Constructor()
				{
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060004FD RID: 1277 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x060004FE RID: 1278 RVA: 0x0001535D File Offset: 0x0001355D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000003CF$BurstDirectCall()
				{
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.Constructor();
				}

				// Token: 0x060004FF RID: 1279 RVA: 0x00015364 File Offset: 0x00013564
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003CF$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000465 RID: 1125
				private static IntPtr Pointer;

				// Token: 0x04000466 RID: 1126
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x020001EE RID: 494
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000500 RID: 1280 RVA: 0x000115D2 File Offset: 0x0000F7D2
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CAppliesEffect effect)
			{
				effect.IsActive = false;
			}

			// Token: 0x06000501 RID: 1281 RVA: 0x00015398 File Offset: 0x00013598
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000502 RID: 1282 RVA: 0x000153DC File Offset: 0x000135DC
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_effect.For(i));
				}
			}

			// Token: 0x06000503 RID: 1283 RVA: 0x00015440 File Offset: 0x00013640
			public void ScheduleTimeInitialize(ResetEffects componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000504 RID: 1284 RVA: 0x00015451 File Offset: 0x00013651
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000505 RID: 1285 RVA: 0x0001545C File Offset: 0x0001365C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000467 RID: 1127
			private ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000468 RID: 1128
			[NativeDisableUnsafePtrRestriction]
			private unsafe ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000469 RID: 1129
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400046A RID: 1130
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001EF RID: 495
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000506 RID: 1286 RVA: 0x0001547D File Offset: 0x0001367D
				public void ScheduleTimeInitialize(ResetEffects componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_effect.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000507 RID: 1287 RVA: 0x0001549C File Offset: 0x0001369C
				public ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_effect = this.forParameter_effect.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400046B RID: 1131
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400046C RID: 1132
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAppliesEffect> forParameter_effect;

				// Token: 0x020001F0 RID: 496
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400046D RID: 1133
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400046E RID: 1134
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAppliesEffect>.Runtime runtime_effect;
				}
			}

			// Token: 0x020001F1 RID: 497
			// (Invoke) Token: 0x06000509 RID: 1289
			public unsafe delegate void RunWithoutJobSystem_000003D6$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001F2 RID: 498
			internal static class RunWithoutJobSystem_000003D6$BurstDirectCall
			{
				// Token: 0x0600050C RID: 1292 RVA: 0x000154E1 File Offset: 0x000136E1
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.Pointer == 0)
					{
						ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.DeferredCompilation, methodof(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.Pointer;
				}

				// Token: 0x0600050D RID: 1293 RVA: 0x00015510 File Offset: 0x00013710
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600050E RID: 1294 RVA: 0x00015528 File Offset: 0x00013728
				public unsafe static void Constructor()
				{
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600050F RID: 1295 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000510 RID: 1296 RVA: 0x00015539 File Offset: 0x00013739
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000003D6$BurstDirectCall()
				{
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.Constructor();
				}

				// Token: 0x06000511 RID: 1297 RVA: 0x00015540 File Offset: 0x00013740
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003D6$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400046F RID: 1135
				private static IntPtr Pointer;

				// Token: 0x04000470 RID: 1136
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x020001F3 RID: 499
		[DOTSCompilerGenerated]
		[NoAlias]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob2 : IJobChunk
		{
			// Token: 0x06000512 RID: 1298 RVA: 0x00015573 File Offset: 0x00013773
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CAffectedBy> effected_by)
			{
				effected_by.Clear();
			}

			// Token: 0x06000513 RID: 1299 RVA: 0x0001557C File Offset: 0x0001377C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000514 RID: 1300 RVA: 0x000155C0 File Offset: 0x000137C0
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CAffectedBy> dynamicBuffer = runtimes.runtime_effected_by.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer);
				}
			}

			// Token: 0x06000515 RID: 1301 RVA: 0x0001562C File Offset: 0x0001382C
			public void ScheduleTimeInitialize(ResetEffects componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000516 RID: 1302 RVA: 0x0001563D File Offset: 0x0001383D
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000517 RID: 1303 RVA: 0x00015648 File Offset: 0x00013848
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2 ptr = ref UnsafeUtility.AsRef<ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000471 RID: 1137
			private ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000472 RID: 1138
			[NativeDisableUnsafePtrRestriction]
			private unsafe ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000473 RID: 1139
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000474 RID: 1140
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001F4 RID: 500
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000518 RID: 1304 RVA: 0x00015669 File Offset: 0x00013869
				public void ScheduleTimeInitialize(ResetEffects componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_effected_by.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000519 RID: 1305 RVA: 0x00015688 File Offset: 0x00013888
				public ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_effected_by = this.forParameter_effected_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000475 RID: 1141
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000476 RID: 1142
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CAffectedBy> forParameter_effected_by;

				// Token: 0x020001F5 RID: 501
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000477 RID: 1143
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000478 RID: 1144
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CAffectedBy>.Runtime runtime_effected_by;
				}
			}

			// Token: 0x020001F6 RID: 502
			// (Invoke) Token: 0x0600051B RID: 1307
			public unsafe delegate void RunWithoutJobSystem_000003DD$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001F7 RID: 503
			internal static class RunWithoutJobSystem_000003DD$BurstDirectCall
			{
				// Token: 0x0600051E RID: 1310 RVA: 0x000156CD File Offset: 0x000138CD
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.Pointer == 0)
					{
						ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.DeferredCompilation, methodof(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.Pointer;
				}

				// Token: 0x0600051F RID: 1311 RVA: 0x000156FC File Offset: 0x000138FC
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000520 RID: 1312 RVA: 0x00015714 File Offset: 0x00013914
				public unsafe static void Constructor()
				{
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000521 RID: 1313 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000522 RID: 1314 RVA: 0x00015725 File Offset: 0x00013925
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000003DD$BurstDirectCall()
				{
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.Constructor();
				}

				// Token: 0x06000523 RID: 1315 RVA: 0x0001572C File Offset: 0x0001392C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_000003DD$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ResetEffects.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000479 RID: 1145
				private static IntPtr Pointer;

				// Token: 0x0400047A RID: 1146
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
