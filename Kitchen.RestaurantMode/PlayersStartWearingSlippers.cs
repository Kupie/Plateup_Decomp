using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000250 RID: 592
	public class PlayersStartWearingSlippers : StartOfDaySystem
	{
		// Token: 0x0600071D RID: 1821 RVA: 0x000232B0 File Offset: 0x000214B0
		protected override void OnUpdate()
		{
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickAllPlayersWearSlippers))
			{
				return;
			}
			ForEachLambdaJobDescription entities = base.Entities;
			PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00023344 File Offset: 0x00021544
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PlayersStartWearingSlippers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0002337C File Offset: 0x0002157C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CPlayerCosmetics>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040005B2 RID: 1458
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040005B3 RID: 1459
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000252 RID: 594
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000724 RID: 1828 RVA: 0x000233EB File Offset: 0x000215EB
			internal void OriginalLambdaBody(Entity e, ref CPlayerCosmetics cosmetics)
			{
				cosmetics.Shoe = PlayerShoe.Slippers;
			}

			// Token: 0x06000725 RID: 1829 RVA: 0x000233F4 File Offset: 0x000215F4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000726 RID: 1830 RVA: 0x00023438 File Offset: 0x00021638
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_cosmetics.For(i));
				}
			}

			// Token: 0x06000727 RID: 1831 RVA: 0x0002349C File Offset: 0x0002169C
			public void ScheduleTimeInitialize(PlayersStartWearingSlippers componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000728 RID: 1832 RVA: 0x000234B0 File Offset: 0x000216B0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040005B6 RID: 1462
			private PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040005B7 RID: 1463
			[NativeDisableUnsafePtrRestriction]
			private unsafe PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040005B8 RID: 1464
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000253 RID: 595
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000729 RID: 1833 RVA: 0x000234D1 File Offset: 0x000216D1
				public void ScheduleTimeInitialize(PlayersStartWearingSlippers componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_cosmetics.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600072A RID: 1834 RVA: 0x000234F0 File Offset: 0x000216F0
				public PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PlayersStartWearingSlippers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cosmetics = this.forParameter_cosmetics.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040005B9 RID: 1465
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040005BA RID: 1466
				private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_cosmetics;

				// Token: 0x02000254 RID: 596
				public struct Runtimes
				{
					// Token: 0x040005BB RID: 1467
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040005BC RID: 1468
					public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.Runtime runtime_cosmetics;
				}
			}
		}
	}
}
