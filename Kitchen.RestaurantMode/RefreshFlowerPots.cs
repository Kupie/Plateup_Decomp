using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000F3 RID: 243
	public class RefreshFlowerPots : DaySystem
	{
		// Token: 0x06000340 RID: 832 RVA: 0x0000E3B8 File Offset: 0x0000C5B8
		protected override void OnUpdate()
		{
			RefreshFlowerPots.<>c__DisplayClass0_0 CS$<>8__locals1 = default(RefreshFlowerPots.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000E470 File Offset: 0x0000C670
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = RefreshFlowerPots.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000E4A8 File Offset: 0x0000C6A8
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

		// Token: 0x0400022A RID: 554
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400022B RID: 555
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000F5 RID: 245
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000346 RID: 838 RVA: 0x0000E530 File Offset: 0x0000C730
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
				if (!this.<>4__this.Has<CRefreshesFlowerProviders>(holder.HeldItem))
				{
					return;
				}
				this.ecb.DestroyEntity(holder.HeldItem);
				Entity entity = this.ecb.CreateEntity();
				this.ecb.AddComponent<CCreateItem>(entity, new CCreateItem
				{
					ID = gardenProfile.GetSpawn(),
					Holder = e
				});
			}

			// Token: 0x06000347 RID: 839 RVA: 0x0000E5C2 File Offset: 0x0000C7C2
			public void ReadFromDisplayClass(ref RefreshFlowerPots.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000348 RID: 840 RVA: 0x0000E5DC File Offset: 0x0000C7DC
			public void WriteToDisplayClass(ref RefreshFlowerPots.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000349 RID: 841 RVA: 0x0000E5F8 File Offset: 0x0000C7F8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600034A RID: 842 RVA: 0x0000E63C File Offset: 0x0000C83C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_spawn.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x0600034B RID: 843 RVA: 0x0000E6AF File Offset: 0x0000C8AF
			public void ScheduleTimeInitialize(RefreshFlowerPots componentSystem, ref RefreshFlowerPots.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600034C RID: 844 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400022E RID: 558
			public RefreshFlowerPots <>4__this;

			// Token: 0x0400022F RID: 559
			public EntityCommandBuffer ecb;

			// Token: 0x04000230 RID: 560
			private RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000231 RID: 561
			[NativeDisableUnsafePtrRestriction]
			private unsafe RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000232 RID: 562
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000F6 RID: 246
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600034D RID: 845 RVA: 0x0000E6E9 File Offset: 0x0000C8E9
				public void ScheduleTimeInitialize(RefreshFlowerPots componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_spawn.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600034E RID: 846 RVA: 0x0000E714 File Offset: 0x0000C914
				public RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new RefreshFlowerPots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_spawn = this.forParameter_spawn.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000233 RID: 563
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000234 RID: 564
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CFlowerProvider> forParameter_spawn;

				// Token: 0x04000235 RID: 565
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

				// Token: 0x020000F7 RID: 247
				public struct Runtimes
				{
					// Token: 0x04000236 RID: 566
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000237 RID: 567
					public LambdaParameterValueProvider_IComponentData<CFlowerProvider>.Runtime runtime_spawn;

					// Token: 0x04000238 RID: 568
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;
				}
			}
		}
	}
}
