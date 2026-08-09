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
	// Token: 0x02000099 RID: 153
	public class RemoveShoesAtNight : StartOfNightSystem
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x00009E4C File Offset: 0x0000804C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			ForEachLambdaJobDescription entities2 = base.Entities;
			RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00009F70 File Offset: 0x00008170
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RemoveShoesAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = RemoveShoesAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00009FFC File Offset: 0x000081FC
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

		// Token: 0x060001F9 RID: 505 RVA: 0x0000A070 File Offset: 0x00008270
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CShoeSelector>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000A0D3 File Offset: 0x000082D3
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000018A$BurstDirectCall()
		{
			RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.Initialize();
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000A0DA File Offset: 0x000082DA
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_00000191$BurstDirectCall()
		{
			RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.Initialize();
		}

		// Token: 0x0400015D RID: 349
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400015E RID: 350
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0400015F RID: 351
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000160 RID: 352
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x0200009B RID: 155
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000200 RID: 512 RVA: 0x0000A0ED File Offset: 0x000082ED
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CPlayerCosmetics cosmetics)
			{
				cosmetics.Shoe = PlayerShoe.None;
			}

			// Token: 0x06000201 RID: 513 RVA: 0x0000A0F8 File Offset: 0x000082F8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000202 RID: 514 RVA: 0x0000A13C File Offset: 0x0000833C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_cosmetics.For(i));
				}
			}

			// Token: 0x06000203 RID: 515 RVA: 0x0000A1A0 File Offset: 0x000083A0
			public void ScheduleTimeInitialize(RemoveShoesAtNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000204 RID: 516 RVA: 0x0000A1B1 File Offset: 0x000083B1
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000205 RID: 517 RVA: 0x0000A1BC File Offset: 0x000083BC
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000164 RID: 356
			private RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000165 RID: 357
			[NativeDisableUnsafePtrRestriction]
			private unsafe RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000166 RID: 358
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000167 RID: 359
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200009C RID: 156
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000206 RID: 518 RVA: 0x0000A1DD File Offset: 0x000083DD
				public void ScheduleTimeInitialize(RemoveShoesAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_cosmetics.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000207 RID: 519 RVA: 0x0000A1FC File Offset: 0x000083FC
				public RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cosmetics = this.forParameter_cosmetics.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000168 RID: 360
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000169 RID: 361
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_cosmetics;

				// Token: 0x0200009D RID: 157
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400016A RID: 362
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400016B RID: 363
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.Runtime runtime_cosmetics;
				}
			}

			// Token: 0x0200009E RID: 158
			// (Invoke) Token: 0x06000209 RID: 521
			public unsafe delegate void RunWithoutJobSystem_0000018A$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200009F RID: 159
			internal static class RunWithoutJobSystem_0000018A$BurstDirectCall
			{
				// Token: 0x0600020C RID: 524 RVA: 0x0000A241 File Offset: 0x00008441
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.Pointer == 0)
					{
						RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.DeferredCompilation, methodof(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.Pointer;
				}

				// Token: 0x0600020D RID: 525 RVA: 0x0000A270 File Offset: 0x00008470
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x0600020E RID: 526 RVA: 0x0000A288 File Offset: 0x00008488
				public unsafe static void Constructor()
				{
					RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600020F RID: 527 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000210 RID: 528 RVA: 0x0000A299 File Offset: 0x00008499
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000018A$BurstDirectCall()
				{
					RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.Constructor();
				}

				// Token: 0x06000211 RID: 529 RVA: 0x0000A2A0 File Offset: 0x000084A0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000018A$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400016C RID: 364
				private static IntPtr Pointer;

				// Token: 0x0400016D RID: 365
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x020000A0 RID: 160
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000212 RID: 530 RVA: 0x0000A2D3 File Offset: 0x000084D3
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CShoeSelector shoe)
			{
				shoe.Available = shoe.Max;
			}

			// Token: 0x06000213 RID: 531 RVA: 0x0000A2E4 File Offset: 0x000084E4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000214 RID: 532 RVA: 0x0000A328 File Offset: 0x00008528
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_shoe.For(i));
				}
			}

			// Token: 0x06000215 RID: 533 RVA: 0x0000A38C File Offset: 0x0000858C
			public void ScheduleTimeInitialize(RemoveShoesAtNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000216 RID: 534 RVA: 0x0000A39D File Offset: 0x0000859D
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000217 RID: 535 RVA: 0x0000A3A8 File Offset: 0x000085A8
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400016E RID: 366
			private RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400016F RID: 367
			[NativeDisableUnsafePtrRestriction]
			private unsafe RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000170 RID: 368
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000171 RID: 369
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020000A1 RID: 161
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000218 RID: 536 RVA: 0x0000A3C9 File Offset: 0x000085C9
				public void ScheduleTimeInitialize(RemoveShoesAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_shoe.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000219 RID: 537 RVA: 0x0000A3E8 File Offset: 0x000085E8
				public RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_shoe = this.forParameter_shoe.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000172 RID: 370
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000173 RID: 371
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CShoeSelector> forParameter_shoe;

				// Token: 0x020000A2 RID: 162
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000174 RID: 372
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000175 RID: 373
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CShoeSelector>.Runtime runtime_shoe;
				}
			}

			// Token: 0x020000A3 RID: 163
			// (Invoke) Token: 0x0600021B RID: 539
			public unsafe delegate void RunWithoutJobSystem_00000191$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020000A4 RID: 164
			internal static class RunWithoutJobSystem_00000191$BurstDirectCall
			{
				// Token: 0x0600021E RID: 542 RVA: 0x0000A42D File Offset: 0x0000862D
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.Pointer == 0)
					{
						RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.DeferredCompilation, methodof(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.Pointer;
				}

				// Token: 0x0600021F RID: 543 RVA: 0x0000A45C File Offset: 0x0000865C
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000220 RID: 544 RVA: 0x0000A474 File Offset: 0x00008674
				public unsafe static void Constructor()
				{
					RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000221 RID: 545 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x06000222 RID: 546 RVA: 0x0000A485 File Offset: 0x00008685
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000191$BurstDirectCall()
				{
					RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.Constructor();
				}

				// Token: 0x06000223 RID: 547 RVA: 0x0000A48C File Offset: 0x0000868C
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_00000191$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					RemoveShoesAtNight.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000176 RID: 374
				private static IntPtr Pointer;

				// Token: 0x04000177 RID: 375
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
