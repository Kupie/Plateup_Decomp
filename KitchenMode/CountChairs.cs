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
	// Token: 0x0200049D RID: 1181
	public class CountChairs : GameSystemBase
	{
		// Token: 0x06000D35 RID: 3381 RVA: 0x00039020 File Offset: 0x00037220
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x000390C0 File Offset: 0x000372C0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CountChairs.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00039110 File Offset: 0x00037310
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTableSet>(),
				ComponentType.ReadOnly<CTablePlace>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00039183 File Offset: 0x00037383
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000A9E$BurstDirectCall()
		{
			CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.Initialize();
		}

		// Token: 0x04000CAB RID: 3243
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000CAC RID: 3244
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200049E RID: 1182
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000D3B RID: 3387 RVA: 0x0003918C File Offset: 0x0003738C
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private void OriginalLambdaBody(Entity e, ref CTableSet table_set, in DynamicBuffer<CTablePlace> places)
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					int num3 = num2;
					DynamicBuffer<CTablePlace> dynamicBuffer = places;
					if (num3 >= dynamicBuffer.Length)
					{
						break;
					}
					dynamicBuffer = places;
					CTablePlace ctablePlace = dynamicBuffer[num2];
					if (!this._ComponentDataFromEntity_CApplianceGhostChair_0.HasComponent(ctablePlace.Chair))
					{
						goto IL_004E;
					}
					CApplianceGhostChair capplianceGhostChair = this._ComponentDataFromEntity_CApplianceGhostChair_0[ctablePlace.Chair];
					if (!capplianceGhostChair.IsDisabled && capplianceGhostChair.IsPathable)
					{
						goto IL_004E;
					}
					IL_0052:
					num2++;
					continue;
					IL_004E:
					num++;
					goto IL_0052;
				}
				table_set.ChairCount = num;
			}

			// Token: 0x06000D3C RID: 3388 RVA: 0x00039208 File Offset: 0x00037408
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000D3D RID: 3389 RVA: 0x0003924C File Offset: 0x0003744C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CTableSet ptr = ref runtimes.runtime_table_set.For(i);
					DynamicBuffer<CTablePlace> dynamicBuffer = runtimes.runtime_places.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in dynamicBuffer);
				}
			}

			// Token: 0x06000D3E RID: 3390 RVA: 0x000392C7 File Offset: 0x000374C7
			public void ScheduleTimeInitialize(CountChairs componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this._ComponentDataFromEntity_CApplianceGhostChair_0 = componentSystem.GetComponentDataFromEntity<CApplianceGhostChair>(true);
			}

			// Token: 0x06000D3F RID: 3391 RVA: 0x000392E5 File Offset: 0x000374E5
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000D40 RID: 3392 RVA: 0x000392F0 File Offset: 0x000374F0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000CAD RID: 3245
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CApplianceGhostChair> _ComponentDataFromEntity_CApplianceGhostChair_0;

			// Token: 0x04000CAE RID: 3246
			private CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000CAF RID: 3247
			[NativeDisableUnsafePtrRestriction]
			private unsafe CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000CB0 RID: 3248
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000CB1 RID: 3249
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200049F RID: 1183
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000D41 RID: 3393 RVA: 0x00039311 File Offset: 0x00037511
				public void ScheduleTimeInitialize(CountChairs componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table_set.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_places.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000D42 RID: 3394 RVA: 0x0003933C File Offset: 0x0003753C
				public CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table_set = this.forParameter_table_set.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_places = this.forParameter_places.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000CB2 RID: 3250
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000CB3 RID: 3251
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTableSet> forParameter_table_set;

				// Token: 0x04000CB4 RID: 3252
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CTablePlace> forParameter_places;

				// Token: 0x020004A0 RID: 1184
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000CB5 RID: 3253
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000CB6 RID: 3254
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTableSet>.Runtime runtime_table_set;

					// Token: 0x04000CB7 RID: 3255
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CTablePlace>.Runtime runtime_places;
				}
			}

			// Token: 0x020004A1 RID: 1185
			// (Invoke) Token: 0x06000D44 RID: 3396
			public unsafe delegate void RunWithoutJobSystem_00000A9E$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020004A2 RID: 1186
			internal static class RunWithoutJobSystem_00000A9E$BurstDirectCall
			{
				// Token: 0x06000D47 RID: 3399 RVA: 0x00039396 File Offset: 0x00037596
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.Pointer == 0)
					{
						CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.DeferredCompilation, methodof(CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.Pointer;
				}

				// Token: 0x06000D48 RID: 3400 RVA: 0x000393C4 File Offset: 0x000375C4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000D49 RID: 3401 RVA: 0x000393DC File Offset: 0x000375DC
				public unsafe static void Constructor()
				{
					CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000D4A RID: 3402 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000D4B RID: 3403 RVA: 0x000393ED File Offset: 0x000375ED
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000A9E$BurstDirectCall()
				{
					CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.Constructor();
				}

				// Token: 0x06000D4C RID: 3404 RVA: 0x000393F4 File Offset: 0x000375F4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000A9E$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					CountChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000CB8 RID: 3256
				private static IntPtr Pointer;

				// Token: 0x04000CB9 RID: 3257
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
