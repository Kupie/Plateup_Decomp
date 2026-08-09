using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200023C RID: 572
	public class DetermineDeskUpdates : GameSystemBase
	{
		// Token: 0x06000613 RID: 1555 RVA: 0x00019878 File Offset: 0x00017A78
		protected override void OnUpdate()
		{
			DetermineDeskUpdates.<>c__DisplayClass0_0 CS$<>8__locals1 = default(DetermineDeskUpdates.<>c__DisplayClass0_0);
			CS$<>8__locals1.time = base.GetOrDefault<STime>().TimeOfDayUnbounded;
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00019924 File Offset: 0x00017B24
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineDeskUpdates.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0001995C File Offset: 0x00017B5C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CApplianceDeskIterate>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000550 RID: 1360
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000551 RID: 1361
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200023E RID: 574
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000619 RID: 1561 RVA: 0x000199BF File Offset: 0x00017BBF
			internal void OriginalLambdaBody(Entity e, ref CApplianceDeskIterate desk)
			{
				if (desk.IsLocked)
				{
					return;
				}
				if (desk.NextUpdateTime < this.time)
				{
					desk.RequestUpdate = true;
				}
			}

			// Token: 0x0600061A RID: 1562 RVA: 0x000199DF File Offset: 0x00017BDF
			public void ReadFromDisplayClass(ref DetermineDeskUpdates.<>c__DisplayClass0_0 displayClass)
			{
				this.time = displayClass.time;
			}

			// Token: 0x0600061B RID: 1563 RVA: 0x000199ED File Offset: 0x00017BED
			public void WriteToDisplayClass(ref DetermineDeskUpdates.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.time = this.time;
			}

			// Token: 0x0600061C RID: 1564 RVA: 0x000199FC File Offset: 0x00017BFC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600061D RID: 1565 RVA: 0x00019A40 File Offset: 0x00017C40
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_desk.For(i));
				}
			}

			// Token: 0x0600061E RID: 1566 RVA: 0x00019AA4 File Offset: 0x00017CA4
			public void ScheduleTimeInitialize(DetermineDeskUpdates componentSystem, ref DetermineDeskUpdates.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600061F RID: 1567 RVA: 0x00019ABC File Offset: 0x00017CBC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000553 RID: 1363
			public float time;

			// Token: 0x04000554 RID: 1364
			private DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000555 RID: 1365
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000556 RID: 1366
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200023F RID: 575
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000620 RID: 1568 RVA: 0x00019ADD File Offset: 0x00017CDD
				public void ScheduleTimeInitialize(DetermineDeskUpdates componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_desk.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000621 RID: 1569 RVA: 0x00019AFC File Offset: 0x00017CFC
				public DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineDeskUpdates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_desk = this.forParameter_desk.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000557 RID: 1367
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000558 RID: 1368
				private LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate> forParameter_desk;

				// Token: 0x02000240 RID: 576
				public struct Runtimes
				{
					// Token: 0x04000559 RID: 1369
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400055A RID: 1370
					public LambdaParameterValueProvider_IComponentData<CApplianceDeskIterate>.Runtime runtime_desk;
				}
			}
		}
	}
}
