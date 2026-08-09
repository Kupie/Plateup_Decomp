using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200008C RID: 140
	public class ResetConveyorsAtNight : NightSystem
	{
		// Token: 0x060001CE RID: 462 RVA: 0x000096D8 File Offset: 0x000078D8
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00009758 File Offset: 0x00007958
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ResetConveyorsAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00009790 File Offset: 0x00007990
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CConveyPushItems>(),
				ComponentType.ReadWrite<CConveyCooldown>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400014A RID: 330
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400014B RID: 331
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200008E RID: 142
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060001D5 RID: 469 RVA: 0x0000980F File Offset: 0x00007A0F
			internal void OriginalLambdaBody(Entity player, ref CConveyPushItems push, ref CConveyCooldown cooldown)
			{
				push.Progress = 0f;
				push.State = CConveyPushItems.ConveyState.None;
				cooldown.Remaining = 0f;
			}

			// Token: 0x060001D6 RID: 470 RVA: 0x00009830 File Offset: 0x00007A30
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060001D7 RID: 471 RVA: 0x00009874 File Offset: 0x00007A74
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_player.For(i), runtimes.runtime_push.For(i), runtimes.runtime_cooldown.For(i));
				}
			}

			// Token: 0x060001D8 RID: 472 RVA: 0x000098E7 File Offset: 0x00007AE7
			public void ScheduleTimeInitialize(ResetConveyorsAtNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060001D9 RID: 473 RVA: 0x000098F8 File Offset: 0x00007AF8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400014E RID: 334
			private ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400014F RID: 335
			[NativeDisableUnsafePtrRestriction]
			private unsafe ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000150 RID: 336
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200008F RID: 143
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060001DA RID: 474 RVA: 0x00009919 File Offset: 0x00007B19
				public void ScheduleTimeInitialize(ResetConveyorsAtNight componentSystem)
				{
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_push.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_cooldown.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060001DB RID: 475 RVA: 0x00009944 File Offset: 0x00007B44
				public ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ResetConveyorsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_push = this.forParameter_push.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cooldown = this.forParameter_cooldown.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000151 RID: 337
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_player;

				// Token: 0x04000152 RID: 338
				private LambdaParameterValueProvider_IComponentData<CConveyPushItems> forParameter_push;

				// Token: 0x04000153 RID: 339
				private LambdaParameterValueProvider_IComponentData<CConveyCooldown> forParameter_cooldown;

				// Token: 0x02000090 RID: 144
				public struct Runtimes
				{
					// Token: 0x04000154 RID: 340
					public LambdaParameterValueProvider_Entity.Runtime runtime_player;

					// Token: 0x04000155 RID: 341
					public LambdaParameterValueProvider_IComponentData<CConveyPushItems>.Runtime runtime_push;

					// Token: 0x04000156 RID: 342
					public LambdaParameterValueProvider_IComponentData<CConveyCooldown>.Runtime runtime_cooldown;
				}
			}
		}
	}
}
