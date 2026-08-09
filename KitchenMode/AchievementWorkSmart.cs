using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000037 RID: 55
	public class AchievementWorkSmart : AchievementRequiresEndDay<AchievementWorkSmart.SState>
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003A6E File Offset: 0x00001C6E
		protected override string Identifier
		{
			get
			{
				return "WORK_SMART";
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00003A78 File Offset: 0x00001C78
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CPosition)
			}).None(new ComponentType[] { typeof(AchievementWorkSmart.CTracker) }) });
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003B02 File Offset: 0x00001D02
		protected override bool IsSatisfied(AchievementWorkSmart.SState data)
		{
			return data.IsSatisfied;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003B0A File Offset: 0x00001D0A
		protected override void Reset(ref AchievementWorkSmart.SState data)
		{
			data.NeedsAssignment = true;
			data.IsSatisfied = false;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003B1C File Offset: 0x00001D1C
		protected override void Check(ref AchievementWorkSmart.SState data)
		{
			AchievementWorkSmart.<>c__DisplayClass9_0 CS$<>8__locals1 = default(AchievementWorkSmart.<>c__DisplayClass9_0);
			base.EntityManager.AddComponent<AchievementWorkSmart.CTracker>(this.Players);
			CS$<>8__locals1.needs_assign = data.NeedsAssignment;
			CS$<>8__locals1.is_invalid = false;
			if (CS$<>8__locals1.needs_assign)
			{
				data.IsSatisfied = true;
			}
			ForEachLambdaJobDescription entities = base.Entities;
			AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0 <>c__DisplayClass_Check_LambdaJob = default(AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0);
			<>c__DisplayClass_Check_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>Check_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>Check_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0>(ref <>c__DisplayClass_Check_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>Check_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_Check_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			data.NeedsAssignment = false;
			if (CS$<>8__locals1.is_invalid)
			{
				data.IsSatisfied = false;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003C40 File Offset: 0x00001E40
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>Check_LambdaJob0_entityQuery = AchievementWorkSmart.<>GetEntityQuery_ForCheck_LambdaJob0_From(this);
			AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0.RunWithoutJobSystem);
			this.<>Check_LambdaJob0_profilerMarker = new ProfilerMarker("Check_LambdaJob0");
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003C78 File Offset: 0x00001E78
		public static EntityQuery <>GetEntityQuery_ForCheck_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<AchievementWorkSmart.CTracker>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400006F RID: 111
		public const float MaxDist = 1f;

		// Token: 0x04000070 RID: 112
		private EntityQuery Players;

		// Token: 0x04000071 RID: 113
		private EntityQuery <>Check_LambdaJob0_entityQuery;

		// Token: 0x04000072 RID: 114
		private ProfilerMarker <>Check_LambdaJob0_profilerMarker;

		// Token: 0x02000038 RID: 56
		public struct SState : IComponentData
		{
			// Token: 0x04000073 RID: 115
			public bool IsSatisfied;

			// Token: 0x04000074 RID: 116
			public bool NeedsAssignment;
		}

		// Token: 0x02000039 RID: 57
		public struct CTracker : IComponentData
		{
			// Token: 0x04000075 RID: 117
			public Vector3 Start;
		}

		// Token: 0x0200003B RID: 59
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_Check_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000A2 RID: 162 RVA: 0x00003D00 File Offset: 0x00001F00
			internal void OriginalLambdaBody(Entity e, ref AchievementWorkSmart.CTracker tracker, in CPosition pos)
			{
				if (this.needs_assign)
				{
					tracker.Start = pos.Position;
					return;
				}
				if (this.is_invalid)
				{
					return;
				}
				if ((tracker.Start - pos.Position).Chebyshev() > 1f)
				{
					this.is_invalid = true;
				}
			}

			// Token: 0x060000A3 RID: 163 RVA: 0x00003D4F File Offset: 0x00001F4F
			public void ReadFromDisplayClass(ref AchievementWorkSmart.<>c__DisplayClass9_0 displayClass)
			{
				this.needs_assign = displayClass.needs_assign;
				this.is_invalid = displayClass.is_invalid;
			}

			// Token: 0x060000A4 RID: 164 RVA: 0x00003D69 File Offset: 0x00001F69
			public void WriteToDisplayClass(ref AchievementWorkSmart.<>c__DisplayClass9_0 displayClass)
			{
				displayClass.needs_assign = this.needs_assign;
				displayClass.is_invalid = this.is_invalid;
			}

			// Token: 0x060000A5 RID: 165 RVA: 0x00003D84 File Offset: 0x00001F84
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000A6 RID: 166 RVA: 0x00003DC8 File Offset: 0x00001FC8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_tracker.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x060000A7 RID: 167 RVA: 0x00003E3B File Offset: 0x0000203B
			public void ScheduleTimeInitialize(AchievementWorkSmart componentSystem, ref AchievementWorkSmart.<>c__DisplayClass9_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060000A8 RID: 168 RVA: 0x00003E54 File Offset: 0x00002054
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000078 RID: 120
			public bool needs_assign;

			// Token: 0x04000079 RID: 121
			public bool is_invalid;

			// Token: 0x0400007A RID: 122
			private AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400007B RID: 123
			[NativeDisableUnsafePtrRestriction]
			private unsafe AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400007C RID: 124
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200003C RID: 60
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000A9 RID: 169 RVA: 0x00003E75 File Offset: 0x00002075
				public void ScheduleTimeInitialize(AchievementWorkSmart componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_tracker.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000AA RID: 170 RVA: 0x00003EA0 File Offset: 0x000020A0
				public AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AchievementWorkSmart.<>c__DisplayClass_Check_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_tracker = this.forParameter_tracker.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400007D RID: 125
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400007E RID: 126
				private LambdaParameterValueProvider_IComponentData<AchievementWorkSmart.CTracker> forParameter_tracker;

				// Token: 0x0400007F RID: 127
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0200003D RID: 61
				public struct Runtimes
				{
					// Token: 0x04000080 RID: 128
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000081 RID: 129
					public LambdaParameterValueProvider_IComponentData<AchievementWorkSmart.CTracker>.Runtime runtime_tracker;

					// Token: 0x04000082 RID: 130
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
