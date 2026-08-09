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
	// Token: 0x02000106 RID: 262
	public class RemoveShoesAtGameOver : FranchiseSystem
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x00011E48 File Offset: 0x00010048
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

		// Token: 0x060002E7 RID: 743 RVA: 0x00011EDC File Offset: 0x000100DC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RemoveShoesAtGameOver.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00011F2C File Offset: 0x0001012C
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

		// Token: 0x060002E9 RID: 745 RVA: 0x00011F9F File Offset: 0x0001019F
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000002CC$BurstDirectCall()
		{
			RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.Initialize();
		}

		// Token: 0x040002B3 RID: 691
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002B4 RID: 692
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000108 RID: 264
		[NoAlias]
		[DOTSCompilerGenerated]
		[BurstCompile]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060002ED RID: 749 RVA: 0x00011FB2 File Offset: 0x000101B2
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CPlayerCosmetics cosmetics)
			{
				cosmetics.Shoe = PlayerShoe.None;
			}

			// Token: 0x060002EE RID: 750 RVA: 0x00011FBC File Offset: 0x000101BC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002EF RID: 751 RVA: 0x00012000 File Offset: 0x00010200
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_cosmetics.For(i));
				}
			}

			// Token: 0x060002F0 RID: 752 RVA: 0x00012064 File Offset: 0x00010264
			public void ScheduleTimeInitialize(RemoveShoesAtGameOver componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060002F1 RID: 753 RVA: 0x00012075 File Offset: 0x00010275
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060002F2 RID: 754 RVA: 0x00012080 File Offset: 0x00010280
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002B7 RID: 695
			private RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002B8 RID: 696
			[NativeDisableUnsafePtrRestriction]
			private unsafe RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002B9 RID: 697
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040002BA RID: 698
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000109 RID: 265
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002F3 RID: 755 RVA: 0x000120A1 File Offset: 0x000102A1
				public void ScheduleTimeInitialize(RemoveShoesAtGameOver componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_cosmetics.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060002F4 RID: 756 RVA: 0x000120C0 File Offset: 0x000102C0
				public RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cosmetics = this.forParameter_cosmetics.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002BB RID: 699
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002BC RID: 700
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_cosmetics;

				// Token: 0x0200010A RID: 266
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040002BD RID: 701
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002BE RID: 702
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.Runtime runtime_cosmetics;
				}
			}

			// Token: 0x0200010B RID: 267
			// (Invoke) Token: 0x060002F6 RID: 758
			public unsafe delegate void RunWithoutJobSystem_000002CC$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200010C RID: 268
			internal static class RunWithoutJobSystem_000002CC$BurstDirectCall
			{
				// Token: 0x060002F9 RID: 761 RVA: 0x00012105 File Offset: 0x00010305
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.Pointer == 0)
					{
						RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.DeferredCompilation, methodof(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.Pointer;
				}

				// Token: 0x060002FA RID: 762 RVA: 0x00012134 File Offset: 0x00010334
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060002FB RID: 763 RVA: 0x0001214C File Offset: 0x0001034C
				public unsafe static void Constructor()
				{
					RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060002FC RID: 764 RVA: 0x00002B13 File Offset: 0x00000D13
				public static void Initialize()
				{
				}

				// Token: 0x060002FD RID: 765 RVA: 0x0001215D File Offset: 0x0001035D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000002CC$BurstDirectCall()
				{
					RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.Constructor();
				}

				// Token: 0x060002FE RID: 766 RVA: 0x00012164 File Offset: 0x00010364
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000002CC$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RemoveShoesAtGameOver.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040002BF RID: 703
				private static IntPtr Pointer;

				// Token: 0x040002C0 RID: 704
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
