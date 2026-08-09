using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000003 RID: 3
	public class AchievementAntisocial : AchievementRequiresEndDay<AchievementAntisocial.SState>
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		protected override string Identifier
		{
			get
			{
				return "ANTISOCIAL";
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002057 File Offset: 0x00000257
		protected override bool IsSatisfied(AchievementAntisocial.SState data)
		{
			return !data.HasInvalidated && data.HasBegun;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002069 File Offset: 0x00000269
		protected override void Reset(ref AchievementAntisocial.SState data)
		{
			data = default(AchievementAntisocial.SState);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002072 File Offset: 0x00000272
		protected override void Initialise()
		{
			base.Initialise();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000207C File Offset: 0x0000027C
		protected override void Check(ref AchievementAntisocial.SState data)
		{
			AchievementAntisocial.<>c__DisplayClass10_0 CS$<>8__locals1 = default(AchievementAntisocial.<>c__DisplayClass10_0);
			if (base.Has<SIsDayTime>())
			{
				data.HasBegun = true;
			}
			if (base.Has<SGameOver>())
			{
				data.HasInvalidated = true;
				return;
			}
			CS$<>8__locals1.is_invalidated = false;
			ForEachLambdaJobDescription entities = base.Entities;
			AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0 <>c__DisplayClass_Check_LambdaJob = default(AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0);
			<>c__DisplayClass_Check_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Check_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>Check_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0>(ref <>c__DisplayClass_Check_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>Check_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Check_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			base.EntityManager.DestroyEntity(this.EventQuery);
			if (CS$<>8__locals1.is_invalidated)
			{
				data.HasInvalidated = true;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021A0 File Offset: 0x000003A0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Check_LambdaJob0_entityQuery = AchievementAntisocial.<>GetEntityQuery_ForCheck_LambdaJob0_From(this);
			this.EventQuery = this.<>Check_LambdaJob0_entityQuery;
			AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0.RunWithoutJobSystem);
			this.<>Check_LambdaJob0_profilerMarker = new ProfilerMarker("Check_LambdaJob0");
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000021EC File Offset: 0x000003EC
		public static EntityQuery <>GetEntityQuery_ForCheck_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<AchievementAntisocial.CAntisocialTracker>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000001 RID: 1
		private EntityQuery UntrackedItems;

		// Token: 0x04000002 RID: 2
		private EntityQuery EventQuery;

		// Token: 0x04000003 RID: 3
		private EntityQuery <>Check_LambdaJob0_entityQuery;

		// Token: 0x04000004 RID: 4
		private ProfilerMarker <>Check_LambdaJob0_profilerMarker;

		// Token: 0x02000004 RID: 4
		public struct SState : IComponentData
		{
			// Token: 0x04000005 RID: 5
			public bool HasInvalidated;

			// Token: 0x04000006 RID: 6
			public bool HasBegun;
		}

		// Token: 0x02000005 RID: 5
		public struct CAntisocialReceivedItem : IComponentData
		{
		}

		// Token: 0x02000006 RID: 6
		public struct CAntisocialTracker : IComponentData
		{
			// Token: 0x04000007 RID: 7
			public Entity StartHolder;

			// Token: 0x04000008 RID: 8
			public bool HasLeft;
		}

		// Token: 0x02000008 RID: 8
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_Check_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600000D RID: 13 RVA: 0x00002258 File Offset: 0x00000458
			internal void OriginalLambdaBody(Entity e, in AchievementAntisocial.CAntisocialTracker track)
			{
				if (this.is_invalidated)
				{
					return;
				}
				if (!track.HasLeft)
				{
					this.is_invalidated = true;
				}
			}

			// Token: 0x0600000E RID: 14 RVA: 0x00002272 File Offset: 0x00000472
			public void ReadFromDisplayClass(ref AchievementAntisocial.<>c__DisplayClass10_0 displayClass)
			{
				this.is_invalidated = displayClass.is_invalidated;
			}

			// Token: 0x0600000F RID: 15 RVA: 0x00002280 File Offset: 0x00000480
			public void WriteToDisplayClass(ref AchievementAntisocial.<>c__DisplayClass10_0 displayClass)
			{
				displayClass.is_invalidated = this.is_invalidated;
			}

			// Token: 0x06000010 RID: 16 RVA: 0x00002290 File Offset: 0x00000490
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000011 RID: 17 RVA: 0x000022D4 File Offset: 0x000004D4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_track.For(i));
				}
			}

			// Token: 0x06000012 RID: 18 RVA: 0x00002338 File Offset: 0x00000538
			public void ScheduleTimeInitialize(AchievementAntisocial componentSystem, ref AchievementAntisocial.<>c__DisplayClass10_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000013 RID: 19 RVA: 0x00002350 File Offset: 0x00000550
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400000A RID: 10
			public bool is_invalidated;

			// Token: 0x0400000B RID: 11
			private AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400000C RID: 12
			[NativeDisableUnsafePtrRestriction]
			private unsafe AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400000D RID: 13
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000009 RID: 9
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000014 RID: 20 RVA: 0x00002371 File Offset: 0x00000571
				public void ScheduleTimeInitialize(AchievementAntisocial componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_track.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000015 RID: 21 RVA: 0x00002390 File Offset: 0x00000590
				public AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AchievementAntisocial.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_track = this.forParameter_track.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400000E RID: 14
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400000F RID: 15
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<AchievementAntisocial.CAntisocialTracker> forParameter_track;

				// Token: 0x0200000A RID: 10
				public struct Runtimes
				{
					// Token: 0x04000010 RID: 16
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000011 RID: 17
					public LambdaParameterValueProvider_IComponentData<AchievementAntisocial.CAntisocialTracker>.Runtime runtime_track;
				}
			}
		}
	}
}
