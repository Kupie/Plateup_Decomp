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
using UnityEngine.AI;

namespace Kitchen
{
	// Token: 0x020004A8 RID: 1192
	[UpdateAfter(typeof(AssembleTableSets))]
	[UpdateInGroup(typeof(TableUpdatesGroup))]
	public class FindTablePlaces : TableUpdateSystem
	{
		// Token: 0x06000D60 RID: 3424 RVA: 0x00039B7C File Offset: 0x00037D7C
		protected override void OnUpdate()
		{
			FindTablePlaces.<>c__DisplayClass2_0 CS$<>8__locals1 = default(FindTablePlaces.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			this.AssignedPlaces.Clear();
			CS$<>8__locals1.spec = this._SingletonEntityQuery_SPerformTableUpdate_11.GetSingleton<SPerformTableUpdate>();
			ForEachLambdaJobDescription entities = base.Entities;
			FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00039CAC File Offset: 0x00037EAC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = FindTablePlaces.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SPerformTableUpdate_11 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPerformTableUpdate>() });
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00039D14 File Offset: 0x00037F14
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTablePlace>(),
				ComponentType.ReadWrite<CTableSetParts>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000CC9 RID: 3273
		private NavMeshPath Path = new NavMeshPath();

		// Token: 0x04000CCA RID: 3274
		private HashSet<Entity> AssignedPlaces = new HashSet<Entity>();

		// Token: 0x04000CCB RID: 3275
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000CCC RID: 3276
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000CCD RID: 3277
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPerformTableUpdate_11;

		// Token: 0x020004AA RID: 1194
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000D66 RID: 3430 RVA: 0x00039D9C File Offset: 0x00037F9C
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CTablePlace> places, ref DynamicBuffer<CTableSetParts> parts)
			{
				places.Clear();
				foreach (CTableSetParts ctableSetParts in parts)
				{
					CPosition cposition = this._ComponentDataFromEntity_CPosition_0[ctableSetParts];
					int room = this.<>4__this.TileManager.GetRoom(cposition);
					CApplianceTable capplianceTable = this._ComponentDataFromEntity_CApplianceTable_1[ctableSetParts];
					capplianceTable.ActiveChairs = Orientation.Null;
					foreach (Orientation orientation in OrientationHelpers.All)
					{
						Orientation orientation2 = cposition.Rotation.RotateOrientation(orientation);
						if (!capplianceTable.PreventsSitting(orientation))
						{
							Vector3 vector = orientation2.ToOffset() + cposition;
							if (room == this.<>4__this.TileManager.GetRoom(vector))
							{
								Entity occupant = this.<>4__this.TileManager.GetOccupant(vector, OccupancyLayer.Default);
								CPosition cposition2;
								if (this._ComponentDataFromEntity_CApplianceChair_2.HasComponent(occupant) && !this.<>4__this.AssignedPlaces.Contains(occupant) && this.<>4__this.EntityManager.RequireComponent(occupant, out cposition2) && (cposition2.BackwardPosition - cposition).Chebyshev() <= 0.2f)
								{
									if (this.spec.EnforcePaths)
									{
										NavMesh.CalculatePath(this.spec.PathingSource, vector, -1, this.<>4__this.Path);
										if (this.<>4__this.Path.status != NavMeshPathStatus.PathComplete)
										{
											goto IL_027F;
										}
									}
									places.Add(new CTablePlace
									{
										SeatPosition = new CPosition(vector, quaternion.LookRotation(cposition - vector, new float3(0f, 1f, 0f))),
										TablePosition = cposition.Position,
										Chair = occupant
									});
									capplianceTable.ActiveChairs |= orientation;
									if (this._ComponentDataFromEntity_CInteractionProxy_3.HasComponent(occupant))
									{
										this._ComponentDataFromEntity_CInteractionProxy_3[occupant] = new CInteractionProxy
										{
											Target = ctableSetParts,
											IsActive = true
										};
									}
									this.<>4__this.AssignedPlaces.Add(occupant);
									this.ecb.SetComponent<CPosition>(occupant, new CPosition(vector, quaternion.LookRotation(vector - cposition, new float3(0f, 1f, 0f))));
								}
							}
						}
						IL_027F:;
					}
					this.ecb.SetComponent<CApplianceTable>(ctableSetParts, capplianceTable);
				}
			}

			// Token: 0x06000D67 RID: 3431 RVA: 0x0003A084 File Offset: 0x00038284
			public void ReadFromDisplayClass(ref FindTablePlaces.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.spec = displayClass.spec;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000D68 RID: 3432 RVA: 0x0003A0AA File Offset: 0x000382AA
			public void WriteToDisplayClass(ref FindTablePlaces.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.spec = this.spec;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000D69 RID: 3433 RVA: 0x0003A0D0 File Offset: 0x000382D0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000D6A RID: 3434 RVA: 0x0003A114 File Offset: 0x00038314
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CTablePlace> dynamicBuffer = runtimes.runtime_places.For(i);
					DynamicBuffer<CTableSetParts> dynamicBuffer2 = runtimes.runtime_parts.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer, ref dynamicBuffer2);
				}
			}

			// Token: 0x06000D6B RID: 3435 RVA: 0x0003A198 File Offset: 0x00038398
			public void ScheduleTimeInitialize(FindTablePlaces componentSystem, ref FindTablePlaces.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
				this._ComponentDataFromEntity_CApplianceTable_1 = componentSystem.GetComponentDataFromEntity<CApplianceTable>(true);
				this._ComponentDataFromEntity_CApplianceChair_2 = componentSystem.GetComponentDataFromEntity<CApplianceChair>(true);
				this._ComponentDataFromEntity_CInteractionProxy_3 = componentSystem.GetComponentDataFromEntity<CInteractionProxy>(false);
			}

			// Token: 0x06000D6C RID: 3436 RVA: 0x0003A1F0 File Offset: 0x000383F0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000CD1 RID: 3281
			public FindTablePlaces <>4__this;

			// Token: 0x04000CD2 RID: 3282
			public SPerformTableUpdate spec;

			// Token: 0x04000CD3 RID: 3283
			public EntityCommandBuffer ecb;

			// Token: 0x04000CD4 RID: 3284
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x04000CD5 RID: 3285
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CApplianceTable> _ComponentDataFromEntity_CApplianceTable_1;

			// Token: 0x04000CD6 RID: 3286
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CApplianceChair> _ComponentDataFromEntity_CApplianceChair_2;

			// Token: 0x04000CD7 RID: 3287
			[NoAlias]
			private ComponentDataFromEntity<CInteractionProxy> _ComponentDataFromEntity_CInteractionProxy_3;

			// Token: 0x04000CD8 RID: 3288
			private FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000CD9 RID: 3289
			[NativeDisableUnsafePtrRestriction]
			private unsafe FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000CDA RID: 3290
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020004AB RID: 1195
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000D6D RID: 3437 RVA: 0x0003A211 File Offset: 0x00038411
				public void ScheduleTimeInitialize(FindTablePlaces componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_places.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_parts.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000D6E RID: 3438 RVA: 0x0003A23C File Offset: 0x0003843C
				public FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FindTablePlaces.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_places = this.forParameter_places.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_parts = this.forParameter_parts.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000CDB RID: 3291
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000CDC RID: 3292
				private LambdaParameterValueProvider_DynamicBuffer<CTablePlace> forParameter_places;

				// Token: 0x04000CDD RID: 3293
				private LambdaParameterValueProvider_DynamicBuffer<CTableSetParts> forParameter_parts;

				// Token: 0x020004AC RID: 1196
				public struct Runtimes
				{
					// Token: 0x04000CDE RID: 3294
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000CDF RID: 3295
					public LambdaParameterValueProvider_DynamicBuffer<CTablePlace>.Runtime runtime_places;

					// Token: 0x04000CE0 RID: 3296
					public LambdaParameterValueProvider_DynamicBuffer<CTableSetParts>.Runtime runtime_parts;
				}
			}
		}
	}
}
