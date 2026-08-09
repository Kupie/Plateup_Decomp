using System;
using Kitchen.Layouts;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000082 RID: 130
	public class SummonPetsForFood : GameSystemBase
	{
		// Token: 0x0600017E RID: 382 RVA: 0x00009720 File Offset: 0x00007920
		protected override void Initialise()
		{
			base.Initialise();
			this.WaitingPets = base.GetEntityQuery(new ComponentType[] { typeof(CGroupWait) });
			base.RequireForUpdate(this.WaitingPets);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000975C File Offset: 0x0000795C
		protected override void OnUpdate()
		{
			SummonPetsForFood.<>c__DisplayClass2_0 CS$<>8__locals1 = default(SummonPetsForFood.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.perform_summon = false;
			ForEachLambdaJobDescription entities = base.Entities;
			SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.perform_summon)
			{
				if (!base.HasSingleton<SPetsHaveBeenSummoned>())
				{
					if (!base.HasSingleton<SPerformTableUpdate>())
					{
						base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPerformTableUpdate) });
					}
					base.EntityManager.AddComponent<CGroupArrive>(this.WaitingPets);
					base.EntityManager.RemoveComponent<CGroupWait>(this.WaitingPets);
					base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPetsHaveBeenSummoned) });
					return;
				}
			}
			else if (base.HasSingleton<SPetsHaveBeenSummoned>())
			{
				base.EntityManager.DestroyEntity(this._SingletonEntityQuery_SPetsHaveBeenSummoned_3.GetSingletonEntity());
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000992C File Offset: 0x00007B2C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SummonPetsForFood.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SPetsHaveBeenSummoned_3 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPetsHaveBeenSummoned>() });
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00009994 File Offset: 0x00007B94
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlayer>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000147 RID: 327
		private EntityQuery WaitingPets;

		// Token: 0x04000148 RID: 328
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000149 RID: 329
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0400014A RID: 330
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPetsHaveBeenSummoned_3;

		// Token: 0x02000084 RID: 132
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000185 RID: 389 RVA: 0x00009A07 File Offset: 0x00007C07
			internal void OriginalLambdaBody(Entity player, in CPosition pos)
			{
				if (this.<>4__this.TileManager.GetTile(pos).Type == RoomType.Kitchen)
				{
					this.perform_summon = true;
				}
			}

			// Token: 0x06000186 RID: 390 RVA: 0x00009A33 File Offset: 0x00007C33
			public void ReadFromDisplayClass(ref SummonPetsForFood.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.perform_summon = displayClass.perform_summon;
			}

			// Token: 0x06000187 RID: 391 RVA: 0x00009A4D File Offset: 0x00007C4D
			public void WriteToDisplayClass(ref SummonPetsForFood.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.perform_summon = this.perform_summon;
			}

			// Token: 0x06000188 RID: 392 RVA: 0x00009A68 File Offset: 0x00007C68
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000189 RID: 393 RVA: 0x00009AAC File Offset: 0x00007CAC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_player.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x0600018A RID: 394 RVA: 0x00009B10 File Offset: 0x00007D10
			public void ScheduleTimeInitialize(SummonPetsForFood componentSystem, ref SummonPetsForFood.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600018B RID: 395 RVA: 0x00009B28 File Offset: 0x00007D28
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400014D RID: 333
			public SummonPetsForFood <>4__this;

			// Token: 0x0400014E RID: 334
			public bool perform_summon;

			// Token: 0x0400014F RID: 335
			private SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000150 RID: 336
			[NativeDisableUnsafePtrRestriction]
			private unsafe SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000151 RID: 337
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000085 RID: 133
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600018C RID: 396 RVA: 0x00009B49 File Offset: 0x00007D49
				public void ScheduleTimeInitialize(SummonPetsForFood componentSystem)
				{
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600018D RID: 397 RVA: 0x00009B68 File Offset: 0x00007D68
				public SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SummonPetsForFood.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000152 RID: 338
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_player;

				// Token: 0x04000153 RID: 339
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000086 RID: 134
				public struct Runtimes
				{
					// Token: 0x04000154 RID: 340
					public LambdaParameterValueProvider_Entity.Runtime runtime_player;

					// Token: 0x04000155 RID: 341
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
