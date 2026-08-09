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
	// Token: 0x020000A5 RID: 165
	public class RemoveShoesAtGameOver : GameOverSystem
	{
		// Token: 0x06000224 RID: 548 RVA: 0x0000A4C0 File Offset: 0x000086C0
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000A55C File Offset: 0x0000875C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RemoveShoesAtGameOver.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000A5AC File Offset: 0x000087AC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlayer>(),
				ComponentType.ReadWrite<CPlayerCosmetics>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000A61F File Offset: 0x0000881F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000019F$BurstDirectCall()
		{
			RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.Initialize();
		}

		// Token: 0x04000178 RID: 376
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000179 RID: 377
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000A7 RID: 167
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600022C RID: 556 RVA: 0x0000A0ED File Offset: 0x000082ED
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CPlayerCosmetics cosmetics)
			{
				cosmetics.Shoe = PlayerShoe.None;
			}

			// Token: 0x0600022D RID: 557 RVA: 0x0000A634 File Offset: 0x00008834
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600022E RID: 558 RVA: 0x0000A678 File Offset: 0x00008878
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_cosmetics.For(i));
				}
			}

			// Token: 0x0600022F RID: 559 RVA: 0x0000A6DC File Offset: 0x000088DC
			public void ScheduleTimeInitialize(RemoveShoesAtGameOver componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000230 RID: 560 RVA: 0x0000A6ED File Offset: 0x000088ED
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000231 RID: 561 RVA: 0x0000A6F8 File Offset: 0x000088F8
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400017C RID: 380
			private RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400017D RID: 381
			[NativeDisableUnsafePtrRestriction]
			private unsafe RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400017E RID: 382
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400017F RID: 383
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000A8 RID: 168
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000232 RID: 562 RVA: 0x0000A719 File Offset: 0x00008919
				public void ScheduleTimeInitialize(RemoveShoesAtGameOver componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_cosmetics.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000233 RID: 563 RVA: 0x0000A738 File Offset: 0x00008938
				public RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cosmetics = this.forParameter_cosmetics.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000180 RID: 384
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000181 RID: 385
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_cosmetics;

				// Token: 0x020000A9 RID: 169
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000182 RID: 386
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000183 RID: 387
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.Runtime runtime_cosmetics;
				}
			}

			// Token: 0x020000AA RID: 170
			// (Invoke) Token: 0x06000235 RID: 565
			public unsafe delegate void RunWithoutJobSystem_0000019F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000AB RID: 171
			internal static class RunWithoutJobSystem_0000019F$BurstDirectCall
			{
				// Token: 0x06000238 RID: 568 RVA: 0x0000A77D File Offset: 0x0000897D
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.Pointer == 0)
					{
						RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.DeferredCompilation, methodof(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.Pointer;
				}

				// Token: 0x06000239 RID: 569 RVA: 0x0000A7AC File Offset: 0x000089AC
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600023A RID: 570 RVA: 0x0000A7C4 File Offset: 0x000089C4
				public unsafe static void Constructor()
				{
					RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600023B RID: 571 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x0600023C RID: 572 RVA: 0x0000A7D5 File Offset: 0x000089D5
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000019F$BurstDirectCall()
				{
					RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.Constructor();
				}

				// Token: 0x0600023D RID: 573 RVA: 0x0000A7DC File Offset: 0x000089DC
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000019F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000184 RID: 388
				private static IntPtr Pointer;

				// Token: 0x04000185 RID: 389
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
