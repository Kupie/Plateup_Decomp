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
	// Token: 0x02000163 RID: 355
	public class UnlockDeskIterators : RestaurantSystem
	{
		// Token: 0x06000497 RID: 1175 RVA: 0x00015320 File Offset: 0x00013520
		protected override void OnUpdate()
		{
			STime stime;
			if (base.Has<SIsNightTime>() || (base.Require<STime>(out stime) && stime.TimeOfDayUnbounded > 1f))
			{
				ForEachLambdaJobDescription entities = base.Entities;
				UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}
			if (base.Has<SIsDayFirstUpdate>())
			{
				ForEachLambdaJobDescription entities2 = base.Entities;
				UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1);
				<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob1_profilerMarker.End();
				}
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00015484 File Offset: 0x00013684
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UnlockDeskIterators.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = UnlockDeskIterators.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00015510 File Offset: 0x00013710
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CApplianceDeskIterate>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00015574 File Offset: 0x00013774
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CApplianceDeskIterate>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000155D7 File Offset: 0x000137D7
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_000003A8$BurstDirectCall()
		{
			UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.Initialize();
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000155DE File Offset: 0x000137DE
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_000003AF$BurstDirectCall()
		{
			UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.Initialize();
		}

		// Token: 0x04000356 RID: 854
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000357 RID: 855
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000358 RID: 856
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000359 RID: 857
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000165 RID: 357
		[DOTSCompilerGenerated]
		[BurstCompile]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060004A2 RID: 1186 RVA: 0x000155F1 File Offset: 0x000137F1
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CApplianceDeskIterate desk)
			{
				desk.IsLocked = true;
			}

			// Token: 0x060004A3 RID: 1187 RVA: 0x000155FC File Offset: 0x000137FC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060004A4 RID: 1188 RVA: 0x00015640 File Offset: 0x00013840
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_desk.For(i));
				}
			}

			// Token: 0x060004A5 RID: 1189 RVA: 0x000156A4 File Offset: 0x000138A4
			public void ScheduleTimeInitialize(UnlockDeskIterators componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060004A6 RID: 1190 RVA: 0x000156B5 File Offset: 0x000138B5
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060004A7 RID: 1191 RVA: 0x000156C0 File Offset: 0x000138C0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400035D RID: 861
			private UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400035E RID: 862
			[NativeDisableUnsafePtrRestriction]
			private unsafe UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400035F RID: 863
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000360 RID: 864
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000166 RID: 358
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060004A8 RID: 1192 RVA: 0x000156E1 File Offset: 0x000138E1
				public void ScheduleTimeInitialize(UnlockDeskIterators componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_desk.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060004A9 RID: 1193 RVA: 0x00015700 File Offset: 0x00013900
				public UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_desk = this.forParameter_desk.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000361 RID: 865
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000362 RID: 866
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate> forParameter_desk;

				// Token: 0x02000167 RID: 359
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000363 RID: 867
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000364 RID: 868
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate>.Runtime runtime_desk;
				}
			}

			// Token: 0x02000168 RID: 360
			// (Invoke) Token: 0x060004AB RID: 1195
			public unsafe delegate void RunWithoutJobSystem_000003A8$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000169 RID: 361
			internal static class RunWithoutJobSystem_000003A8$BurstDirectCall
			{
				// Token: 0x060004AE RID: 1198 RVA: 0x00015745 File Offset: 0x00013945
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.Pointer == 0)
					{
						UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.DeferredCompilation, methodof(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.Pointer;
				}

				// Token: 0x060004AF RID: 1199 RVA: 0x00015774 File Offset: 0x00013974
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060004B0 RID: 1200 RVA: 0x0001578C File Offset: 0x0001398C
				public unsafe static void Constructor()
				{
					UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060004B1 RID: 1201 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060004B2 RID: 1202 RVA: 0x0001579D File Offset: 0x0001399D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000003A8$BurstDirectCall()
				{
					UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.Constructor();
				}

				// Token: 0x060004B3 RID: 1203 RVA: 0x000157A4 File Offset: 0x000139A4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_000003A8$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000365 RID: 869
				private static IntPtr Pointer;

				// Token: 0x04000366 RID: 870
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x0200016A RID: 362
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060004B4 RID: 1204 RVA: 0x000157D7 File Offset: 0x000139D7
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CApplianceDeskIterate desk)
			{
				desk.NextUpdateTime = 0f;
				desk.IsLocked = false;
			}

			// Token: 0x060004B5 RID: 1205 RVA: 0x000157EC File Offset: 0x000139EC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060004B6 RID: 1206 RVA: 0x00015830 File Offset: 0x00013A30
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_desk.For(i));
				}
			}

			// Token: 0x060004B7 RID: 1207 RVA: 0x00015894 File Offset: 0x00013A94
			public void ScheduleTimeInitialize(UnlockDeskIterators componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060004B8 RID: 1208 RVA: 0x000158A5 File Offset: 0x00013AA5
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x060004B9 RID: 1209 RVA: 0x000158B0 File Offset: 0x00013AB0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000367 RID: 871
			private UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000368 RID: 872
			[NativeDisableUnsafePtrRestriction]
			private unsafe UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000369 RID: 873
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0400036A RID: 874
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x0200016B RID: 363
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060004BA RID: 1210 RVA: 0x000158D1 File Offset: 0x00013AD1
				public void ScheduleTimeInitialize(UnlockDeskIterators componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_desk.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060004BB RID: 1211 RVA: 0x000158F0 File Offset: 0x00013AF0
				public UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_desk = this.forParameter_desk.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400036B RID: 875
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400036C RID: 876
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate> forParameter_desk;

				// Token: 0x0200016C RID: 364
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400036D RID: 877
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400036E RID: 878
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate>.Runtime runtime_desk;
				}
			}

			// Token: 0x0200016D RID: 365
			// (Invoke) Token: 0x060004BD RID: 1213
			public unsafe delegate void RunWithoutJobSystem_000003AF$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x0200016E RID: 366
			internal static class RunWithoutJobSystem_000003AF$BurstDirectCall
			{
				// Token: 0x060004C0 RID: 1216 RVA: 0x00015935 File Offset: 0x00013B35
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.Pointer == 0)
					{
						UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.DeferredCompilation, methodof(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.Pointer;
				}

				// Token: 0x060004C1 RID: 1217 RVA: 0x00015964 File Offset: 0x00013B64
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x060004C2 RID: 1218 RVA: 0x0001597C File Offset: 0x00013B7C
				public unsafe static void Constructor()
				{
					UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x060004C3 RID: 1219 RVA: 0x00003832 File Offset: 0x00001A32
				public static void Initialize()
				{
				}

				// Token: 0x060004C4 RID: 1220 RVA: 0x0001598D File Offset: 0x00013B8D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_000003AF$BurstDirectCall()
				{
					UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.Constructor();
				}

				// Token: 0x060004C5 RID: 1221 RVA: 0x00015994 File Offset: 0x00013B94
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_000003AF$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					UnlockDeskIterators.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400036F RID: 879
				private static IntPtr Pointer;

				// Token: 0x04000370 RID: 880
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
