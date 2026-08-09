using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200022F RID: 559
	public class ApplyMoneyGrants : RestaurantSystem
	{
		// Token: 0x060006BD RID: 1725 RVA: 0x00021864 File Offset: 0x0001FA64
		protected override void OnUpdate()
		{
			ApplyMoneyGrants.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ApplyMoneyGrants.<>c__DisplayClass0_0);
			CS$<>8__locals1.grant_amount = 0;
			CS$<>8__locals1.is_night = base.Has<SIsNightTime>();
			ForEachLambdaJobDescription entities = base.Entities;
			ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.grant_amount != 0)
			{
				SMoney orCreate = base.GetOrCreate<SMoney>();
				orCreate.Amount += CS$<>8__locals1.grant_amount;
				base.Set<SMoney>(orCreate);
				using (EntityContext entityContext = new EntityContext(base.EntityManager))
				{
					MoneyTracker.AddEvent(entityContext, -167586170, CS$<>8__locals1.grant_amount);
				}
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x000219A4 File Offset: 0x0001FBA4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ApplyMoneyGrants.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000219DC File Offset: 0x0001FBDC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CMoneyGrant>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000557 RID: 1367
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000558 RID: 1368
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000231 RID: 561
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006C3 RID: 1731 RVA: 0x00021A3F File Offset: 0x0001FC3F
			internal void OriginalLambdaBody(Entity e, ref CMoneyGrant grant)
			{
				if (!this.is_night)
				{
					if (grant.ResetPerDay)
					{
						grant.Granted = false;
					}
					return;
				}
				if (grant.Granted)
				{
					return;
				}
				grant.Granted = true;
				this.grant_amount += grant.Amount;
			}

			// Token: 0x060006C4 RID: 1732 RVA: 0x00021A7C File Offset: 0x0001FC7C
			public void ReadFromDisplayClass(ref ApplyMoneyGrants.<>c__DisplayClass0_0 displayClass)
			{
				this.is_night = displayClass.is_night;
				this.grant_amount = displayClass.grant_amount;
			}

			// Token: 0x060006C5 RID: 1733 RVA: 0x00021A96 File Offset: 0x0001FC96
			public void WriteToDisplayClass(ref ApplyMoneyGrants.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.is_night = this.is_night;
				displayClass.grant_amount = this.grant_amount;
			}

			// Token: 0x060006C6 RID: 1734 RVA: 0x00021AB0 File Offset: 0x0001FCB0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006C7 RID: 1735 RVA: 0x00021AF4 File Offset: 0x0001FCF4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_grant.For(i));
				}
			}

			// Token: 0x060006C8 RID: 1736 RVA: 0x00021B58 File Offset: 0x0001FD58
			public void ScheduleTimeInitialize(ApplyMoneyGrants componentSystem, ref ApplyMoneyGrants.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006C9 RID: 1737 RVA: 0x00021B70 File Offset: 0x0001FD70
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400055B RID: 1371
			public bool is_night;

			// Token: 0x0400055C RID: 1372
			public int grant_amount;

			// Token: 0x0400055D RID: 1373
			private ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400055E RID: 1374
			[NativeDisableUnsafePtrRestriction]
			private unsafe ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400055F RID: 1375
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000232 RID: 562
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006CA RID: 1738 RVA: 0x00021B91 File Offset: 0x0001FD91
				public void ScheduleTimeInitialize(ApplyMoneyGrants componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_grant.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060006CB RID: 1739 RVA: 0x00021BB0 File Offset: 0x0001FDB0
				public ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ApplyMoneyGrants.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_grant = this.forParameter_grant.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000560 RID: 1376
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000561 RID: 1377
				private LambdaParameterValueProvider_IComponentData<CMoneyGrant> forParameter_grant;

				// Token: 0x02000233 RID: 563
				public struct Runtimes
				{
					// Token: 0x04000562 RID: 1378
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000563 RID: 1379
					public LambdaParameterValueProvider_IComponentData<CMoneyGrant>.Runtime runtime_grant;
				}
			}
		}
	}
}
