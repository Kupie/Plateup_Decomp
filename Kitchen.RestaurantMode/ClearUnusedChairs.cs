using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000271 RID: 625
	[UpdateInGroup(typeof(TableUpdatesGroup), OrderFirst = true)]
	[UpdateAfter(typeof(CreateChairs))]
	public class ClearUnusedChairs : RestaurantTableUpdateSystem
	{
		// Token: 0x06000774 RID: 1908 RVA: 0x00024B84 File Offset: 0x00022D84
		protected override void OnUpdate()
		{
			ClearUnusedChairs.<>c__DisplayClass1_0 CS$<>8__locals1 = default(ClearUnusedChairs.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00024C73 File Offset: 0x00022E73
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ClearUnusedChairs.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00024CA8 File Offset: 0x00022EA8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CApplianceChair>(),
				ComponentType.ReadWrite<CGhostChairTableCandidates>(),
				ComponentType.ReadOnly<CApplianceGhostChair>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400061E RID: 1566
		private List<int> RemoveList = new List<int>();

		// Token: 0x0400061F RID: 1567
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000620 RID: 1568
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000273 RID: 627
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600077A RID: 1914 RVA: 0x00024D50 File Offset: 0x00022F50
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CGhostChairTableCandidates> candidates, in CApplianceGhostChair chair, in CPosition pos)
			{
				this.<>4__this.RemoveList.Clear();
				bool flag = false;
				for (int i = 0; i < candidates.Length; i++)
				{
					CGhostChairTableCandidates cghostChairTableCandidates = candidates[i];
					Vector3 vector = (math.mul(cghostChairTableCandidates.Rotation, new float3(0f, 0f, -1f)) + pos.Position).Rounded();
					Entity occupant = this.<>4__this.TileManager.GetOccupant(vector, OccupancyLayer.Default);
					bool flag2 = false;
					if (occupant == cghostChairTableCandidates.Table && this._ComponentDataFromEntity_CApplianceTable_0.HasComponent(occupant))
					{
						CApplianceTable capplianceTable = this._ComponentDataFromEntity_CApplianceTable_0[occupant];
						CPosition cposition = this._ComponentDataFromEntity_CPosition_1[occupant];
						Orientation relativeOrientation = OrientationHelpers.GetRelativeOrientation(cposition, pos);
						Orientation orientation = math.inverse(cposition.Rotation).RotateOrientation(relativeOrientation);
						if (!capplianceTable.PreventsSitting(orientation))
						{
							flag2 = true;
							if (cghostChairTableCandidates.Table == chair.Table)
							{
								flag = true;
							}
						}
					}
					if (!flag2)
					{
						this.<>4__this.RemoveList.Add(i);
					}
				}
				if (!flag)
				{
					this.ecb.DestroyEntity(e);
					return;
				}
				for (int j = this.<>4__this.RemoveList.Count - 1; j >= 0; j--)
				{
					candidates.RemoveAt(this.<>4__this.RemoveList[j]);
				}
			}

			// Token: 0x0600077B RID: 1915 RVA: 0x00024ECD File Offset: 0x000230CD
			public void ReadFromDisplayClass(ref ClearUnusedChairs.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600077C RID: 1916 RVA: 0x00024EE7 File Offset: 0x000230E7
			public void WriteToDisplayClass(ref ClearUnusedChairs.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600077D RID: 1917 RVA: 0x00024F04 File Offset: 0x00023104
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600077E RID: 1918 RVA: 0x00024F48 File Offset: 0x00023148
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGhostChairTableCandidates> dynamicBuffer = runtimes.runtime_candidates.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer, runtimes.runtime_chair.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x0600077F RID: 1919 RVA: 0x00024FD2 File Offset: 0x000231D2
			public void ScheduleTimeInitialize(ClearUnusedChairs componentSystem, ref ClearUnusedChairs.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CApplianceTable_0 = componentSystem.GetComponentDataFromEntity<CApplianceTable>(true);
				this._ComponentDataFromEntity_CPosition_1 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x06000780 RID: 1920 RVA: 0x00025004 File Offset: 0x00023204
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000623 RID: 1571
			public ClearUnusedChairs <>4__this;

			// Token: 0x04000624 RID: 1572
			public EntityCommandBuffer ecb;

			// Token: 0x04000625 RID: 1573
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CApplianceTable> _ComponentDataFromEntity_CApplianceTable_0;

			// Token: 0x04000626 RID: 1574
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_1;

			// Token: 0x04000627 RID: 1575
			private ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000628 RID: 1576
			[NativeDisableUnsafePtrRestriction]
			private unsafe ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000629 RID: 1577
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000274 RID: 628
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000781 RID: 1921 RVA: 0x00025025 File Offset: 0x00023225
				public void ScheduleTimeInitialize(ClearUnusedChairs componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_candidates.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_chair.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000782 RID: 1922 RVA: 0x0002505C File Offset: 0x0002325C
				public ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ClearUnusedChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_candidates = this.forParameter_candidates.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_chair = this.forParameter_chair.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400062A RID: 1578
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400062B RID: 1579
				private LambdaParameterValueProvider_DynamicBuffer<CGhostChairTableCandidates> forParameter_candidates;

				// Token: 0x0400062C RID: 1580
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CApplianceGhostChair> forParameter_chair;

				// Token: 0x0400062D RID: 1581
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000275 RID: 629
				public struct Runtimes
				{
					// Token: 0x0400062E RID: 1582
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400062F RID: 1583
					public LambdaParameterValueProvider_DynamicBuffer<CGhostChairTableCandidates>.Runtime runtime_candidates;

					// Token: 0x04000630 RID: 1584
					public LambdaParameterValueProvider_IComponentData<CApplianceGhostChair>.Runtime runtime_chair;

					// Token: 0x04000631 RID: 1585
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
