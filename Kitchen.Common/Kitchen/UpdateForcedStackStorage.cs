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
	// Token: 0x02000079 RID: 121
	[UpdateBefore(typeof(CycleStorageAppliance))]
	public class UpdateForcedStackStorage : GenericSystemBase
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x0000518C File Offset: 0x0000338C
		protected override void OnUpdate()
		{
			UpdateForcedStackStorage.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdateForcedStackStorage.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00005270 File Offset: 0x00003470
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateForcedStackStorage.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000052C0 File Offset: 0x000034C0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<CItemStorage>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CCycleItemStorage>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005356 File Offset: 0x00003556
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000000D1$BurstDirectCall()
		{
			UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.Initialize();
		}

		// Token: 0x040000D0 RID: 208
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040000D1 RID: 209
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200007B RID: 123
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000F0 RID: 240 RVA: 0x00005374 File Offset: 0x00003574
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CItemHolder held, in CItemStorage storage)
			{
				if (!storage.IsStack)
				{
					return;
				}
				if (held.HeldItem != default(Entity))
				{
					return;
				}
				this.ecb.AddComponent<CCycleItemStorage>(e);
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x000053AD File Offset: 0x000035AD
			public void ReadFromDisplayClass(ref UpdateForcedStackStorage.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060000F2 RID: 242 RVA: 0x000053BB File Offset: 0x000035BB
			public void WriteToDisplayClass(ref UpdateForcedStackStorage.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060000F3 RID: 243 RVA: 0x000053CC File Offset: 0x000035CC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000F4 RID: 244 RVA: 0x00005410 File Offset: 0x00003610
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_held.For(i), runtimes.runtime_storage.For(i));
				}
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x00005483 File Offset: 0x00003683
			public void ScheduleTimeInitialize(UpdateForcedStackStorage componentSystem, ref UpdateForcedStackStorage.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060000F6 RID: 246 RVA: 0x0000549B File Offset: 0x0000369B
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060000F7 RID: 247 RVA: 0x000054A4 File Offset: 0x000036A4
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040000D3 RID: 211
			public EntityCommandBuffer ecb;

			// Token: 0x040000D4 RID: 212
			private UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040000D5 RID: 213
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040000D6 RID: 214
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040000D7 RID: 215
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200007C RID: 124
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000F8 RID: 248 RVA: 0x000054C5 File Offset: 0x000036C5
				public void ScheduleTimeInitialize(UpdateForcedStackStorage componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_held.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_storage.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000F9 RID: 249 RVA: 0x000054F0 File Offset: 0x000036F0
				public UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held = this.forParameter_held.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_storage = this.forParameter_storage.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040000D8 RID: 216
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040000D9 RID: 217
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_held;

				// Token: 0x040000DA RID: 218
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemStorage> forParameter_storage;

				// Token: 0x0200007D RID: 125
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040000DB RID: 219
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000DC RID: 220
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_held;

					// Token: 0x040000DD RID: 221
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemStorage>.Runtime runtime_storage;
				}
			}

			// Token: 0x0200007E RID: 126
			// (Invoke) Token: 0x060000FB RID: 251
			public unsafe delegate void RunWithoutJobSystem_000000D1$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200007F RID: 127
			internal static class RunWithoutJobSystem_000000D1$BurstDirectCall
			{
				// Token: 0x060000FE RID: 254 RVA: 0x0000554A File Offset: 0x0000374A
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.Pointer == 0)
					{
						UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.DeferredCompilation, methodof(UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.Pointer;
				}

				// Token: 0x060000FF RID: 255 RVA: 0x00005578 File Offset: 0x00003778
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000100 RID: 256 RVA: 0x00005590 File Offset: 0x00003790
				public unsafe static void Constructor()
				{
					UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000101 RID: 257 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06000102 RID: 258 RVA: 0x000055A1 File Offset: 0x000037A1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000000D1$BurstDirectCall()
				{
					UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.Constructor();
				}

				// Token: 0x06000103 RID: 259 RVA: 0x000055A8 File Offset: 0x000037A8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000000D1$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UpdateForcedStackStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040000DE RID: 222
				private static IntPtr Pointer;

				// Token: 0x040000DF RID: 223
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
