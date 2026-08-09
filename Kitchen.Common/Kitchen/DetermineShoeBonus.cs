using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003D2 RID: 978
	public class DetermineShoeBonus : GenericSystemBase
	{
		// Token: 0x06000ADC RID: 2780 RVA: 0x0002FED0 File Offset: 0x0002E0D0
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0002FFAE File Offset: 0x0002E1AE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineShoeBonus.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0002FFE4 File Offset: 0x0002E1E4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPlayer>(),
				ComponentType.ReadWrite<CShoeEffect>(),
				ComponentType.ReadOnly<CPlayerCosmetics>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040009D8 RID: 2520
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040009D9 RID: 2521
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003D3 RID: 979
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000AE1 RID: 2785 RVA: 0x00030067 File Offset: 0x0002E267
			public void OriginalLambdaBody(Entity e, ref CPlayer player, ref CShoeEffect shoes, [In] ref CPlayerCosmetics cosmetics)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref player, ref shoes, in cosmetics);
			}

			// Token: 0x06000AE2 RID: 2786 RVA: 0x00030084 File Offset: 0x0002E284
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000AE3 RID: 2787 RVA: 0x000300C8 File Offset: 0x0002E2C8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_player.For(i), runtimes.runtime_shoes.For(i), runtimes.runtime_cosmetics.For(i));
				}
			}

			// Token: 0x06000AE4 RID: 2788 RVA: 0x0003014A File Offset: 0x0002E34A
			public void ScheduleTimeInitialize(DetermineShoeBonus componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000AE5 RID: 2789 RVA: 0x00030164 File Offset: 0x0002E364
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040009DA RID: 2522
			public DetermineShoeBonus hostInstance;

			// Token: 0x040009DB RID: 2523
			private DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040009DC RID: 2524
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040009DD RID: 2525
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003D4 RID: 980
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000AE6 RID: 2790 RVA: 0x00030185 File Offset: 0x0002E385
				public void ScheduleTimeInitialize(DetermineShoeBonus componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_shoes.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_cosmetics.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000AE7 RID: 2791 RVA: 0x000301BC File Offset: 0x0002E3BC
				public DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineShoeBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_shoes = this.forParameter_shoes.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cosmetics = this.forParameter_cosmetics.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040009DE RID: 2526
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040009DF RID: 2527
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x040009E0 RID: 2528
				private LambdaParameterValueProvider_IComponentData<CShoeEffect> forParameter_shoes;

				// Token: 0x040009E1 RID: 2529
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_cosmetics;

				// Token: 0x020003D5 RID: 981
				public struct Runtimes
				{
					// Token: 0x040009E2 RID: 2530
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040009E3 RID: 2531
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;

					// Token: 0x040009E4 RID: 2532
					public LambdaParameterValueProvider_IComponentData<CShoeEffect>.Runtime runtime_shoes;

					// Token: 0x040009E5 RID: 2533
					public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.Runtime runtime_cosmetics;
				}
			}
		}
	}
}
