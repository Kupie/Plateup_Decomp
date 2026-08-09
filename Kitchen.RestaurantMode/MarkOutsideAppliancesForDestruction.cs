using System;
using Kitchen.Layouts;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000079 RID: 121
	public class MarkOutsideAppliancesForDestruction : NightSystem
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00008BC0 File Offset: 0x00006DC0
		protected override void OnUpdate()
		{
			MarkOutsideAppliancesForDestruction.<>c__DisplayClass0_0 CS$<>8__locals1 = default(MarkOutsideAppliancesForDestruction.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00008CA0 File Offset: 0x00006EA0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MarkOutsideAppliancesForDestruction.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00008CD8 File Offset: 0x00006ED8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAppliance>(),
				ComponentType.ReadOnly<CPosition>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<COutsideOnly>(),
				ComponentType.ReadWrite<CImmovable>(),
				ComponentType.ReadWrite<CUnsellableAppliance>(),
				ComponentType.ReadWrite<CHeldAppliance>(),
				ComponentType.ReadWrite<CForSale>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400011D RID: 285
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400011E RID: 286
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200007B RID: 123
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000191 RID: 401 RVA: 0x00008DC4 File Offset: 0x00006FC4
			internal void OriginalLambdaBody(Entity e, in CAppliance appliance, in CPosition pos)
			{
				if (LayoutHelpers.IsOutsidePlayable(this.<>4__this.TileManager.GetTile(pos).Type))
				{
					this.ecb.AddComponent<CDestroyApplianceAtDay>(e);
					return;
				}
				this.ecb.RemoveComponent<CDestroyApplianceAtDay>(e);
			}

			// Token: 0x06000192 RID: 402 RVA: 0x00008E11 File Offset: 0x00007011
			public void ReadFromDisplayClass(ref MarkOutsideAppliancesForDestruction.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000193 RID: 403 RVA: 0x00008E2B File Offset: 0x0000702B
			public void WriteToDisplayClass(ref MarkOutsideAppliancesForDestruction.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000194 RID: 404 RVA: 0x00008E48 File Offset: 0x00007048
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000195 RID: 405 RVA: 0x00008E8C File Offset: 0x0000708C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_appliance.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000196 RID: 406 RVA: 0x00008EFF File Offset: 0x000070FF
			public void ScheduleTimeInitialize(MarkOutsideAppliancesForDestruction componentSystem, ref MarkOutsideAppliancesForDestruction.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000197 RID: 407 RVA: 0x00008F18 File Offset: 0x00007118
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000121 RID: 289
			public MarkOutsideAppliancesForDestruction <>4__this;

			// Token: 0x04000122 RID: 290
			public EntityCommandBuffer ecb;

			// Token: 0x04000123 RID: 291
			private MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000124 RID: 292
			[NativeDisableUnsafePtrRestriction]
			private unsafe MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000125 RID: 293
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200007C RID: 124
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000198 RID: 408 RVA: 0x00008F39 File Offset: 0x00007139
				public void ScheduleTimeInitialize(MarkOutsideAppliancesForDestruction componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000199 RID: 409 RVA: 0x00008F64 File Offset: 0x00007164
				public MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MarkOutsideAppliancesForDestruction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000126 RID: 294
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000127 RID: 295
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

				// Token: 0x04000128 RID: 296
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0200007D RID: 125
				public struct Runtimes
				{
					// Token: 0x04000129 RID: 297
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400012A RID: 298
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;

					// Token: 0x0400012B RID: 299
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
