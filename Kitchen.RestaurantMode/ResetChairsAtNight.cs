using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200028C RID: 652
	public class ResetChairsAtNight : NightSystem
	{
		// Token: 0x060007C8 RID: 1992 RVA: 0x00026820 File Offset: 0x00024A20
		protected override void OnUpdate()
		{
			ResetChairsAtNight.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ResetChairsAtNight.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ghost_id = AssetReference.GhostChair;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0002690C File Offset: 0x00024B0C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ResetChairsAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00026944 File Offset: 0x00024B44
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CApplianceChair>(),
				ComponentType.ReadOnly<CAppliance>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CInteractionProxy>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CApplianceGhostChair>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000671 RID: 1649
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000672 RID: 1650
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200028E RID: 654
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060007CE RID: 1998 RVA: 0x00026A10 File Offset: 0x00024C10
			internal void OriginalLambdaBody(Entity e, in CAppliance app, in CPosition pos, in CInteractionProxy proxy)
			{
				Entity entity = this.ecb.CreateEntity();
				this.ecb.AddComponent<CCreateAppliance>(entity, new CCreateAppliance
				{
					ID = this.ghost_id
				});
				this.ecb.AddComponent<CApplianceGhostChair>(entity, new CApplianceGhostChair
				{
					ReplaceWith = app.ID,
					Table = proxy.Target
				});
				this.ecb.AddComponent<CApplianceChair>(entity, default(CApplianceChair));
				this.ecb.AddComponent<CPosition>(entity, pos);
				this.ecb.AddBuffer<CGhostChairTableCandidates>(entity).Add(new CGhostChairTableCandidates
				{
					Table = proxy.Target,
					Rotation = pos.Rotation
				});
				this.<>4__this.TileManager.SetOccupant(pos.Position, entity, OccupancyLayer.Default);
				this.ecb.DestroyEntity(e);
			}

			// Token: 0x060007CF RID: 1999 RVA: 0x00026B06 File Offset: 0x00024D06
			public void ReadFromDisplayClass(ref ResetChairsAtNight.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.ghost_id = displayClass.ghost_id;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x060007D0 RID: 2000 RVA: 0x00026B2C File Offset: 0x00024D2C
			public void WriteToDisplayClass(ref ResetChairsAtNight.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.ghost_id = this.ghost_id;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x060007D1 RID: 2001 RVA: 0x00026B54 File Offset: 0x00024D54
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060007D2 RID: 2002 RVA: 0x00026B98 File Offset: 0x00024D98
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_app.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_proxy.For(i));
				}
			}

			// Token: 0x060007D3 RID: 2003 RVA: 0x00026C1A File Offset: 0x00024E1A
			public void ScheduleTimeInitialize(ResetChairsAtNight componentSystem, ref ResetChairsAtNight.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060007D4 RID: 2004 RVA: 0x00026C34 File Offset: 0x00024E34
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000676 RID: 1654
			public EntityCommandBuffer ecb;

			// Token: 0x04000677 RID: 1655
			public int ghost_id;

			// Token: 0x04000678 RID: 1656
			public ResetChairsAtNight <>4__this;

			// Token: 0x04000679 RID: 1657
			private ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400067A RID: 1658
			[NativeDisableUnsafePtrRestriction]
			private unsafe ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400067B RID: 1659
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200028F RID: 655
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060007D5 RID: 2005 RVA: 0x00026C55 File Offset: 0x00024E55
				public void ScheduleTimeInitialize(ResetChairsAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proxy.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060007D6 RID: 2006 RVA: 0x00026C8C File Offset: 0x00024E8C
				public ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ResetChairsAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proxy = this.forParameter_proxy.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400067C RID: 1660
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400067D RID: 1661
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_app;

				// Token: 0x0400067E RID: 1662
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0400067F RID: 1663
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CInteractionProxy> forParameter_proxy;

				// Token: 0x02000290 RID: 656
				public struct Runtimes
				{
					// Token: 0x04000680 RID: 1664
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000681 RID: 1665
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_app;

					// Token: 0x04000682 RID: 1666
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000683 RID: 1667
					public LambdaParameterValueProvider_IComponentData<CInteractionProxy>.Runtime runtime_proxy;
				}
			}
		}
	}
}
