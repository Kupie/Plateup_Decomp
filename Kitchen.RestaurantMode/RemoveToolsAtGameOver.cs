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
	// Token: 0x020000B3 RID: 179
	public class RemoveToolsAtGameOver : GameOverSystem
	{
		// Token: 0x06000259 RID: 601 RVA: 0x0000ABE7 File Offset: 0x00008DE7
		protected override void Initialise()
		{
			base.Initialise();
			this.Tools = base.GetEntityQuery(new ComponentType[] { typeof(CToolInUse) });
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000AC18 File Offset: 0x00008E18
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Tools);
			ForEachLambdaJobDescription entities = base.Entities;
			RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000ACCC File Offset: 0x00008ECC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RemoveToolsAtGameOver.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000AD1C File Offset: 0x00008F1C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CToolUser>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000AD7F File Offset: 0x00008F7F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000001BD$BurstDirectCall()
		{
			RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.Initialize();
		}

		// Token: 0x04000195 RID: 405
		private EntityQuery Tools;

		// Token: 0x04000196 RID: 406
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000197 RID: 407
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000B5 RID: 181
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000262 RID: 610 RVA: 0x0000A9FE File Offset: 0x00008BFE
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CToolUser tool)
			{
				tool.CurrentTool = default(Entity);
			}

			// Token: 0x06000263 RID: 611 RVA: 0x0000AD94 File Offset: 0x00008F94
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000264 RID: 612 RVA: 0x0000ADD8 File Offset: 0x00008FD8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_tool.For(i));
				}
			}

			// Token: 0x06000265 RID: 613 RVA: 0x0000AE3C File Offset: 0x0000903C
			public void ScheduleTimeInitialize(RemoveToolsAtGameOver componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000266 RID: 614 RVA: 0x0000AE4D File Offset: 0x0000904D
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000267 RID: 615 RVA: 0x0000AE58 File Offset: 0x00009058
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400019A RID: 410
			private RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400019B RID: 411
			[NativeDisableUnsafePtrRestriction]
			private unsafe RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400019C RID: 412
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400019D RID: 413
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000B6 RID: 182
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000268 RID: 616 RVA: 0x0000AE79 File Offset: 0x00009079
				public void ScheduleTimeInitialize(RemoveToolsAtGameOver componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_tool.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000269 RID: 617 RVA: 0x0000AE98 File Offset: 0x00009098
				public RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_tool = this.forParameter_tool.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400019E RID: 414
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400019F RID: 415
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CToolUser> forParameter_tool;

				// Token: 0x020000B7 RID: 183
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040001A0 RID: 416
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040001A1 RID: 417
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CToolUser>.Runtime runtime_tool;
				}
			}

			// Token: 0x020000B8 RID: 184
			// (Invoke) Token: 0x0600026B RID: 619
			public unsafe delegate void RunWithoutJobSystem_000001BD$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000B9 RID: 185
			internal static class RunWithoutJobSystem_000001BD$BurstDirectCall
			{
				// Token: 0x0600026E RID: 622 RVA: 0x0000AEDD File Offset: 0x000090DD
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.Pointer == 0)
					{
						RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.DeferredCompilation, methodof(RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.Pointer;
				}

				// Token: 0x0600026F RID: 623 RVA: 0x0000AF0C File Offset: 0x0000910C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000270 RID: 624 RVA: 0x0000AF24 File Offset: 0x00009124
				public unsafe static void Constructor()
				{
					RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000271 RID: 625 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000272 RID: 626 RVA: 0x0000AF35 File Offset: 0x00009135
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000001BD$BurstDirectCall()
				{
					RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.Constructor();
				}

				// Token: 0x06000273 RID: 627 RVA: 0x0000AF3C File Offset: 0x0000913C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001BD$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RemoveToolsAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040001A2 RID: 418
				private static IntPtr Pointer;

				// Token: 0x040001A3 RID: 419
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
