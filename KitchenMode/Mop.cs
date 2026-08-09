using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000660 RID: 1632
	public class Mop : GenericSystemBase
	{
		// Token: 0x060012BC RID: 4796 RVA: 0x00050D19 File Offset: 0x0004EF19
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CToolClean) }));
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00050D4C File Offset: 0x0004EF4C
		protected override void OnUpdate()
		{
			Mop.<>c__DisplayClass1_0 CS$<>8__locals1 = default(Mop.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			Mop.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(Mop.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = Mop.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<Mop.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00050E04 File Offset: 0x0004F004
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = Mop.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			Mop.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(Mop.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x00050E3C File Offset: 0x0004F03C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CToolClean>(),
				ComponentType.ReadOnly<CToolInUse>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400126F RID: 4719
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001270 RID: 4720
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000662 RID: 1634
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060012C3 RID: 4803 RVA: 0x00050EC4 File Offset: 0x0004F0C4
			internal void OriginalLambdaBody(Entity e, in CToolClean clean, in CToolInUse user)
			{
				if (this._ComponentDataFromEntity_CIsInteractor_0.HasComponent(user.User) && this._ComponentDataFromEntity_CPosition_1.HasComponent(user.User))
				{
					CPosition cposition = this._ComponentDataFromEntity_CPosition_1[user.User];
					Entity occupant = this.<>4__this.TileManager.GetOccupant(cposition.Position, OccupancyLayer.Floor);
					if (occupant != default(Entity))
					{
						CAppliance cappliance;
						CTakesDuration ctakesDuration;
						if (clean.CanRefresh && this.<>4__this.Require<CAppliance>(occupant, out cappliance) && cappliance.ID == clean.WaterAppliance && this.<>4__this.Require<CTakesDuration>(occupant, out ctakesDuration))
						{
							ctakesDuration.Remaining = ctakesDuration.Total;
							this.<>4__this.Set<CTakesDuration>(occupant, ctakesDuration);
						}
						if (clean.CanReplace && this._ComponentDataFromEntity_CMess_2.HasComponent(occupant))
						{
							this.ecb.DestroyEntity(occupant);
							return;
						}
					}
					else if (clean.WaterAppliance != 0)
					{
						Entity entity = this.ecb.CreateEntity();
						this.ecb.AddComponent<CCreateAppliance>(entity, new CCreateAppliance
						{
							ID = clean.WaterAppliance,
							ForceLayer = OccupancyLayer.Floor
						});
						this.ecb.AddComponent<CPosition>(entity, CPosition.Rounded(cposition));
						CSoundEvent.Create(this.ecb, SoundEvent.MopWater);
					}
				}
			}

			// Token: 0x060012C4 RID: 4804 RVA: 0x00051022 File Offset: 0x0004F222
			public void ReadFromDisplayClass(ref Mop.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060012C5 RID: 4805 RVA: 0x0005103C File Offset: 0x0004F23C
			public void WriteToDisplayClass(ref Mop.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060012C6 RID: 4806 RVA: 0x00051058 File Offset: 0x0004F258
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				Mop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060012C7 RID: 4807 RVA: 0x0005109C File Offset: 0x0004F29C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref Mop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_clean.For(i), runtimes.runtime_user.For(i));
				}
			}

			// Token: 0x060012C8 RID: 4808 RVA: 0x0005110F File Offset: 0x0004F30F
			public void ScheduleTimeInitialize(Mop componentSystem, ref Mop.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CIsInteractor_0 = componentSystem.GetComponentDataFromEntity<CIsInteractor>(true);
				this._ComponentDataFromEntity_CPosition_1 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
				this._ComponentDataFromEntity_CMess_2 = componentSystem.GetComponentDataFromEntity<CMess>(true);
			}

			// Token: 0x060012C9 RID: 4809 RVA: 0x00051150 File Offset: 0x0004F350
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref Mop.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<Mop.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04001273 RID: 4723
			public Mop <>4__this;

			// Token: 0x04001274 RID: 4724
			public EntityCommandBuffer ecb;

			// Token: 0x04001275 RID: 4725
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CIsInteractor> _ComponentDataFromEntity_CIsInteractor_0;

			// Token: 0x04001276 RID: 4726
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_1;

			// Token: 0x04001277 RID: 4727
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CMess> _ComponentDataFromEntity_CMess_2;

			// Token: 0x04001278 RID: 4728
			private Mop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001279 RID: 4729
			[NativeDisableUnsafePtrRestriction]
			private unsafe Mop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400127A RID: 4730
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000663 RID: 1635
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060012CA RID: 4810 RVA: 0x00051171 File Offset: 0x0004F371
				public void ScheduleTimeInitialize(Mop componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_clean.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_user.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060012CB RID: 4811 RVA: 0x0005119C File Offset: 0x0004F39C
				public Mop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new Mop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_clean = this.forParameter_clean.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_user = this.forParameter_user.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400127B RID: 4731
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400127C RID: 4732
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CToolClean> forParameter_clean;

				// Token: 0x0400127D RID: 4733
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CToolInUse> forParameter_user;

				// Token: 0x02000664 RID: 1636
				public struct Runtimes
				{
					// Token: 0x0400127E RID: 4734
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400127F RID: 4735
					public LambdaParameterValueProvider_IComponentData<CToolClean>.Runtime runtime_clean;

					// Token: 0x04001280 RID: 4736
					public LambdaParameterValueProvider_IComponentData<CToolInUse>.Runtime runtime_user;
				}
			}
		}
	}
}
