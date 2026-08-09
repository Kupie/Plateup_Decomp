using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000037 RID: 55
	public class GreenhousePlantGrantAppliance : GameSystemBase
	{
		// Token: 0x06000092 RID: 146 RVA: 0x000056A0 File Offset: 0x000038A0
		protected override void OnUpdate()
		{
			GreenhousePlantGrantAppliance.<>c__DisplayClass1_0 CS$<>8__locals1 = default(GreenhousePlantGrantAppliance.<>c__DisplayClass1_0);
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ctx).Dispose();
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000577C File Offset: 0x0000397C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GreenhousePlantGrantAppliance.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000057B4 File Offset: 0x000039B4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlantAssignRandomAppliance>(),
				ComponentType.ReadOnly<CModifiers>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<GreenhousePlantGrantAppliance.CGranted>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000078 RID: 120
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000079 RID: 121
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000038 RID: 56
		public struct CGranted : IComponentData
		{
		}

		// Token: 0x0200003A RID: 58
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000098 RID: 152 RVA: 0x00005860 File Offset: 0x00003A60
			internal void OriginalLambdaBody(Entity e, in CPlantAssignRandomAppliance rng, in CModifiers modifiers)
			{
				DataObjectList modifiers2 = modifiers.Modifiers;
				foreach (int num in modifiers2)
				{
					Appliance appliance;
					if (GameData.Main.TryGet<Appliance>(num, out appliance, false))
					{
						Entity entity = this.ctx.CreateEntity();
						this.ctx.Set<GrantNecessaryAppliances.CRequest>(entity, new GrantNecessaryAppliances.CRequest
						{
							ID = appliance.ID
						});
					}
				}
				this.ctx.Add<GreenhousePlantGrantAppliance.CGranted>(e);
			}

			// Token: 0x06000099 RID: 153 RVA: 0x000058FC File Offset: 0x00003AFC
			public void ReadFromDisplayClass(ref GreenhousePlantGrantAppliance.<>c__DisplayClass1_0 displayClass)
			{
				this.ctx = displayClass.ctx;
			}

			// Token: 0x0600009A RID: 154 RVA: 0x0000590A File Offset: 0x00003B0A
			public void WriteToDisplayClass(ref GreenhousePlantGrantAppliance.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.ctx = this.ctx;
			}

			// Token: 0x0600009B RID: 155 RVA: 0x00005918 File Offset: 0x00003B18
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600009C RID: 156 RVA: 0x0000595C File Offset: 0x00003B5C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					CPlantAssignRandomAppliance cplantAssignRandomAppliance = runtimes.runtime_rng.For(i);
					this.OriginalLambdaBody(entity, in cplantAssignRandomAppliance, runtimes.runtime_modifiers.For(i));
				}
			}

			// Token: 0x0600009D RID: 157 RVA: 0x000059D7 File Offset: 0x00003BD7
			public void ScheduleTimeInitialize(GreenhousePlantGrantAppliance componentSystem, ref GreenhousePlantGrantAppliance.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600009E RID: 158 RVA: 0x000059F0 File Offset: 0x00003BF0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400007B RID: 123
			public EntityContext ctx;

			// Token: 0x0400007C RID: 124
			private GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400007D RID: 125
			[NativeDisableUnsafePtrRestriction]
			private unsafe GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400007E RID: 126
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200003B RID: 59
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600009F RID: 159 RVA: 0x00005A11 File Offset: 0x00003C11
				public void ScheduleTimeInitialize(GreenhousePlantGrantAppliance componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_rng.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_modifiers.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000A0 RID: 160 RVA: 0x00005A3C File Offset: 0x00003C3C
				public GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GreenhousePlantGrantAppliance.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_rng = this.forParameter_rng.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_modifiers = this.forParameter_modifiers.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400007F RID: 127
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000080 RID: 128
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CPlantAssignRandomAppliance> forParameter_rng;

				// Token: 0x04000081 RID: 129
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CModifiers> forParameter_modifiers;

				// Token: 0x0200003C RID: 60
				public struct Runtimes
				{
					// Token: 0x04000082 RID: 130
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000083 RID: 131
					public LambdaParameterValueProvider_IComponentData_Tag<CPlantAssignRandomAppliance>.Runtime runtime_rng;

					// Token: 0x04000084 RID: 132
					public LambdaParameterValueProvider_IComponentData<CModifiers>.Runtime runtime_modifiers;
				}
			}
		}
	}
}
