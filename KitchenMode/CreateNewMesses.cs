using System;
using Kitchen.Layouts;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200020C RID: 524
	public class CreateNewMesses : GameSystemBase
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x00016E1B File Offset: 0x0001501B
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CMessRequest) }));
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00016E4C File Offset: 0x0001504C
		protected override void OnUpdate()
		{
			CreateNewMesses.<>c__DisplayClass1_0 CS$<>8__locals1 = default(CreateNewMesses.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.has_created_spill = false;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.front_door_tile = base.GetFrontDoor(false);
			ForEachLambdaJobDescription entities = base.Entities;
			CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00016F4C File Offset: 0x0001514C
		protected bool FindMessLocation(Vector3 location, Vector3 front_door, out Vector3 output, out Entity occ, int mess, ref bool overwrite)
		{
			Vector3 vector = location.Rounded();
			foreach (LayoutPosition layoutPosition in (base.HasStatus(RestaurantStatus.MessRangeIncrease) ? LayoutHelpers.AllNearbyRange2 : LayoutHelpers.AllNearby).Shuffle<LayoutPosition>())
			{
				Vector3 vector2 = layoutPosition + vector;
				if (!(vector2 == front_door) && !(base.TileManager.GetOccupant(vector2, OccupancyLayer.Default) != default(Entity)))
				{
					occ = base.TileManager.GetOccupant(vector2, OccupancyLayer.Floor);
					bool flag = base.HasComponent<CStackableMess>(occ);
					bool flag2 = flag && base.GetComponent<CStackableMess>(occ).BaseMess == mess;
					if ((occ == default(Entity) || flag2 || (overwrite && flag)) && base.TileManager.CanReach(vector, vector2, false))
					{
						output = vector2;
						if (!flag || flag2)
						{
							overwrite = false;
						}
						return true;
					}
				}
			}
			occ = default(Entity);
			output = Vector3.negativeInfinity;
			return false;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x000170AC File Offset: 0x000152AC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateNewMesses.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x000170E4 File Offset: 0x000152E4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CMessRequest>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040004B1 RID: 1201
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040004B2 RID: 1202
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200020E RID: 526
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000585 RID: 1413 RVA: 0x0001716C File Offset: 0x0001536C
			internal void OriginalLambdaBody(Entity e, in CMessRequest request, in CPosition position)
			{
				if (this.has_created_spill)
				{
					return;
				}
				this.ecb.DestroyEntity(e);
				int num = ((request.ID == 0) ? AssetReference.CustomerMess : request.ID);
				bool overwriteOtherMesses = request.OverwriteOtherMesses;
				Vector3 vector;
				Entity entity;
				if (!this.<>4__this.FindMessLocation(position, this.front_door_tile, out vector, out entity, num, ref overwriteOtherMesses))
				{
					return;
				}
				if (entity != default(Entity))
				{
					if (!overwriteOtherMesses)
					{
						num = this._ComponentDataFromEntity_CStackableMess_0[entity].NextMess;
					}
					this.ecb.DestroyEntity(entity);
				}
				Vector2 insideUnitCircle = global::UnityEngine.Random.insideUnitCircle;
				vector += new Vector3(insideUnitCircle.x, 0f, insideUnitCircle.y) * 0.25f;
				Entity entity2 = this.ecb.CreateEntity();
				this.ecb.AddComponent<CCreateAppliance>(entity2, new CCreateAppliance
				{
					ID = num,
					ForceLayer = OccupancyLayer.Floor
				});
				this.ecb.AddComponent<CPosition>(entity2, new CPosition(vector));
				this.ecb.AddComponent<CMess>(entity2, default(CMess));
				this.has_created_spill = true;
			}

			// Token: 0x06000586 RID: 1414 RVA: 0x0001729A File Offset: 0x0001549A
			public void ReadFromDisplayClass(ref CreateNewMesses.<>c__DisplayClass1_0 displayClass)
			{
				this.has_created_spill = displayClass.has_created_spill;
				this.ecb = displayClass.ecb;
				this.<>4__this = displayClass.<>4__this;
				this.front_door_tile = displayClass.front_door_tile;
			}

			// Token: 0x06000587 RID: 1415 RVA: 0x000172CC File Offset: 0x000154CC
			public void WriteToDisplayClass(ref CreateNewMesses.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.has_created_spill = this.has_created_spill;
				displayClass.ecb = this.ecb;
				displayClass.<>4__this = this.<>4__this;
				displayClass.front_door_tile = this.front_door_tile;
			}

			// Token: 0x06000588 RID: 1416 RVA: 0x00017300 File Offset: 0x00015500
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000589 RID: 1417 RVA: 0x00017344 File Offset: 0x00015544
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_request.For(i), runtimes.runtime_position.For(i));
				}
			}

			// Token: 0x0600058A RID: 1418 RVA: 0x000173B7 File Offset: 0x000155B7
			public void ScheduleTimeInitialize(CreateNewMesses componentSystem, ref CreateNewMesses.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CStackableMess_0 = componentSystem.GetComponentDataFromEntity<CStackableMess>(true);
			}

			// Token: 0x0600058B RID: 1419 RVA: 0x000173DC File Offset: 0x000155DC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004B7 RID: 1207
			public bool has_created_spill;

			// Token: 0x040004B8 RID: 1208
			public EntityCommandBuffer ecb;

			// Token: 0x040004B9 RID: 1209
			public CreateNewMesses <>4__this;

			// Token: 0x040004BA RID: 1210
			public Vector3 front_door_tile;

			// Token: 0x040004BB RID: 1211
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CStackableMess> _ComponentDataFromEntity_CStackableMess_0;

			// Token: 0x040004BC RID: 1212
			private CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004BD RID: 1213
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004BE RID: 1214
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200020F RID: 527
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600058C RID: 1420 RVA: 0x000173FD File Offset: 0x000155FD
				public void ScheduleTimeInitialize(CreateNewMesses componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_request.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600058D RID: 1421 RVA: 0x00017428 File Offset: 0x00015628
				public CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateNewMesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_request = this.forParameter_request.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004BF RID: 1215
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004C0 RID: 1216
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CMessRequest> forParameter_request;

				// Token: 0x040004C1 RID: 1217
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x02000210 RID: 528
				public struct Runtimes
				{
					// Token: 0x040004C2 RID: 1218
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004C3 RID: 1219
					public LambdaParameterValueProvider_IComponentData<CMessRequest>.Runtime runtime_request;

					// Token: 0x040004C4 RID: 1220
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;
				}
			}
		}
	}
}
