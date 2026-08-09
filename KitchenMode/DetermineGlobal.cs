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
	// Token: 0x020001AC RID: 428
	[UpdateInGroup(typeof(DetermineEffectsGroup))]
	public class DetermineGlobal : GameEffectSystemBase
	{
		// Token: 0x06000461 RID: 1121 RVA: 0x00013354 File Offset: 0x00011554
		protected override void Initialise()
		{
			base.Initialise();
			this.EffectAppliers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CAppliesEffect),
				typeof(CEffectRangeGlobal)
			});
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000133A8 File Offset: 0x000115A8
		protected override void OnUpdate()
		{
			DetermineGlobal.<>c__DisplayClass2_0 CS$<>8__locals1 = default(DetermineGlobal.<>c__DisplayClass2_0);
			CS$<>8__locals1.effectors = this.EffectAppliers.ToEntityArray(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.effectors.Dispose();
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00013480 File Offset: 0x00011680
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineGlobal.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000134D0 File Offset: 0x000116D0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAffectedBy>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00013533 File Offset: 0x00011733
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000372$BurstDirectCall()
		{
			DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.Initialize();
		}

		// Token: 0x040003E3 RID: 995
		private EntityQuery EffectAppliers;

		// Token: 0x040003E4 RID: 996
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003E5 RID: 997
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020001AE RID: 430
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000469 RID: 1129 RVA: 0x00013550 File Offset: 0x00011750
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CAffectedBy> affected_by)
			{
				for (int i = 0; i < this.effectors.Length; i++)
				{
					Entity entity = this.effectors[i];
					affected_by.Add(entity);
				}
			}

			// Token: 0x0600046A RID: 1130 RVA: 0x0001358D File Offset: 0x0001178D
			public void ReadFromDisplayClass(ref DetermineGlobal.<>c__DisplayClass2_0 displayClass)
			{
				this.effectors = displayClass.effectors;
			}

			// Token: 0x0600046B RID: 1131 RVA: 0x0001359B File Offset: 0x0001179B
			public void WriteToDisplayClass(ref DetermineGlobal.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.effectors = this.effectors;
			}

			// Token: 0x0600046C RID: 1132 RVA: 0x000135AC File Offset: 0x000117AC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600046D RID: 1133 RVA: 0x000135F0 File Offset: 0x000117F0
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CAffectedBy> dynamicBuffer = runtimes.runtime_affected_by.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer);
				}
			}

			// Token: 0x0600046E RID: 1134 RVA: 0x0001365C File Offset: 0x0001185C
			public void ScheduleTimeInitialize(DetermineGlobal componentSystem, ref DetermineGlobal.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600046F RID: 1135 RVA: 0x00013674 File Offset: 0x00011874
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000470 RID: 1136 RVA: 0x00013680 File Offset: 0x00011880
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040003E7 RID: 999
			public NativeArray<Entity> effectors;

			// Token: 0x040003E8 RID: 1000
			private DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040003E9 RID: 1001
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040003EA RID: 1002
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040003EB RID: 1003
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001AF RID: 431
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000471 RID: 1137 RVA: 0x000136A1 File Offset: 0x000118A1
				public void ScheduleTimeInitialize(DetermineGlobal componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_affected_by.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000472 RID: 1138 RVA: 0x000136C0 File Offset: 0x000118C0
				public DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_affected_by = this.forParameter_affected_by.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040003EC RID: 1004
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040003ED RID: 1005
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CAffectedBy> forParameter_affected_by;

				// Token: 0x020001B0 RID: 432
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040003EE RID: 1006
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040003EF RID: 1007
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CAffectedBy>.Runtime runtime_affected_by;
				}
			}

			// Token: 0x020001B1 RID: 433
			// (Invoke) Token: 0x06000474 RID: 1140
			public unsafe delegate void RunWithoutJobSystem_00000372$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001B2 RID: 434
			internal static class RunWithoutJobSystem_00000372$BurstDirectCall
			{
				// Token: 0x06000477 RID: 1143 RVA: 0x00013705 File Offset: 0x00011905
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.Pointer == 0)
					{
						DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.DeferredCompilation, methodof(DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.Pointer;
				}

				// Token: 0x06000478 RID: 1144 RVA: 0x00013734 File Offset: 0x00011934
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000479 RID: 1145 RVA: 0x0001374C File Offset: 0x0001194C
				public unsafe static void Constructor()
				{
					DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600047A RID: 1146 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600047B RID: 1147 RVA: 0x0001375D File Offset: 0x0001195D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000372$BurstDirectCall()
				{
					DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.Constructor();
				}

				// Token: 0x0600047C RID: 1148 RVA: 0x00013764 File Offset: 0x00011964
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000372$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					DetermineGlobal.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040003F0 RID: 1008
				private static IntPtr Pointer;

				// Token: 0x040003F1 RID: 1009
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
