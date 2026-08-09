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
	// Token: 0x020001BE RID: 446
	public class SetupUserInputCaptures : GenericSystemBase
	{
		// Token: 0x060005C3 RID: 1475 RVA: 0x00017998 File Offset: 0x00015B98
		protected override void Initialise()
		{
			base.Initialise();
			this.Users = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CInputData)
			});
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000179EC File Offset: 0x00015BEC
		protected override void OnUpdate()
		{
			SetupUserInputCaptures.<>c__DisplayClass2_0 CS$<>8__locals1 = default(SetupUserInputCaptures.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.user_entities = this.Users.ToEntityArray(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.user_entities.Dispose();
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00017B84 File Offset: 0x00015D84
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SetupUserInputCaptures.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = SetupUserInputCaptures.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00017C10 File Offset: 0x00015E10
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CCaptureInput>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CCapturedUserInput>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00017C98 File Offset: 0x00015E98
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CCapturedUserInput>(),
				ComponentType.ReadOnly<CCaptureInput>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00017D0B File Offset: 0x00015F0B
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000512$BurstDirectCall()
		{
			SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.Initialize();
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00017D12 File Offset: 0x00015F12
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_0000051B$BurstDirectCall()
		{
			SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.Initialize();
		}

		// Token: 0x040004CA RID: 1226
		private EntityQuery Users;

		// Token: 0x040004CB RID: 1227
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040004CC RID: 1228
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040004CD RID: 1229
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040004CE RID: 1230
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x020001C0 RID: 448
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060005CE RID: 1486 RVA: 0x00017D44 File Offset: 0x00015F44
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CCaptureInput capture)
			{
				DynamicBuffer<CCapturedUserInput> dynamicBuffer = this.ecb.AddBuffer<CCapturedUserInput>(e);
				for (int i = 0; i < this.user_entities.Length; i++)
				{
					if (capture.AllUsers || this._ComponentDataFromEntity_CPlayer_0[this.user_entities[i]].ID == capture.UserID)
					{
						dynamicBuffer.Add(new CCapturedUserInput
						{
							User = this.user_entities[i]
						});
					}
				}
			}

			// Token: 0x060005CF RID: 1487 RVA: 0x00017DC5 File Offset: 0x00015FC5
			public void ReadFromDisplayClass(ref SetupUserInputCaptures.<>c__DisplayClass2_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.user_entities = displayClass.user_entities;
			}

			// Token: 0x060005D0 RID: 1488 RVA: 0x00017DDF File Offset: 0x00015FDF
			public void WriteToDisplayClass(ref SetupUserInputCaptures.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.user_entities = this.user_entities;
			}

			// Token: 0x060005D1 RID: 1489 RVA: 0x00017DFC File Offset: 0x00015FFC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005D2 RID: 1490 RVA: 0x00017E40 File Offset: 0x00016040
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_capture.For(i));
				}
			}

			// Token: 0x060005D3 RID: 1491 RVA: 0x00017EA4 File Offset: 0x000160A4
			public void ScheduleTimeInitialize(SetupUserInputCaptures componentSystem, ref SetupUserInputCaptures.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
			}

			// Token: 0x060005D4 RID: 1492 RVA: 0x00017EC9 File Offset: 0x000160C9
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060005D5 RID: 1493 RVA: 0x00017ED4 File Offset: 0x000160D4
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004D2 RID: 1234
			public EntityCommandBuffer ecb;

			// Token: 0x040004D3 RID: 1235
			public NativeArray<Entity> user_entities;

			// Token: 0x040004D4 RID: 1236
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x040004D5 RID: 1237
			private SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004D6 RID: 1238
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004D7 RID: 1239
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040004D8 RID: 1240
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001C1 RID: 449
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060005D6 RID: 1494 RVA: 0x00017EF5 File Offset: 0x000160F5
				public void ScheduleTimeInitialize(SetupUserInputCaptures componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_capture.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060005D7 RID: 1495 RVA: 0x00017F14 File Offset: 0x00016114
				public SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_capture = this.forParameter_capture.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004D9 RID: 1241
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004DA RID: 1242
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CCaptureInput> forParameter_capture;

				// Token: 0x020001C2 RID: 450
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040004DB RID: 1243
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004DC RID: 1244
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CCaptureInput>.Runtime runtime_capture;
				}
			}

			// Token: 0x020001C3 RID: 451
			// (Invoke) Token: 0x060005D9 RID: 1497
			public unsafe delegate void RunWithoutJobSystem_00000512$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001C4 RID: 452
			internal static class RunWithoutJobSystem_00000512$BurstDirectCall
			{
				// Token: 0x060005DC RID: 1500 RVA: 0x00017F59 File Offset: 0x00016159
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.Pointer == 0)
					{
						SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.DeferredCompilation, methodof(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.Pointer;
				}

				// Token: 0x060005DD RID: 1501 RVA: 0x00017F88 File Offset: 0x00016188
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060005DE RID: 1502 RVA: 0x00017FA0 File Offset: 0x000161A0
				public unsafe static void Constructor()
				{
					SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060005DF RID: 1503 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x060005E0 RID: 1504 RVA: 0x00017FB1 File Offset: 0x000161B1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000512$BurstDirectCall()
				{
					SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.Constructor();
				}

				// Token: 0x060005E1 RID: 1505 RVA: 0x00017FB8 File Offset: 0x000161B8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000512$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040004DD RID: 1245
				private static IntPtr Pointer;

				// Token: 0x040004DE RID: 1246
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x020001C5 RID: 453
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060005E2 RID: 1506 RVA: 0x00017FEC File Offset: 0x000161EC
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CCapturedUserInput> captures, in CCaptureInput capture)
			{
				captures.Clear();
				for (int i = 0; i < this.user_entities.Length; i++)
				{
					if (capture.AllUsers || this._ComponentDataFromEntity_CPlayer_0[this.user_entities[i]].ID == capture.UserID)
					{
						captures.Add(new CCapturedUserInput
						{
							User = this.user_entities[i]
						});
					}
				}
			}

			// Token: 0x060005E3 RID: 1507 RVA: 0x00018065 File Offset: 0x00016265
			public void ReadFromDisplayClass(ref SetupUserInputCaptures.<>c__DisplayClass2_0 displayClass)
			{
				this.user_entities = displayClass.user_entities;
			}

			// Token: 0x060005E4 RID: 1508 RVA: 0x00018073 File Offset: 0x00016273
			public void WriteToDisplayClass(ref SetupUserInputCaptures.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.user_entities = this.user_entities;
			}

			// Token: 0x060005E5 RID: 1509 RVA: 0x00018084 File Offset: 0x00016284
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005E6 RID: 1510 RVA: 0x000180C8 File Offset: 0x000162C8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CCapturedUserInput> dynamicBuffer = runtimes.runtime_captures.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer, runtimes.runtime_capture.For(i));
				}
			}

			// Token: 0x060005E7 RID: 1511 RVA: 0x00018143 File Offset: 0x00016343
			public void ScheduleTimeInitialize(SetupUserInputCaptures componentSystem, ref SetupUserInputCaptures.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
			}

			// Token: 0x060005E8 RID: 1512 RVA: 0x00018168 File Offset: 0x00016368
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060005E9 RID: 1513 RVA: 0x00018174 File Offset: 0x00016374
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004DF RID: 1247
			public NativeArray<Entity> user_entities;

			// Token: 0x040004E0 RID: 1248
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x040004E1 RID: 1249
			private SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004E2 RID: 1250
			[NativeDisableUnsafePtrRestriction]
			private unsafe SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004E3 RID: 1251
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x040004E4 RID: 1252
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020001C6 RID: 454
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060005EA RID: 1514 RVA: 0x00018195 File Offset: 0x00016395
				public void ScheduleTimeInitialize(SetupUserInputCaptures componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_captures.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_capture.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060005EB RID: 1515 RVA: 0x000181C0 File Offset: 0x000163C0
				public SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_captures = this.forParameter_captures.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_capture = this.forParameter_capture.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004E5 RID: 1253
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004E6 RID: 1254
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput> forParameter_captures;

				// Token: 0x040004E7 RID: 1255
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCaptureInput> forParameter_capture;

				// Token: 0x020001C7 RID: 455
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x040004E8 RID: 1256
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004E9 RID: 1257
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CCapturedUserInput>.Runtime runtime_captures;

					// Token: 0x040004EA RID: 1258
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CCaptureInput>.Runtime runtime_capture;
				}
			}

			// Token: 0x020001C8 RID: 456
			// (Invoke) Token: 0x060005ED RID: 1517
			public unsafe delegate void RunWithoutJobSystem_0000051B$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020001C9 RID: 457
			internal static class RunWithoutJobSystem_0000051B$BurstDirectCall
			{
				// Token: 0x060005F0 RID: 1520 RVA: 0x0001821A File Offset: 0x0001641A
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.Pointer == 0)
					{
						SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.DeferredCompilation, methodof(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.Pointer;
				}

				// Token: 0x060005F1 RID: 1521 RVA: 0x00018248 File Offset: 0x00016448
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060005F2 RID: 1522 RVA: 0x00018260 File Offset: 0x00016460
				public unsafe static void Constructor()
				{
					SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060005F3 RID: 1523 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x060005F4 RID: 1524 RVA: 0x00018271 File Offset: 0x00016471
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000051B$BurstDirectCall()
				{
					SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.Constructor();
				}

				// Token: 0x060005F5 RID: 1525 RVA: 0x00018278 File Offset: 0x00016478
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000051B$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					SetupUserInputCaptures.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x040004EB RID: 1259
				private static IntPtr Pointer;

				// Token: 0x040004EC RID: 1260
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
