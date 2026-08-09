using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200002D RID: 45
	public class AchievementSafetyLast : AchievementManager
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000035F2 File Offset: 0x000017F2
		protected override string Identifier
		{
			get
			{
				return "SAFETY_LAST";
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000035FC File Offset: 0x000017FC
		protected override void OnUpdate()
		{
			AchievementSafetyLast.<>c__DisplayClass2_0 CS$<>8__locals1 = default(AchievementSafetyLast.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.is_achieved = false;
			ForEachLambdaJobDescription entities = base.Entities;
			AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.is_achieved)
			{
				base.Unlock(null);
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000036C4 File Offset: 0x000018C4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AchievementSafetyLast.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000036FC File Offset: 0x000018FC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlayer>(),
				ComponentType.ReadOnly<CToolUser>(),
				ComponentType.ReadOnly<CPlayerCosmetics>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400005B RID: 91
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400005C RID: 92
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200002F RID: 47
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000081 RID: 129 RVA: 0x00003794 File Offset: 0x00001994
			internal void OriginalLambdaBody(Entity e, in CToolUser app, in CPlayerCosmetics cos)
			{
				if (this.is_achieved)
				{
					return;
				}
				if (cos.Shoe != PlayerShoe.Trainers)
				{
					return;
				}
				CItem citem;
				if (!this.<>4__this.Require<CItem>(app.CurrentTool, out citem))
				{
					return;
				}
				if (citem != AssetReference.SharpKnife)
				{
					return;
				}
				this.is_achieved = true;
			}

			// Token: 0x06000082 RID: 130 RVA: 0x000037DF File Offset: 0x000019DF
			public void ReadFromDisplayClass(ref AchievementSafetyLast.<>c__DisplayClass2_0 displayClass)
			{
				this.is_achieved = displayClass.is_achieved;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x06000083 RID: 131 RVA: 0x000037F9 File Offset: 0x000019F9
			public void WriteToDisplayClass(ref AchievementSafetyLast.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.is_achieved = this.is_achieved;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x06000084 RID: 132 RVA: 0x00003814 File Offset: 0x00001A14
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000085 RID: 133 RVA: 0x00003858 File Offset: 0x00001A58
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_app.For(i), runtimes.runtime_cos.For(i));
				}
			}

			// Token: 0x06000086 RID: 134 RVA: 0x000038CB File Offset: 0x00001ACB
			public void ScheduleTimeInitialize(AchievementSafetyLast componentSystem, ref AchievementSafetyLast.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000087 RID: 135 RVA: 0x000038E4 File Offset: 0x00001AE4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400005F RID: 95
			public bool is_achieved;

			// Token: 0x04000060 RID: 96
			public AchievementSafetyLast <>4__this;

			// Token: 0x04000061 RID: 97
			private AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000062 RID: 98
			[NativeDisableUnsafePtrRestriction]
			private unsafe AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000063 RID: 99
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000030 RID: 48
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000088 RID: 136 RVA: 0x00003905 File Offset: 0x00001B05
				public void ScheduleTimeInitialize(AchievementSafetyLast componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_cos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000089 RID: 137 RVA: 0x00003930 File Offset: 0x00001B30
				public AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AchievementSafetyLast.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cos = this.forParameter_cos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000064 RID: 100
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000065 RID: 101
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CToolUser> forParameter_app;

				// Token: 0x04000066 RID: 102
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_cos;

				// Token: 0x02000031 RID: 49
				public struct Runtimes
				{
					// Token: 0x04000067 RID: 103
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000068 RID: 104
					public LambdaParameterValueProvider_IComponentData<CToolUser>.Runtime runtime_app;

					// Token: 0x04000069 RID: 105
					public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.Runtime runtime_cos;
				}
			}
		}
	}
}
