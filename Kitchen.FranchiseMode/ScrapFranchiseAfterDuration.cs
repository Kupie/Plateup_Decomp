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
	// Token: 0x0200001F RID: 31
	public class ScrapFranchiseAfterDuration : GenericChoicePopupManager
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003993 File Offset: 0x00001B93
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.ScrapFranchiseInFranchiseMode;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003996 File Offset: 0x00001B96
		public override Entity CreateNewPopup(Entity request)
		{
			return base.PopupUtilities.CreateGenericPopup(GenericChoiceType.AcceptOrCancel, PopupType.ScrapFranchiseInFranchiseMode, PopupLocation.Centre);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000039AA File Offset: 0x00001BAA
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			if (decision == GenericChoiceDecision.Accept)
			{
				this.GrantExp();
			}
			return true;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000039B8 File Offset: 0x00001BB8
		protected override void OnUpdate()
		{
			ScrapFranchiseAfterDuration.<>c__DisplayClass4_0 CS$<>8__locals1 = default(ScrapFranchiseAfterDuration.<>c__DisplayClass4_0);
			SFranchiseSelector sfranchiseSelector;
			if (!base.Require<SFranchiseSelector>(out sfranchiseSelector))
			{
				return;
			}
			if (!base.EntityManager.HasComponent<CFranchiseItem>(sfranchiseSelector.SelectedFranchise))
			{
				return;
			}
			CS$<>8__locals1.should_scrap = false;
			ForEachLambdaJobDescription entities = base.Entities;
			ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.should_scrap)
			{
				base.PopupUtilities.RequestManagedPopup(PopupType.ScrapFranchiseInFranchiseMode);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003AC8 File Offset: 0x00001CC8
		protected void GrantExp()
		{
			SFranchiseSelector sfranchiseSelector;
			if (!base.Require<SFranchiseSelector>(out sfranchiseSelector))
			{
				return;
			}
			CFranchiseItem cfranchiseItem;
			if (!base.Require<CFranchiseItem>(sfranchiseSelector.SelectedFranchise, out cfranchiseItem))
			{
				return;
			}
			int num = 0;
			foreach (int num2 in cfranchiseItem.Cards)
			{
				ICard card;
				num = (int)(num + (base.Data.TryGet<ICard>(num2, out card, true) ? card.ExpReward : Unlock.RewardLevel.None));
			}
			base.EntityManager.DestroyEntity(sfranchiseSelector.SelectedFranchise);
			base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SEndgameStats),
				typeof(CSceneChangeData),
				typeof(CEndgameUnlock)
			});
			this._SingletonEntityQuery_SEndgameStats_0.SetSingleton<SEndgameStats>(new SEndgameStats
			{
				ExpGrant = num,
				IsExpGrant = true,
				IsFranchiseScrap = true
			});
			base.StartSceneTransition(SceneType.Postgame);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003C8C File Offset: 0x00001E8C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ScrapFranchiseAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SEndgameStats_0 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SEndgameStats>() });
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003D04 File Offset: 0x00001F04
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CFranchiseScrapper>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003D77 File Offset: 0x00001F77
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_0000005E$BurstDirectCall()
		{
			ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.Initialize();
		}

		// Token: 0x0400004F RID: 79
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000050 RID: 80
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000051 RID: 81
		private EntityQuery _SingletonEntityQuery_SEndgameStats_0;

		// Token: 0x02000021 RID: 33
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000059 RID: 89 RVA: 0x00003D85 File Offset: 0x00001F85
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration, in CFranchiseScrapper scrap)
			{
				if (!duration.Active)
				{
					return;
				}
				if (duration.Remaining <= 0f)
				{
					this.should_scrap = true;
					duration.Remaining = duration.Total;
				}
			}

			// Token: 0x0600005A RID: 90 RVA: 0x00003DB0 File Offset: 0x00001FB0
			public void ReadFromDisplayClass(ref ScrapFranchiseAfterDuration.<>c__DisplayClass4_0 displayClass)
			{
				this.should_scrap = displayClass.should_scrap;
			}

			// Token: 0x0600005B RID: 91 RVA: 0x00003DBE File Offset: 0x00001FBE
			public void WriteToDisplayClass(ref ScrapFranchiseAfterDuration.<>c__DisplayClass4_0 displayClass)
			{
				displayClass.should_scrap = this.should_scrap;
			}

			// Token: 0x0600005C RID: 92 RVA: 0x00003DCC File Offset: 0x00001FCC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600005D RID: 93 RVA: 0x00003E10 File Offset: 0x00002010
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CTakesDuration ptr = ref runtimes.runtime_duration.For(i);
					CFranchiseScrapper cfranchiseScrapper = runtimes.runtime_scrap.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in cfranchiseScrapper);
				}
			}

			// Token: 0x0600005E RID: 94 RVA: 0x00003E8B File Offset: 0x0000208B
			public void ScheduleTimeInitialize(ScrapFranchiseAfterDuration componentSystem, ref ScrapFranchiseAfterDuration.<>c__DisplayClass4_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600005F RID: 95 RVA: 0x00003EA3 File Offset: 0x000020A3
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000060 RID: 96 RVA: 0x00003EAC File Offset: 0x000020AC
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000053 RID: 83
			public bool should_scrap;

			// Token: 0x04000054 RID: 84
			private ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000055 RID: 85
			[NativeDisableUnsafePtrRestriction]
			private unsafe ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000056 RID: 86
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000057 RID: 87
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x02000022 RID: 34
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000061 RID: 97 RVA: 0x00003ECD File Offset: 0x000020CD
				public void ScheduleTimeInitialize(ScrapFranchiseAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_scrap.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000062 RID: 98 RVA: 0x00003EF8 File Offset: 0x000020F8
				public ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_scrap = this.forParameter_scrap.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000058 RID: 88
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000059 RID: 89
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0400005A RID: 90
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CFranchiseScrapper> forParameter_scrap;

				// Token: 0x02000023 RID: 35
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x0400005B RID: 91
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400005C RID: 92
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x0400005D RID: 93
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData_Tag<CFranchiseScrapper>.Runtime runtime_scrap;
				}
			}

			// Token: 0x02000024 RID: 36
			// (Invoke) Token: 0x06000064 RID: 100
			public unsafe delegate void RunWithoutJobSystem_0000005E$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x02000025 RID: 37
			internal static class RunWithoutJobSystem_0000005E$BurstDirectCall
			{
				// Token: 0x06000067 RID: 103 RVA: 0x00003F52 File Offset: 0x00002152
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.Pointer == 0)
					{
						ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.DeferredCompilation, methodof(ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.Pointer;
				}

				// Token: 0x06000068 RID: 104 RVA: 0x00003F80 File Offset: 0x00002180
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000069 RID: 105 RVA: 0x00003F98 File Offset: 0x00002198
				public unsafe static void Constructor()
				{
					ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x0600006A RID: 106 RVA: 0x00002B13 File Offset: 0x00000D13
				public static void Initialize()
				{
				}

				// Token: 0x0600006B RID: 107 RVA: 0x00003FA9 File Offset: 0x000021A9
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000005E$BurstDirectCall()
				{
					ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.Constructor();
				}

				// Token: 0x0600006C RID: 108 RVA: 0x00003FB0 File Offset: 0x000021B0
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_0000005E$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					ScrapFranchiseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x0400005E RID: 94
				private static IntPtr Pointer;

				// Token: 0x0400005F RID: 95
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
