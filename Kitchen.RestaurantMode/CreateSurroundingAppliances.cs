using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000031 RID: 49
	[UpdateInGroup(typeof(TimeManagementGroup), OrderFirst = true)]
	public class CreateSurroundingAppliances : DaySystem
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00005029 File Offset: 0x00003229
		protected override void Initialise()
		{
			this.Spawned = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CTemporarySurrounder),
				typeof(CPosition)
			});
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000506C File Offset: 0x0000326C
		protected override void OnUpdate()
		{
			CreateSurroundingAppliances.<>c__DisplayClass3_0 CS$<>8__locals1 = default(CreateSurroundingAppliances.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			EntityCommandBuffer entityCommandBuffer = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, entityCommandBuffer);
			CS$<>8__locals1.locations = this.Spawned.ToComponentDataArray<CPosition>(Allocator.Temp);
			try
			{
				this.SpawnLocations.Clear();
				ForEachLambdaJobDescription entities = base.Entities;
				CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				CS$<>8__locals1.ctx.Playback();
				CS$<>8__locals1.ctx.Dispose();
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.locations).Dispose();
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000051B7 File Offset: 0x000033B7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateSurroundingAppliances.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000051EC File Offset: 0x000033EC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCreatesTemporaryAppliances>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000064 RID: 100
		private HashSet<Vector3> SpawnLocations = new HashSet<Vector3>();

		// Token: 0x04000065 RID: 101
		private EntityQuery Spawned;

		// Token: 0x04000066 RID: 102
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000067 RID: 103
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000033 RID: 51
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000085 RID: 133 RVA: 0x00005274 File Offset: 0x00003474
			internal void OriginalLambdaBody(Entity e, in CCreatesTemporaryAppliances create, in CPosition pos)
			{
				int room = this.<>4__this.TileManager.GetRoom(pos);
				for (int i = -create.Range; i <= create.Range; i++)
				{
					for (int j = -create.Range; j <= create.Range; j++)
					{
						if (i != 0 || j != 0)
						{
							Vector3 vector = pos + new Vector3((float)i, 0f, (float)j);
							if (!this.<>4__this.SpawnLocations.Contains(vector) && !(this.<>4__this.TileManager.GetOccupant(vector, OccupancyLayer.Default) != default(Entity)) && this.<>4__this.TileManager.GetRoom(vector) == room)
							{
								this.<>4__this.SpawnLocations.Add(vector);
								bool flag = false;
								using (NativeArray<CPosition>.Enumerator enumerator = this.locations.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										if (enumerator.Current == vector)
										{
											flag = true;
											break;
										}
									}
								}
								if (!flag)
								{
									Entity entity = this.ctx.CreateEntity();
									this.ctx.Set<CCreateAppliance>(entity, new CCreateAppliance
									{
										ID = create.Appliance
									});
									this.ctx.Set<CPosition>(entity, new CPosition
									{
										Position = vector,
										ForceSnap = true
									});
									this.ctx.Set<CDestroyApplianceAtNight>(entity, default(CDestroyApplianceAtNight));
									this.ctx.Set<CDoesNotOccupy>(entity, default(CDoesNotOccupy));
									this.ctx.Set<CFireImmune>(entity, default(CFireImmune));
									this.ctx.Set<CTemporarySurrounder>(entity, default(CTemporarySurrounder));
								}
							}
						}
					}
				}
			}

			// Token: 0x06000086 RID: 134 RVA: 0x00005480 File Offset: 0x00003680
			public void ReadFromDisplayClass(ref CreateSurroundingAppliances.<>c__DisplayClass3_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.locations = displayClass.locations;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000087 RID: 135 RVA: 0x000054A6 File Offset: 0x000036A6
			public void WriteToDisplayClass(ref CreateSurroundingAppliances.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.locations = this.locations;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000088 RID: 136 RVA: 0x000054CC File Offset: 0x000036CC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00005510 File Offset: 0x00003710
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_create.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x0600008A RID: 138 RVA: 0x00005583 File Offset: 0x00003783
			public void ScheduleTimeInitialize(CreateSurroundingAppliances componentSystem, ref CreateSurroundingAppliances.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600008B RID: 139 RVA: 0x0000559C File Offset: 0x0000379C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400006B RID: 107
			public CreateSurroundingAppliances <>4__this;

			// Token: 0x0400006C RID: 108
			public NativeArray<CPosition> locations;

			// Token: 0x0400006D RID: 109
			public EntityContext ctx;

			// Token: 0x0400006E RID: 110
			private CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400006F RID: 111
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000070 RID: 112
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000034 RID: 52
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600008C RID: 140 RVA: 0x000055BD File Offset: 0x000037BD
				public void ScheduleTimeInitialize(CreateSurroundingAppliances componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_create.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600008D RID: 141 RVA: 0x000055E8 File Offset: 0x000037E8
				public CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateSurroundingAppliances.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_create = this.forParameter_create.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000071 RID: 113
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000072 RID: 114
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCreatesTemporaryAppliances> forParameter_create;

				// Token: 0x04000073 RID: 115
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000035 RID: 53
				public struct Runtimes
				{
					// Token: 0x04000074 RID: 116
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000075 RID: 117
					public LambdaParameterValueProvider_IComponentData<CCreatesTemporaryAppliances>.Runtime runtime_create;

					// Token: 0x04000076 RID: 118
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
