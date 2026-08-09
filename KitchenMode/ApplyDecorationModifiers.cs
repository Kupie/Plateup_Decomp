using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000EE RID: 238
	[UpdateInGroup(typeof(ApplyEffectsGroup))]
	[UpdateAfter(typeof(ApplyTableModifiers))]
	public class ApplyDecorationModifiers : GameSystemBase
	{
		// Token: 0x060001CC RID: 460 RVA: 0x0000AE7C File Offset: 0x0000907C
		protected override void OnUpdate()
		{
			this.CurrentBonuses.Clear();
			DynamicBuffer<CDecorationScore> decorationValue = base.GetDecorationValue();
			for (int i = 0; i < decorationValue.Length; i++)
			{
				CDecorationScore cdecorationScore = decorationValue[i];
				int bonusLevel = DecorationValues.GetBonusLevel(cdecorationScore);
				for (int j = 0; j <= bonusLevel; j++)
				{
					this.CurrentBonuses.Add(DecorationValues.Bonus(cdecorationScore, j));
				}
			}
			base.SetStatus(RestaurantStatus.HasQueuePatienceBoost, this.CurrentBonuses.Contains(DecorationBonus.QueuePatienceIncrease));
			ForEachLambdaJobDescription entities = base.Entities;
			ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000B254 File Offset: 0x00009454
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ApplyDecorationModifiers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000B28C File Offset: 0x0000948C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CTableSetModifier>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040001F2 RID: 498
		private HashSet<DecorationBonus> CurrentBonuses = new HashSet<DecorationBonus>();

		// Token: 0x040001F3 RID: 499
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001F4 RID: 500
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000EF RID: 239
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060001D1 RID: 465 RVA: 0x0000B2EF File Offset: 0x000094EF
			public void OriginalLambdaBody(Entity ent, ref CTableSetModifier modifier)
			{
				this.hostInstance.<OnUpdate>b__1_0(ent, ref modifier);
			}

			// Token: 0x060001D2 RID: 466 RVA: 0x0000B304 File Offset: 0x00009504
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x0000B348 File Offset: 0x00009548
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_ent.For(i), runtimes.runtime_modifier.For(i));
				}
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x0000B3AC File Offset: 0x000095AC
			public void ScheduleTimeInitialize(ApplyDecorationModifiers componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x060001D5 RID: 469 RVA: 0x0000B3C4 File Offset: 0x000095C4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040001F5 RID: 501
			public ApplyDecorationModifiers hostInstance;

			// Token: 0x040001F6 RID: 502
			private ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040001F7 RID: 503
			[NativeDisableUnsafePtrRestriction]
			private unsafe ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040001F8 RID: 504
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000F0 RID: 240
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060001D6 RID: 470 RVA: 0x0000B3E5 File Offset: 0x000095E5
				public void ScheduleTimeInitialize(ApplyDecorationModifiers componentSystem)
				{
					this.forParameter_ent.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_modifier.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060001D7 RID: 471 RVA: 0x0000B404 File Offset: 0x00009604
				public ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ApplyDecorationModifiers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_ent = this.forParameter_ent.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_modifier = this.forParameter_modifier.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040001F9 RID: 505
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_ent;

				// Token: 0x040001FA RID: 506
				private LambdaParameterValueProvider_IComponentData<CTableSetModifier> forParameter_modifier;

				// Token: 0x020000F1 RID: 241
				public struct Runtimes
				{
					// Token: 0x040001FB RID: 507
					public LambdaParameterValueProvider_Entity.Runtime runtime_ent;

					// Token: 0x040001FC RID: 508
					public LambdaParameterValueProvider_IComponentData<CTableSetModifier>.Runtime runtime_modifier;
				}
			}
		}
	}
}
