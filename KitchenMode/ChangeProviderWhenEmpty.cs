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
	// Token: 0x020000B6 RID: 182
	public class ChangeProviderWhenEmpty : GameSystemBase
	{
		// Token: 0x06000106 RID: 262 RVA: 0x00007140 File Offset: 0x00005340
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000071D4 File Offset: 0x000053D4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ChangeProviderWhenEmpty.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007224 File Offset: 0x00005424
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemProvider>(),
				ComponentType.ReadOnly<CChangeProviderWhenEmpty>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00007297 File Offset: 0x00005497
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000111$BurstDirectCall()
		{
			ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.Initialize();
		}

		// Token: 0x04000153 RID: 339
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000154 RID: 340
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000B8 RID: 184
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600010E RID: 270 RVA: 0x000072B2 File Offset: 0x000054B2
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CItemProvider provider, in CChangeProviderWhenEmpty change)
			{
				if (provider.Available == 0 && !provider.Matches(change.ReplaceItem))
				{
					provider.SetAsItem(change.ReplaceItem);
				}
			}

			// Token: 0x0600010F RID: 271 RVA: 0x000072D8 File Offset: 0x000054D8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000110 RID: 272 RVA: 0x0000731C File Offset: 0x0000551C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_provider.For(i), runtimes.runtime_change.For(i));
				}
			}

			// Token: 0x06000111 RID: 273 RVA: 0x0000738F File Offset: 0x0000558F
			public void ScheduleTimeInitialize(ChangeProviderWhenEmpty componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000112 RID: 274 RVA: 0x000073A0 File Offset: 0x000055A0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000113 RID: 275 RVA: 0x000073AC File Offset: 0x000055AC
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000157 RID: 343
			private ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000158 RID: 344
			[NativeDisableUnsafePtrRestriction]
			private unsafe ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000159 RID: 345
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400015A RID: 346
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000B9 RID: 185
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000114 RID: 276 RVA: 0x000073CD File Offset: 0x000055CD
				public void ScheduleTimeInitialize(ChangeProviderWhenEmpty componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_change.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000115 RID: 277 RVA: 0x000073F8 File Offset: 0x000055F8
				public ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400015B RID: 347
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400015C RID: 348
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x0400015D RID: 349
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CChangeProviderWhenEmpty> forParameter_change;

				// Token: 0x020000BA RID: 186
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400015E RID: 350
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400015F RID: 351
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;

					// Token: 0x04000160 RID: 352
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CChangeProviderWhenEmpty>.Runtime runtime_change;
				}
			}

			// Token: 0x020000BB RID: 187
			// (Invoke) Token: 0x06000117 RID: 279
			public unsafe delegate void RunWithoutJobSystem_00000111$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000BC RID: 188
			internal static class RunWithoutJobSystem_00000111$BurstDirectCall
			{
				// Token: 0x0600011A RID: 282 RVA: 0x00007452 File Offset: 0x00005652
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.Pointer == 0)
					{
						ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.DeferredCompilation, methodof(ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.Pointer;
				}

				// Token: 0x0600011B RID: 283 RVA: 0x00007480 File Offset: 0x00005680
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600011C RID: 284 RVA: 0x00007498 File Offset: 0x00005698
				public unsafe static void Constructor()
				{
					ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600011D RID: 285 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x0600011E RID: 286 RVA: 0x000074A9 File Offset: 0x000056A9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000111$BurstDirectCall()
				{
					ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.Constructor();
				}

				// Token: 0x0600011F RID: 287 RVA: 0x000074B0 File Offset: 0x000056B0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000111$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ChangeProviderWhenEmpty.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000161 RID: 353
				private static IntPtr Pointer;

				// Token: 0x04000162 RID: 354
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
