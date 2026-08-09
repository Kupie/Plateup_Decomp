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
	// Token: 0x02000648 RID: 1608
	public class AutoMop : GenericSystemBase
	{
		// Token: 0x0600126F RID: 4719 RVA: 0x0004F9F0 File Offset: 0x0004DBF0
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[]
			{
				typeof(CCleanAppliance),
				typeof(CPosition),
				typeof(CAppliance)
			}));
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x0004FA58 File Offset: 0x0004DC58
		protected override void OnUpdate()
		{
			AutoMop.<>c__DisplayClass1_0 CS$<>8__locals1 = default(AutoMop.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.has_acted = false;
			ForEachLambdaJobDescription entities = base.Entities;
			AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x0004FB20 File Offset: 0x0004DD20
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AutoMop.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x0004FB58 File Offset: 0x0004DD58
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCleanAppliance>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CAppliance>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CDisableAutomation>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001227 RID: 4647
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001228 RID: 4648
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200064A RID: 1610
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001276 RID: 4726 RVA: 0x0004FC14 File Offset: 0x0004DE14
			internal void OriginalLambdaBody(Entity e, in CCleanAppliance clean, in CPosition pos, in CAppliance appliance)
			{
				if (this.has_acted)
				{
					return;
				}
				Entity occupant = this.<>4__this.TileManager.GetOccupant(pos.Position, OccupancyLayer.Floor);
				if (occupant != default(Entity))
				{
					CAppliance cappliance;
					CTakesDuration ctakesDuration;
					if (this.<>4__this.Require<CAppliance>(occupant, out cappliance) && cappliance.ID == clean.WaterAppliance && this.<>4__this.Require<CTakesDuration>(occupant, out ctakesDuration))
					{
						ctakesDuration.Remaining = ctakesDuration.Total;
						this.<>4__this.Set<CTakesDuration>(occupant, ctakesDuration);
						return;
					}
					if (clean.CanReplace && this._ComponentDataFromEntity_CMess_0.HasComponent(occupant))
					{
						this.ecb.DestroyEntity(occupant);
						this.has_acted = true;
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
					this.ecb.AddComponent<CPosition>(entity, CPosition.Rounded(pos));
					this.has_acted = true;
				}
			}

			// Token: 0x06001277 RID: 4727 RVA: 0x0004FD37 File Offset: 0x0004DF37
			public void ReadFromDisplayClass(ref AutoMop.<>c__DisplayClass1_0 displayClass)
			{
				this.has_acted = displayClass.has_acted;
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06001278 RID: 4728 RVA: 0x0004FD5D File Offset: 0x0004DF5D
			public void WriteToDisplayClass(ref AutoMop.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.has_acted = this.has_acted;
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06001279 RID: 4729 RVA: 0x0004FD84 File Offset: 0x0004DF84
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600127A RID: 4730 RVA: 0x0004FDC8 File Offset: 0x0004DFC8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_clean.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_appliance.For(i));
				}
			}

			// Token: 0x0600127B RID: 4731 RVA: 0x0004FE4A File Offset: 0x0004E04A
			public void ScheduleTimeInitialize(AutoMop componentSystem, ref AutoMop.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CMess_0 = componentSystem.GetComponentDataFromEntity<CMess>(true);
			}

			// Token: 0x0600127C RID: 4732 RVA: 0x0004FE70 File Offset: 0x0004E070
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400122C RID: 4652
			public bool has_acted;

			// Token: 0x0400122D RID: 4653
			public AutoMop <>4__this;

			// Token: 0x0400122E RID: 4654
			public EntityCommandBuffer ecb;

			// Token: 0x0400122F RID: 4655
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CMess> _ComponentDataFromEntity_CMess_0;

			// Token: 0x04001230 RID: 4656
			private AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001231 RID: 4657
			[NativeDisableUnsafePtrRestriction]
			private unsafe AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001232 RID: 4658
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200064B RID: 1611
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600127D RID: 4733 RVA: 0x0004FE91 File Offset: 0x0004E091
				public void ScheduleTimeInitialize(AutoMop componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_clean.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600127E RID: 4734 RVA: 0x0004FEC8 File Offset: 0x0004E0C8
				public AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AutoMop.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_clean = this.forParameter_clean.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001233 RID: 4659
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001234 RID: 4660
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCleanAppliance> forParameter_clean;

				// Token: 0x04001235 RID: 4661
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04001236 RID: 4662
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_appliance;

				// Token: 0x0200064C RID: 1612
				public struct Runtimes
				{
					// Token: 0x04001237 RID: 4663
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04001238 RID: 4664
					public LambdaParameterValueProvider_IComponentData<CCleanAppliance>.Runtime runtime_clean;

					// Token: 0x04001239 RID: 4665
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x0400123A RID: 4666
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_appliance;
				}
			}
		}
	}
}
