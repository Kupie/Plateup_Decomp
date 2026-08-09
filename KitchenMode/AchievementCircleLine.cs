using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000011 RID: 17
	public class AchievementCircleLine : AchievementManager
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002841 File Offset: 0x00000A41
		protected override string Identifier
		{
			get
			{
				return "CIRCLE_LINE";
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002848 File Offset: 0x00000A48
		protected override void Initialise()
		{
			base.Initialise();
			this.UntrackedItems = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CItem) }).None(new ComponentType[] { typeof(AchievementCircleLine.CCircleLineTrack) }) });
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000028BC File Offset: 0x00000ABC
		protected override void OnUpdate()
		{
			AchievementCircleLine.<>c__DisplayClass5_0 CS$<>8__locals1 = default(AchievementCircleLine.<>c__DisplayClass5_0);
			CS$<>8__locals1.<>4__this = this;
			base.EntityManager.AddComponent<AchievementCircleLine.CCircleLineTrack>(this.UntrackedItems);
			CS$<>8__locals1.is_achieved = false;
			ForEachLambdaJobDescription entities = base.Entities;
			AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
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

		// Token: 0x0600002E RID: 46 RVA: 0x000029A4 File Offset: 0x00000BA4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AchievementCircleLine.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000029DC File Offset: 0x00000BDC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<AchievementCircleLine.CCircleLineTrack>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000023 RID: 35
		private EntityQuery UntrackedItems;

		// Token: 0x04000024 RID: 36
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000025 RID: 37
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000012 RID: 18
		private struct CCircleLineTrack : IComponentData
		{
			// Token: 0x04000026 RID: 38
			public Entity StartHolder;

			// Token: 0x04000027 RID: 39
			public bool HasLeft;
		}

		// Token: 0x02000014 RID: 20
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000032 RID: 50 RVA: 0x00002A64 File Offset: 0x00000C64
			internal void OriginalLambdaBody(Entity e, ref AchievementCircleLine.CCircleLineTrack app, in CHeldBy holder)
			{
				if (!this.<>4__this.Has<CAppliance>(holder))
				{
					app.StartHolder = default(Entity);
					app.HasLeft = false;
					return;
				}
				if (app.StartHolder == default(Entity))
				{
					app.StartHolder = holder;
					app.HasLeft = false;
					return;
				}
				if (app.StartHolder == holder)
				{
					if (app.HasLeft)
					{
						this.is_achieved = true;
						return;
					}
				}
				else
				{
					app.HasLeft = true;
				}
			}

			// Token: 0x06000033 RID: 51 RVA: 0x00002AFB File Offset: 0x00000CFB
			public void ReadFromDisplayClass(ref AchievementCircleLine.<>c__DisplayClass5_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.is_achieved = displayClass.is_achieved;
			}

			// Token: 0x06000034 RID: 52 RVA: 0x00002B15 File Offset: 0x00000D15
			public void WriteToDisplayClass(ref AchievementCircleLine.<>c__DisplayClass5_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.is_achieved = this.is_achieved;
			}

			// Token: 0x06000035 RID: 53 RVA: 0x00002B30 File Offset: 0x00000D30
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000036 RID: 54 RVA: 0x00002B74 File Offset: 0x00000D74
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_app.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x06000037 RID: 55 RVA: 0x00002BE7 File Offset: 0x00000DE7
			public void ScheduleTimeInitialize(AchievementCircleLine componentSystem, ref AchievementCircleLine.<>c__DisplayClass5_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000038 RID: 56 RVA: 0x00002C00 File Offset: 0x00000E00
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400002A RID: 42
			public AchievementCircleLine <>4__this;

			// Token: 0x0400002B RID: 43
			public bool is_achieved;

			// Token: 0x0400002C RID: 44
			private AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400002D RID: 45
			[NativeDisableUnsafePtrRestriction]
			private unsafe AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400002E RID: 46
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000015 RID: 21
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000039 RID: 57 RVA: 0x00002C21 File Offset: 0x00000E21
				public void ScheduleTimeInitialize(AchievementCircleLine componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600003A RID: 58 RVA: 0x00002C4C File Offset: 0x00000E4C
				public AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AchievementCircleLine.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400002F RID: 47
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000030 RID: 48
				private LambdaParameterValueProvider_IComponentData<AchievementCircleLine.CCircleLineTrack> forParameter_app;

				// Token: 0x04000031 RID: 49
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

				// Token: 0x02000016 RID: 22
				public struct Runtimes
				{
					// Token: 0x04000032 RID: 50
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000033 RID: 51
					public LambdaParameterValueProvider_IComponentData<AchievementCircleLine.CCircleLineTrack>.Runtime runtime_app;

					// Token: 0x04000034 RID: 52
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_holder;
				}
			}
		}
	}
}
