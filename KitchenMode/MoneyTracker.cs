using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020006CB RID: 1739
	public class MoneyTracker : GenericSystemBase
	{
		// Token: 0x06001384 RID: 4996 RVA: 0x00053E14 File Offset: 0x00052014
		public CMoneyTrackRecord GetRecord()
		{
			int day = base.GetOrDefault<SDay>().Day;
			return this.Records.FirstMatching((CMoneyTrackRecord e) => e.Day == day);
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00053E50 File Offset: 0x00052050
		public static Entity AddEvent(EntityContext ctx, int identifier, int amount)
		{
			Entity entity = ctx.CreateEntity();
			ctx.Set<CMoneyTrackEvent>(entity, new CMoneyTrackEvent
			{
				Identifier = identifier,
				Amount = amount
			});
			return entity;
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x00053E88 File Offset: 0x00052088
		protected override void Initialise()
		{
			base.Initialise();
			this.Records = base.GetEntityQuery(new ComponentType[] { typeof(CMoneyTrackRecord) });
			this.UpdateQuery = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CMoneyTrackEvent) }).None(new ComponentType[]
			{
				typeof(CTracked),
				typeof(CEventDependsOnGroup)
			}) });
			this.OldEvents = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CMoneyTrackEvent),
				typeof(CTracked)
			}) });
			base.RequireForUpdate(this.UpdateQuery);
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x00053F9C File Offset: 0x0005219C
		protected override void OnUpdate()
		{
			MoneyTracker.<>c__DisplayClass10_0 CS$<>8__locals1 = new MoneyTracker.<>c__DisplayClass10_0();
			CS$<>8__locals1.day = base.GetOrDefault<SDay>().Day;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			Entity entity = this.Records.FirstMatchingEntity((CMoneyTrackRecord e) => e.Day == CS$<>8__locals1.day);
			if (!base.Require<CMoneyTrackRecord>(entity, out CS$<>8__locals1.record_value))
			{
				entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CMoneyTrackRecord) });
				CS$<>8__locals1.record_value.Day = CS$<>8__locals1.day;
			}
			ForEachLambdaJobDescription entities = base.Entities;
			MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(CS$<>8__locals1);
			base.Set<CMoneyTrackRecord>(entity, CS$<>8__locals1.record_value);
			base.EntityManager.DestroyEntity(this.OldEvents);
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00054124 File Offset: 0x00052324
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MoneyTracker.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0005415C File Offset: 0x0005235C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CMoneyTrackEvent>() };
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CEventDependsOnGroup>(),
				ComponentType.ReadWrite<CTracked>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400135C RID: 4956
		public const int PlayerTracker = -1289299678;

		// Token: 0x0400135D RID: 4957
		public const int Rent = 297587718;

		// Token: 0x0400135E RID: 4958
		public const int Heat = 676910405;

		// Token: 0x0400135F RID: 4959
		public const int Grants = -167586170;

		// Token: 0x04001360 RID: 4960
		private EntityQuery Records;

		// Token: 0x04001361 RID: 4961
		private EntityQuery UpdateQuery;

		// Token: 0x04001362 RID: 4962
		private EntityQuery OldEvents;

		// Token: 0x04001363 RID: 4963
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001364 RID: 4964
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020006CE RID: 1742
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001390 RID: 5008 RVA: 0x00054212 File Offset: 0x00052412
			internal void OriginalLambdaBody(Entity e, in CMoneyTrackEvent evt)
			{
				this.ecb.AddComponent<CTracked>(e);
				this.record_value.Add(evt);
			}

			// Token: 0x06001391 RID: 5009 RVA: 0x00054231 File Offset: 0x00052431
			public void ReadFromDisplayClass(MoneyTracker.<>c__DisplayClass10_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.record_value = displayClass.record_value;
			}

			// Token: 0x06001392 RID: 5010 RVA: 0x0005424B File Offset: 0x0005244B
			public void WriteToDisplayClass(MoneyTracker.<>c__DisplayClass10_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.record_value = this.record_value;
			}

			// Token: 0x06001393 RID: 5011 RVA: 0x00054268 File Offset: 0x00052468
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06001394 RID: 5012 RVA: 0x000542AC File Offset: 0x000524AC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_evt.For(i));
				}
			}

			// Token: 0x06001395 RID: 5013 RVA: 0x00054310 File Offset: 0x00052510
			public void ScheduleTimeInitialize(MoneyTracker componentSystem, MoneyTracker.<>c__DisplayClass10_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(displayClass);
			}

			// Token: 0x06001396 RID: 5014 RVA: 0x00054328 File Offset: 0x00052528
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04001369 RID: 4969
			public EntityCommandBuffer ecb;

			// Token: 0x0400136A RID: 4970
			public CMoneyTrackRecord record_value;

			// Token: 0x0400136B RID: 4971
			private MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400136C RID: 4972
			[NativeDisableUnsafePtrRestriction]
			private unsafe MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400136D RID: 4973
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020006CF RID: 1743
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001397 RID: 5015 RVA: 0x00054349 File Offset: 0x00052549
				public void ScheduleTimeInitialize(MoneyTracker componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_evt.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06001398 RID: 5016 RVA: 0x00054368 File Offset: 0x00052568
				public MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MoneyTracker.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_evt = this.forParameter_evt.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400136E RID: 4974
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400136F RID: 4975
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CMoneyTrackEvent> forParameter_evt;

				// Token: 0x020006D0 RID: 1744
				public struct Runtimes
				{
					// Token: 0x04001370 RID: 4976
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04001371 RID: 4977
					public LambdaParameterValueProvider_IComponentData<CMoneyTrackEvent>.Runtime runtime_evt;
				}
			}
		}
	}
}
