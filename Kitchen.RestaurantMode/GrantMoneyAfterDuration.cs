using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000154 RID: 340
	public class GrantMoneyAfterDuration : GameSystemBase
	{
		// Token: 0x0600046A RID: 1130 RVA: 0x0001444C File Offset: 0x0001264C
		protected override void OnUpdate()
		{
			GrantMoneyAfterDuration.<>c__DisplayClass0_0 CS$<>8__locals1 = default(GrantMoneyAfterDuration.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.profit = 0f;
			ForEachLambdaJobDescription entities = base.Entities;
			GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.profit > 0f)
			{
				this._SingletonEntityQuery_SMoney_39.SetSingleton<SMoney>(this._SingletonEntityQuery_SMoney_38.GetSingleton<SMoney>().Amount + CS$<>8__locals1.profit.ProbabilisticRound());
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00014560 File Offset: 0x00012760
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GrantMoneyAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SMoney_38 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			this._SingletonEntityQuery_SMoney_39 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SMoney>() });
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000145EC File Offset: 0x000127EC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CGrantMoneyAfterDuration>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPreventUse>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000321 RID: 801
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000322 RID: 802
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000323 RID: 803
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoney_38;

		// Token: 0x04000324 RID: 804
		private EntityQuery _SingletonEntityQuery_SMoney_39;

		// Token: 0x02000156 RID: 342
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000470 RID: 1136 RVA: 0x000146A8 File Offset: 0x000128A8
			internal void OriginalLambdaBody(Entity desk, in CTakesDuration duration, in CPosition pos, in CGrantMoneyAfterDuration reward)
			{
				if (!duration.Active || duration.Remaining > 0f)
				{
					return;
				}
				if (reward.Amount >= 0)
				{
					this.profit += (float)reward.Amount;
					Entity entity = this.ecb.CreateEntity();
					this.ecb.AddComponent<CMoneyPopup>(entity, new CMoneyPopup
					{
						Change = reward.Amount
					});
					this.ecb.AddComponent<CPosition>(entity, new CPosition(pos));
					this.ecb.AddComponent<CLifetime>(entity, new CLifetime(1f));
					this.ecb.AddComponent<CRequiresView>(entity, new CRequiresView
					{
						Type = ViewType.MoneyPopup
					});
				}
			}

			// Token: 0x06000471 RID: 1137 RVA: 0x0001476C File Offset: 0x0001296C
			public void ReadFromDisplayClass(ref GrantMoneyAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this.profit = displayClass.profit;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000472 RID: 1138 RVA: 0x00014786 File Offset: 0x00012986
			public void WriteToDisplayClass(ref GrantMoneyAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.profit = this.profit;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000473 RID: 1139 RVA: 0x000147A0 File Offset: 0x000129A0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000474 RID: 1140 RVA: 0x000147E4 File Offset: 0x000129E4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_desk.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_reward.For(i));
				}
			}

			// Token: 0x06000475 RID: 1141 RVA: 0x00014866 File Offset: 0x00012A66
			public void ScheduleTimeInitialize(GrantMoneyAfterDuration componentSystem, ref GrantMoneyAfterDuration.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000476 RID: 1142 RVA: 0x00014880 File Offset: 0x00012A80
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000327 RID: 807
			public float profit;

			// Token: 0x04000328 RID: 808
			public EntityCommandBuffer ecb;

			// Token: 0x04000329 RID: 809
			private GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400032A RID: 810
			[NativeDisableUnsafePtrRestriction]
			private unsafe GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400032B RID: 811
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000157 RID: 343
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000477 RID: 1143 RVA: 0x000148A1 File Offset: 0x00012AA1
				public void ScheduleTimeInitialize(GrantMoneyAfterDuration componentSystem)
				{
					this.forParameter_desk.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_reward.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000478 RID: 1144 RVA: 0x000148D8 File Offset: 0x00012AD8
				public GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GrantMoneyAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_desk = this.forParameter_desk.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_reward = this.forParameter_reward.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400032C RID: 812
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_desk;

				// Token: 0x0400032D RID: 813
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0400032E RID: 814
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0400032F RID: 815
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CGrantMoneyAfterDuration> forParameter_reward;

				// Token: 0x02000158 RID: 344
				public struct Runtimes
				{
					// Token: 0x04000330 RID: 816
					public LambdaParameterValueProvider_Entity.Runtime runtime_desk;

					// Token: 0x04000331 RID: 817
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000332 RID: 818
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000333 RID: 819
					public LambdaParameterValueProvider_IComponentData<CGrantMoneyAfterDuration>.Runtime runtime_reward;
				}
			}
		}
	}
}
