using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000208 RID: 520
	[UpdateInGroup(typeof(DurationLocks))]
	public class LockRerollsWithoutBlueprints : GameSystemBase
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x0001F2E8 File Offset: 0x0001D4E8
		protected override void Initialise()
		{
			base.Initialise();
			this.Blueprints = base.GetEntityQuery(new ComponentType[] { typeof(CApplianceBlueprint) });
			this.VisibleRerolls = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CRerollShopAfterDuration) }).None(new ComponentType[] { typeof(CHideView) }) });
			this.HiddenRerolls = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CRerollShopAfterDuration),
				typeof(CHideView)
			}) });
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001F3DC File Offset: 0x0001D5DC
		protected override void OnUpdate()
		{
			LockRerollsWithoutBlueprints.<>c__DisplayClass4_0 CS$<>8__locals1 = default(LockRerollsWithoutBlueprints.<>c__DisplayClass4_0);
			CS$<>8__locals1.has_blueprints = !this.Blueprints.IsEmpty;
			ForEachLambdaJobDescription entities = base.Entities;
			LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.has_blueprints)
			{
				base.EntityManager.RemoveComponent<CHideView>(this.HiddenRerolls);
				return;
			}
			base.EntityManager.AddComponent<CHideView>(this.VisibleRerolls);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001F4DC File Offset: 0x0001D6DC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = LockRerollsWithoutBlueprints.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001F514 File Offset: 0x0001D714
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CRerollShopAfterDuration>(),
				ComponentType.ReadWrite<CTakesDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040004C9 RID: 1225
		private EntityQuery Blueprints;

		// Token: 0x040004CA RID: 1226
		private EntityQuery VisibleRerolls;

		// Token: 0x040004CB RID: 1227
		private EntityQuery HiddenRerolls;

		// Token: 0x040004CC RID: 1228
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040004CD RID: 1229
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200020A RID: 522
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000639 RID: 1593 RVA: 0x0001F587 File Offset: 0x0001D787
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration)
			{
				duration.IsLocked = !this.has_blueprints;
			}

			// Token: 0x0600063A RID: 1594 RVA: 0x0001F598 File Offset: 0x0001D798
			public void ReadFromDisplayClass(ref LockRerollsWithoutBlueprints.<>c__DisplayClass4_0 displayClass)
			{
				this.has_blueprints = displayClass.has_blueprints;
			}

			// Token: 0x0600063B RID: 1595 RVA: 0x0001F5A6 File Offset: 0x0001D7A6
			public void WriteToDisplayClass(ref LockRerollsWithoutBlueprints.<>c__DisplayClass4_0 displayClass)
			{
				displayClass.has_blueprints = this.has_blueprints;
			}

			// Token: 0x0600063C RID: 1596 RVA: 0x0001F5B4 File Offset: 0x0001D7B4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600063D RID: 1597 RVA: 0x0001F5F8 File Offset: 0x0001D7F8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x0600063E RID: 1598 RVA: 0x0001F65C File Offset: 0x0001D85C
			public void ScheduleTimeInitialize(LockRerollsWithoutBlueprints componentSystem, ref LockRerollsWithoutBlueprints.<>c__DisplayClass4_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600063F RID: 1599 RVA: 0x0001F674 File Offset: 0x0001D874
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004CF RID: 1231
			public bool has_blueprints;

			// Token: 0x040004D0 RID: 1232
			private LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004D1 RID: 1233
			[NativeDisableUnsafePtrRestriction]
			private unsafe LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004D2 RID: 1234
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200020B RID: 523
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000640 RID: 1600 RVA: 0x0001F695 File Offset: 0x0001D895
				public void ScheduleTimeInitialize(LockRerollsWithoutBlueprints componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000641 RID: 1601 RVA: 0x0001F6B4 File Offset: 0x0001D8B4
				public LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new LockRerollsWithoutBlueprints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004D3 RID: 1235
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004D4 RID: 1236
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x0200020C RID: 524
				public struct Runtimes
				{
					// Token: 0x040004D5 RID: 1237
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004D6 RID: 1238
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}
		}
	}
}
