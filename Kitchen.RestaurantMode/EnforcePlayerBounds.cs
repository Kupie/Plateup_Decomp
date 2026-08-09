using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200016F RID: 367
	public class EnforcePlayerBounds : RestaurantSystem
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x000159C7 File Offset: 0x00013BC7
		protected override void Initialise()
		{
			base.Initialise();
			this.OutOfBoundsRooms = base.GetEntityQuery(new ComponentType[] { typeof(EnforcePlayerBounds.CRoomMarker) });
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x000159F8 File Offset: 0x00013BF8
		protected override void OnUpdate()
		{
			EnforcePlayerBounds.<>c__DisplayClass3_0 CS$<>8__locals1 = default(EnforcePlayerBounds.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.bounds = base.Bounds;
			CS$<>8__locals1.front_door = base.GetFrontDoor(false);
			CS$<>8__locals1.oob_rooms = this.OutOfBoundsRooms.ToComponentDataArray<EnforcePlayerBounds.CRoomMarker>(Allocator.TempJob);
			try
			{
				CS$<>8__locals1.bounds.Encapsulate(CS$<>8__locals1.front_door + new Vector3(0f, 0f, -2f));
				CS$<>8__locals1.bounds.Expand(0.5f);
				ForEachLambdaJobDescription entities = base.Entities;
				EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.oob_rooms).Dispose();
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00015B48 File Offset: 0x00013D48
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = EnforcePlayerBounds.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00015B80 File Offset: 0x00013D80
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadOnly<CPlayer>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000371 RID: 881
		private EntityQuery OutOfBoundsRooms;

		// Token: 0x04000372 RID: 882
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000373 RID: 883
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000170 RID: 368
		public struct CRoomMarker : IComponentData
		{
			// Token: 0x04000374 RID: 884
			public int RoomID;
		}

		// Token: 0x02000172 RID: 370
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060004CD RID: 1229 RVA: 0x00015C08 File Offset: 0x00013E08
			internal void OriginalLambdaBody(Entity e, ref CPosition pos, in CPlayer player)
			{
				bool flag = !this.bounds.Contains(pos.Position);
				if (!flag)
				{
					CLayoutRoomTile tile = this.<>4__this.TileManager.GetTile(pos);
					foreach (EnforcePlayerBounds.CRoomMarker croomMarker in this.oob_rooms)
					{
						if (tile.RoomID == croomMarker.RoomID)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					return;
				}
				pos.Position = this.front_door;
				pos.ForceSnap = true;
			}

			// Token: 0x060004CE RID: 1230 RVA: 0x00015CB0 File Offset: 0x00013EB0
			public void ReadFromDisplayClass(ref EnforcePlayerBounds.<>c__DisplayClass3_0 displayClass)
			{
				this.bounds = displayClass.bounds;
				this.<>4__this = displayClass.<>4__this;
				this.oob_rooms = displayClass.oob_rooms;
				this.front_door = displayClass.front_door;
			}

			// Token: 0x060004CF RID: 1231 RVA: 0x00015CE2 File Offset: 0x00013EE2
			public void WriteToDisplayClass(ref EnforcePlayerBounds.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.bounds = this.bounds;
				displayClass.<>4__this = this.<>4__this;
				displayClass.oob_rooms = this.oob_rooms;
				displayClass.front_door = this.front_door;
			}

			// Token: 0x060004D0 RID: 1232 RVA: 0x00015D14 File Offset: 0x00013F14
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060004D1 RID: 1233 RVA: 0x00015D58 File Offset: 0x00013F58
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x060004D2 RID: 1234 RVA: 0x00015DCB File Offset: 0x00013FCB
			public void ScheduleTimeInitialize(EnforcePlayerBounds componentSystem, ref EnforcePlayerBounds.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060004D3 RID: 1235 RVA: 0x00015DE4 File Offset: 0x00013FE4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000379 RID: 889
			public Bounds bounds;

			// Token: 0x0400037A RID: 890
			public EnforcePlayerBounds <>4__this;

			// Token: 0x0400037B RID: 891
			public NativeArray<EnforcePlayerBounds.CRoomMarker> oob_rooms;

			// Token: 0x0400037C RID: 892
			public Vector3 front_door;

			// Token: 0x0400037D RID: 893
			private EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400037E RID: 894
			[NativeDisableUnsafePtrRestriction]
			private unsafe EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400037F RID: 895
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000173 RID: 371
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060004D4 RID: 1236 RVA: 0x00015E05 File Offset: 0x00014005
				public void ScheduleTimeInitialize(EnforcePlayerBounds componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060004D5 RID: 1237 RVA: 0x00015E30 File Offset: 0x00014030
				public EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new EnforcePlayerBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000380 RID: 896
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000381 RID: 897
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000382 RID: 898
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x02000174 RID: 372
				public struct Runtimes
				{
					// Token: 0x04000383 RID: 899
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000384 RID: 900
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000385 RID: 901
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}
		}
	}
}
