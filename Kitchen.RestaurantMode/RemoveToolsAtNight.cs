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
	// Token: 0x020000AC RID: 172
	public class RemoveToolsAtNight : StartOfNightSystem
	{
		// Token: 0x0600023E RID: 574 RVA: 0x0000A810 File Offset: 0x00008A10
		protected override void Initialise()
		{
			base.Initialise();
			this.Tools = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CToolInUse) }).None(new ComponentType[] { typeof(CPreservedOvernight) }) });
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000A884 File Offset: 0x00008A84
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Tools);
			ForEachLambdaJobDescription entities = base.Entities;
			RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000A938 File Offset: 0x00008B38
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RemoveToolsAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000A988 File Offset: 0x00008B88
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CToolUser>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000A9EB File Offset: 0x00008BEB
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000001AE$BurstDirectCall()
		{
			RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.Initialize();
		}

		// Token: 0x04000186 RID: 390
		private EntityQuery Tools;

		// Token: 0x04000187 RID: 391
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000188 RID: 392
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000AE RID: 174
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000247 RID: 583 RVA: 0x0000A9FE File Offset: 0x00008BFE
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CToolUser tool)
			{
				tool.CurrentTool = default(Entity);
			}

			// Token: 0x06000248 RID: 584 RVA: 0x0000AA0C File Offset: 0x00008C0C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000249 RID: 585 RVA: 0x0000AA50 File Offset: 0x00008C50
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_tool.For(i));
				}
			}

			// Token: 0x0600024A RID: 586 RVA: 0x0000AAB4 File Offset: 0x00008CB4
			public void ScheduleTimeInitialize(RemoveToolsAtNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600024B RID: 587 RVA: 0x0000AAC5 File Offset: 0x00008CC5
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x0600024C RID: 588 RVA: 0x0000AAD0 File Offset: 0x00008CD0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400018B RID: 395
			private RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400018C RID: 396
			[NativeDisableUnsafePtrRestriction]
			private unsafe RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400018D RID: 397
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400018E RID: 398
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000AF RID: 175
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600024D RID: 589 RVA: 0x0000AAF1 File Offset: 0x00008CF1
				public void ScheduleTimeInitialize(RemoveToolsAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_tool.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600024E RID: 590 RVA: 0x0000AB10 File Offset: 0x00008D10
				public RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_tool = this.forParameter_tool.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400018F RID: 399
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000190 RID: 400
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CToolUser> forParameter_tool;

				// Token: 0x020000B0 RID: 176
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000191 RID: 401
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000192 RID: 402
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CToolUser>.Runtime runtime_tool;
				}
			}

			// Token: 0x020000B1 RID: 177
			// (Invoke) Token: 0x06000250 RID: 592
			public unsafe delegate void RunWithoutJobSystem_000001AE$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000B2 RID: 178
			internal static class RunWithoutJobSystem_000001AE$BurstDirectCall
			{
				// Token: 0x06000253 RID: 595 RVA: 0x0000AB55 File Offset: 0x00008D55
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.Pointer == 0)
					{
						RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.DeferredCompilation, methodof(RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.Pointer;
				}

				// Token: 0x06000254 RID: 596 RVA: 0x0000AB84 File Offset: 0x00008D84
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000255 RID: 597 RVA: 0x0000AB9C File Offset: 0x00008D9C
				public unsafe static void Constructor()
				{
					RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000256 RID: 598 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000257 RID: 599 RVA: 0x0000ABAD File Offset: 0x00008DAD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000001AE$BurstDirectCall()
				{
					RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.Constructor();
				}

				// Token: 0x06000258 RID: 600 RVA: 0x0000ABB4 File Offset: 0x00008DB4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000001AE$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RemoveToolsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000193 RID: 403
				private static IntPtr Pointer;

				// Token: 0x04000194 RID: 404
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
