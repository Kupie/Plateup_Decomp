using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000F8 RID: 248
	public class SpawnFlowerPots : StartOfDaySystem
	{
		// Token: 0x0600034F RID: 847 RVA: 0x0000E770 File Offset: 0x0000C970
		protected override void OnUpdate()
		{
			SpawnFlowerPots.<>c__DisplayClass0_0 CS$<>8__locals1 = default(SpawnFlowerPots.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000E828 File Offset: 0x0000CA28
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SpawnFlowerPots.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000E860 File Offset: 0x0000CA60
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CFlowerProvider>(),
				ComponentType.ReadOnly<CItemHolder>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000239 RID: 569
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400023A RID: 570
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000FA RID: 250
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000355 RID: 853 RVA: 0x0000E8E8 File Offset: 0x0000CAE8
			internal void OriginalLambdaBody(Entity e, in CFlowerProvider spawn, in CItemHolder holder)
			{
				GardenProfile gardenProfile;
				if (!this.<>4__this.Data.TryGet<GardenProfile>(spawn.GardenProfile, out gardenProfile, true))
				{
					return;
				}
				if (gardenProfile.Spawns.Count == 0)
				{
					return;
				}
				if (holder.HeldItem != default(Entity))
				{
					return;
				}
				Entity entity = this.ecb.CreateEntity();
				this.ecb.AddComponent<CCreateItem>(entity, new CCreateItem
				{
					ID = gardenProfile.GetSpawn(),
					Holder = e
				});
			}

			// Token: 0x06000356 RID: 854 RVA: 0x0000E96C File Offset: 0x0000CB6C
			public void ReadFromDisplayClass(ref SpawnFlowerPots.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000357 RID: 855 RVA: 0x0000E986 File Offset: 0x0000CB86
			public void WriteToDisplayClass(ref SpawnFlowerPots.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000358 RID: 856 RVA: 0x0000E9A0 File Offset: 0x0000CBA0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000359 RID: 857 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_spawn.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x0600035A RID: 858 RVA: 0x0000EA57 File Offset: 0x0000CC57
			public void ScheduleTimeInitialize(SpawnFlowerPots componentSystem, ref SpawnFlowerPots.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600035B RID: 859 RVA: 0x0000EA70 File Offset: 0x0000CC70
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400023D RID: 573
			public SpawnFlowerPots <>4__this;

			// Token: 0x0400023E RID: 574
			public EntityCommandBuffer ecb;

			// Token: 0x0400023F RID: 575
			private SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000240 RID: 576
			[NativeDisableUnsafePtrRestriction]
			private unsafe SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000241 RID: 577
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000FB RID: 251
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600035C RID: 860 RVA: 0x0000EA91 File Offset: 0x0000CC91
				public void ScheduleTimeInitialize(SpawnFlowerPots componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_spawn.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600035D RID: 861 RVA: 0x0000EABC File Offset: 0x0000CCBC
				public SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SpawnFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_spawn = this.forParameter_spawn.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000242 RID: 578
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000243 RID: 579
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CFlowerProvider> forParameter_spawn;

				// Token: 0x04000244 RID: 580
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x020000FC RID: 252
				public struct Runtimes
				{
					// Token: 0x04000245 RID: 581
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000246 RID: 582
					public LambdaParameterValueProvider_IComponentData<CFlowerProvider>.Runtime runtime_spawn;

					// Token: 0x04000247 RID: 583
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;
				}
			}
		}
	}
}
