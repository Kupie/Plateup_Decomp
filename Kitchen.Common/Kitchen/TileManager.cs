using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Kitchen.Layouts;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004AE RID: 1198
	[UpdateInGroup(typeof(GameTransitionsCreateGroup))]
	public class TileManager : GenericSystemBase
	{
		// Token: 0x06000D77 RID: 3447 RVA: 0x0003B345 File Offset: 0x00039545
		protected override void OnUpdate()
		{
			this.BuildTileCache();
			this.BuildOccupanciesCache();
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0003B345 File Offset: 0x00039545
		public override void AfterLoading(SaveSystemType system_type)
		{
			this.BuildTileCache();
			this.BuildOccupanciesCache();
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0003B345 File Offset: 0x00039545
		public override void AfterSaving(SaveSystemType system_type)
		{
			this.BuildTileCache();
			this.BuildOccupanciesCache();
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0003B353 File Offset: 0x00039553
		public void InvalidateTileCache()
		{
			this.BuildTileCache();
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0003B35B File Offset: 0x0003955B
		public void SetOccupant(IntVector3 position, Entity e, OccupancyLayer layer = OccupancyLayer.Default)
		{
			this.OccupancyCache[new TileManager.OccupancyKey(position, layer)] = e;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0003B370 File Offset: 0x00039570
		public Entity GetOccupant(IntVector3 position, OccupancyLayer layer = OccupancyLayer.Default)
		{
			Entity entity;
			if (this.OccupancyCache.TryGetValue(new TileManager.OccupancyKey(position, layer), out entity) && base.EntityManager.Exists(entity))
			{
				return entity;
			}
			return default(Entity);
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0003B3B0 File Offset: 0x000395B0
		public Entity GetPrimaryOccupant(IntVector3 position)
		{
			foreach (object obj in Enum.GetValues(typeof(OccupancyLayer)))
			{
				OccupancyLayer occupancyLayer = (OccupancyLayer)obj;
				Entity occupant = this.GetOccupant(position, occupancyLayer);
				if (occupant != default(Entity))
				{
					return occupant;
				}
			}
			return default(Entity);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0003B438 File Offset: 0x00039638
		public bool IsSuitableEmptyTile(IntVector3 position, bool allow_oob = false, bool allow_outside = true, bool allow_features = false)
		{
			CLayoutRoomTile tile = this.GetTile(position);
			if (!allow_oob)
			{
				Bounds bounds = base.Bounds;
				bounds.Expand(0.1f);
				bounds.Encapsulate(bounds.min - new Vector3(0f, 0f, 2f));
				if (!bounds.Contains(position))
				{
					return false;
				}
			}
			if (!allow_outside && (tile.Type == RoomType.NoRoom || tile.Type == RoomType.Garden))
			{
				return false;
			}
			if (!allow_features)
			{
				bool flag = tile.HasFeature;
				if (tile.Type == RoomType.NoRoom)
				{
					flag |= position == base.GetFrontDoor(true);
				}
				if (flag)
				{
					return false;
				}
			}
			return !(base.TileManager.GetOccupant(position, OccupancyLayer.Default) != default(Entity));
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0003B503 File Offset: 0x00039703
		public int GetRoom(IntVector3 position)
		{
			return this.GetTile(position).RoomID;
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0003B514 File Offset: 0x00039714
		public CLayoutRoomTile GetTile(IntVector3 position)
		{
			CLayoutRoomTile clayoutRoomTile;
			this.TileCache.TryGetValue(position, out clayoutRoomTile);
			return clayoutRoomTile;
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0003B534 File Offset: 0x00039734
		public int InteriorTileCount()
		{
			int num = 0;
			foreach (KeyValuePair<IntVector3, CLayoutRoomTile> keyValuePair in this.TileCache)
			{
				if (LayoutHelpers.IsInside(keyValuePair.Value.Type, false))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0003B59C File Offset: 0x0003979C
		public bool CanReach(IntVector3 from, IntVector3 to, bool do_not_swap = false)
		{
			CLayoutRoomTile tile = this.GetTile(from);
			CLayoutRoomTile tile2 = this.GetTile(to);
			if (tile.RoomID == tile2.RoomID)
			{
				return true;
			}
			if (tile2.RoomID == 0)
			{
				return !do_not_swap && this.CanReach(to, from, true);
			}
			IntVector3 intVector = to - from;
			return tile.Reachability[intVector.x, intVector.z];
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0003B600 File Offset: 0x00039800
		protected void BuildTileCache()
		{
			this.TileCache.Clear();
			Entity entity;
			if (!base.RequireEntity<SLayout>(out entity))
			{
				return;
			}
			DynamicBuffer<CLayoutRoomTile> dynamicBuffer;
			if (!base.RequireBuffer<CLayoutRoomTile>(entity, out dynamicBuffer))
			{
				return;
			}
			foreach (CLayoutRoomTile clayoutRoomTile in dynamicBuffer)
			{
				this.TileCache[clayoutRoomTile.Position] = clayoutRoomTile;
			}
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0003B684 File Offset: 0x00039884
		protected void BuildOccupanciesCache()
		{
			TileManager.<>c__DisplayClass17_0 CS$<>8__locals1 = default(TileManager.<>c__DisplayClass17_0);
			this.OccupancyCache.Clear();
			CS$<>8__locals1.occupant_list = new NativeList<ValueTuple<IntVector3, Entity, OccupancyLayer, bool>>(Allocator.Temp);
			ForEachLambdaJobDescription entities = base.Entities;
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0 <>c__DisplayClass_BuildOccupanciesCache_LambdaJob = default(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0);
			<>c__DisplayClass_BuildOccupanciesCache_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>BuildOccupanciesCache_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>BuildOccupanciesCache_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0>(ref <>c__DisplayClass_BuildOccupanciesCache_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>BuildOccupanciesCache_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_BuildOccupanciesCache_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1 <>c__DisplayClass_BuildOccupanciesCache_LambdaJob2 = default(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1);
			<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>BuildOccupanciesCache_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>BuildOccupanciesCache_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1>(ref <>c__DisplayClass_BuildOccupanciesCache_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>BuildOccupanciesCache_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities3 = base.Entities;
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2 <>c__DisplayClass_BuildOccupanciesCache_LambdaJob3 = default(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2);
			<>c__DisplayClass_BuildOccupanciesCache_LambdaJob3.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery3 = this.<>BuildOccupanciesCache_LambdaJob2_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate3 = (JobsUtility.JobCompilerEnabled ? TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst : TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>BuildOccupanciesCache_LambdaJob2_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2>(ref <>c__DisplayClass_BuildOccupanciesCache_LambdaJob3, entityQuery3, jobChunkRunWithoutJobSystemDelegate3);
			}
			finally
			{
				this.<>BuildOccupanciesCache_LambdaJob2_profilerMarker.End();
			}
			<>c__DisplayClass_BuildOccupanciesCache_LambdaJob3.WriteToDisplayClass(ref CS$<>8__locals1);
			foreach (ValueTuple<IntVector3, Entity, OccupancyLayer, bool> valueTuple in CS$<>8__locals1.occupant_list)
			{
				if (valueTuple.Item4 || !(this.GetOccupant(valueTuple.Item1, OccupancyLayer.Default) != default(Entity)))
				{
					this.SetOccupant(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3);
				}
			}
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0003B964 File Offset: 0x00039B64
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>BuildOccupanciesCache_LambdaJob0_entityQuery = TileManager.<>GetEntityQuery_ForBuildOccupanciesCache_LambdaJob0_From(this);
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem);
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>BuildOccupanciesCache_LambdaJob0_profilerMarker = new ProfilerMarker("BuildOccupanciesCache_LambdaJob0");
			this.<>BuildOccupanciesCache_LambdaJob1_entityQuery = TileManager.<>GetEntityQuery_ForBuildOccupanciesCache_LambdaJob1_From(this);
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem);
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>BuildOccupanciesCache_LambdaJob1_profilerMarker = new ProfilerMarker("BuildOccupanciesCache_LambdaJob1");
			this.<>BuildOccupanciesCache_LambdaJob2_entityQuery = TileManager.<>GetEntityQuery_ForBuildOccupanciesCache_LambdaJob2_From(this);
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem);
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>BuildOccupanciesCache_LambdaJob2_profilerMarker = new ProfilerMarker("BuildOccupanciesCache_LambdaJob2");
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0003BA2C File Offset: 0x00039C2C
		public static EntityQuery <>GetEntityQuery_ForBuildOccupanciesCache_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CCreateAppliance>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CHeldBy>(),
				ComponentType.ReadWrite<CAllowPlacingOver>(),
				ComponentType.ReadWrite<CDoesNotOccupy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0003BAE4 File Offset: 0x00039CE4
		public static EntityQuery <>GetEntityQuery_ForBuildOccupanciesCache_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CAppliance>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CHeldBy>(),
				ComponentType.ReadWrite<CAllowPlacingOver>(),
				ComponentType.ReadWrite<CDoesNotOccupy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0003BB9C File Offset: 0x00039D9C
		public static EntityQuery <>GetEntityQuery_ForBuildOccupanciesCache_LambdaJob2_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAllowPlacingOver>(),
				ComponentType.ReadOnly<CPosition>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CHeldBy>(),
				ComponentType.ReadWrite<CDoesNotOccupy>()
			};
			entityQueryDesc.Any = new ComponentType[]
			{
				ComponentType.ReadWrite<CCreateAppliance>(),
				ComponentType.ReadWrite<CAppliance>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0003BC75 File Offset: 0x00039E75
		public static void Initialize$<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0_RunWithoutJobSystem_00000C9F$BurstDirectCall()
		{
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.Initialize();
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0003BC7C File Offset: 0x00039E7C
		public static void Initialize$<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1_RunWithoutJobSystem_00000CA8$BurstDirectCall()
		{
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.Initialize();
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0003BC83 File Offset: 0x00039E83
		public static void Initialize$<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2_RunWithoutJobSystem_00000CB1$BurstDirectCall()
		{
			TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.Initialize();
		}

		// Token: 0x04000C1F RID: 3103
		public const int TILES_AT_FRONT = 2;

		// Token: 0x04000C20 RID: 3104
		protected Dictionary<TileManager.OccupancyKey, Entity> OccupancyCache = new Dictionary<TileManager.OccupancyKey, Entity>();

		// Token: 0x04000C21 RID: 3105
		protected Dictionary<IntVector3, CLayoutRoomTile> TileCache = new Dictionary<IntVector3, CLayoutRoomTile>();

		// Token: 0x04000C22 RID: 3106
		private EntityQuery <>BuildOccupanciesCache_LambdaJob0_entityQuery;

		// Token: 0x04000C23 RID: 3107
		private ProfilerMarker <>BuildOccupanciesCache_LambdaJob0_profilerMarker;

		// Token: 0x04000C24 RID: 3108
		private EntityQuery <>BuildOccupanciesCache_LambdaJob1_entityQuery;

		// Token: 0x04000C25 RID: 3109
		private ProfilerMarker <>BuildOccupanciesCache_LambdaJob1_profilerMarker;

		// Token: 0x04000C26 RID: 3110
		private EntityQuery <>BuildOccupanciesCache_LambdaJob2_entityQuery;

		// Token: 0x04000C27 RID: 3111
		private ProfilerMarker <>BuildOccupanciesCache_LambdaJob2_profilerMarker;

		// Token: 0x020004AF RID: 1199
		protected struct OccupancyKey : IEquatable<TileManager.OccupancyKey>
		{
			// Token: 0x06000D8D RID: 3469 RVA: 0x0003BC8A File Offset: 0x00039E8A
			public bool IsEquivalent(IntVector3 position, OccupancyLayer layer = OccupancyLayer.Default)
			{
				return this.Layer == layer && !(this.Position == position);
			}

			// Token: 0x06000D8E RID: 3470 RVA: 0x0003BCA8 File Offset: 0x00039EA8
			public bool Equals(TileManager.OccupancyKey other)
			{
				return this.Position.Equals(other.Position) && this.Layer == other.Layer;
			}

			// Token: 0x06000D8F RID: 3471 RVA: 0x0003BCD0 File Offset: 0x00039ED0
			public override bool Equals(object obj)
			{
				if (obj is TileManager.OccupancyKey)
				{
					TileManager.OccupancyKey occupancyKey = (TileManager.OccupancyKey)obj;
					return this.Equals(occupancyKey);
				}
				return false;
			}

			// Token: 0x06000D90 RID: 3472 RVA: 0x0003BCF5 File Offset: 0x00039EF5
			public override int GetHashCode()
			{
				return (this.Position.GetHashCode() * 397) ^ (int)this.Layer;
			}

			// Token: 0x06000D91 RID: 3473 RVA: 0x0003BD15 File Offset: 0x00039F15
			public static bool operator ==(TileManager.OccupancyKey left, TileManager.OccupancyKey right)
			{
				return left.Equals(right);
			}

			// Token: 0x06000D92 RID: 3474 RVA: 0x0003BD1F File Offset: 0x00039F1F
			public static bool operator !=(TileManager.OccupancyKey left, TileManager.OccupancyKey right)
			{
				return !left.Equals(right);
			}

			// Token: 0x06000D93 RID: 3475 RVA: 0x0003BD2C File Offset: 0x00039F2C
			public OccupancyKey(IntVector3 position, OccupancyLayer layer = OccupancyLayer.Default)
			{
				this.Position = position;
				this.Layer = layer;
			}

			// Token: 0x04000C28 RID: 3112
			public IntVector3 Position;

			// Token: 0x04000C29 RID: 3113
			public OccupancyLayer Layer;
		}

		// Token: 0x020004B1 RID: 1201
		[NoAlias]
		[DOTSCompilerGenerated]
		[BurstCompile]
		private struct <>c__DisplayClass_BuildOccupanciesCache_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000D98 RID: 3480 RVA: 0x0003BD78 File Offset: 0x00039F78
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CPosition pos, in CCreateAppliance app)
			{
				ValueTuple<IntVector3, Entity, OccupancyLayer, bool> valueTuple = new ValueTuple<IntVector3, Entity, OccupancyLayer, bool>(pos.Position, e, app.ForceLayer, true);
				this.occupant_list.Add(in valueTuple);
			}

			// Token: 0x06000D99 RID: 3481 RVA: 0x0003BDAB File Offset: 0x00039FAB
			public void ReadFromDisplayClass(ref TileManager.<>c__DisplayClass17_0 displayClass)
			{
				this.occupant_list = displayClass.occupant_list;
			}

			// Token: 0x06000D9A RID: 3482 RVA: 0x0003BDB9 File Offset: 0x00039FB9
			public void WriteToDisplayClass(ref TileManager.<>c__DisplayClass17_0 displayClass)
			{
				displayClass.occupant_list = this.occupant_list;
			}

			// Token: 0x06000D9B RID: 3483 RVA: 0x0003BDC8 File Offset: 0x00039FC8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000D9C RID: 3484 RVA: 0x0003BE0C File Offset: 0x0003A00C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_app.For(i));
				}
			}

			// Token: 0x06000D9D RID: 3485 RVA: 0x0003BE7F File Offset: 0x0003A07F
			public void ScheduleTimeInitialize(TileManager componentSystem, ref TileManager.<>c__DisplayClass17_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000D9E RID: 3486 RVA: 0x0003BE97 File Offset: 0x0003A097
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000D9F RID: 3487 RVA: 0x0003BEA0 File Offset: 0x0003A0A0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C2B RID: 3115
			public NativeList<ValueTuple<IntVector3, Entity, OccupancyLayer, bool>> occupant_list;

			// Token: 0x04000C2C RID: 3116
			private TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C2D RID: 3117
			[NativeDisableUnsafePtrRestriction]
			private unsafe TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C2E RID: 3118
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000C2F RID: 3119
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020004B2 RID: 1202
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000DA0 RID: 3488 RVA: 0x0003BEC1 File Offset: 0x0003A0C1
				public void ScheduleTimeInitialize(TileManager componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000DA1 RID: 3489 RVA: 0x0003BEEC File Offset: 0x0003A0EC
				public TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C30 RID: 3120
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C31 RID: 3121
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000C32 RID: 3122
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CCreateAppliance> forParameter_app;

				// Token: 0x020004B3 RID: 1203
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000C33 RID: 3123
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C34 RID: 3124
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000C35 RID: 3125
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CCreateAppliance>.Runtime runtime_app;
				}
			}

			// Token: 0x020004B4 RID: 1204
			// (Invoke) Token: 0x06000DA3 RID: 3491
			public unsafe delegate void RunWithoutJobSystem_00000C9F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020004B5 RID: 1205
			internal static class RunWithoutJobSystem_00000C9F$BurstDirectCall
			{
				// Token: 0x06000DA6 RID: 3494 RVA: 0x0003BF46 File Offset: 0x0003A146
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.Pointer == 0)
					{
						TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.DeferredCompilation, methodof(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.Pointer;
				}

				// Token: 0x06000DA7 RID: 3495 RVA: 0x0003BF74 File Offset: 0x0003A174
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000DA8 RID: 3496 RVA: 0x0003BF8C File Offset: 0x0003A18C
				public unsafe static void Constructor()
				{
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000DA9 RID: 3497 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06000DAA RID: 3498 RVA: 0x0003BF9D File Offset: 0x0003A19D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000C9F$BurstDirectCall()
				{
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.Constructor();
				}

				// Token: 0x06000DAB RID: 3499 RVA: 0x0003BFA4 File Offset: 0x0003A1A4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem_00000C9F$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000C36 RID: 3126
				private static IntPtr Pointer;

				// Token: 0x04000C37 RID: 3127
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x020004B6 RID: 1206
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_BuildOccupanciesCache_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000DAC RID: 3500 RVA: 0x0003BFD8 File Offset: 0x0003A1D8
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CPosition pos, in CAppliance app)
			{
				ValueTuple<IntVector3, Entity, OccupancyLayer, bool> valueTuple = new ValueTuple<IntVector3, Entity, OccupancyLayer, bool>(pos.Position, e, app.Layer, true);
				this.occupant_list.Add(in valueTuple);
			}

			// Token: 0x06000DAD RID: 3501 RVA: 0x0003C00B File Offset: 0x0003A20B
			public void ReadFromDisplayClass(ref TileManager.<>c__DisplayClass17_0 displayClass)
			{
				this.occupant_list = displayClass.occupant_list;
			}

			// Token: 0x06000DAE RID: 3502 RVA: 0x0003C019 File Offset: 0x0003A219
			public void WriteToDisplayClass(ref TileManager.<>c__DisplayClass17_0 displayClass)
			{
				displayClass.occupant_list = this.occupant_list;
			}

			// Token: 0x06000DAF RID: 3503 RVA: 0x0003C028 File Offset: 0x0003A228
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000DB0 RID: 3504 RVA: 0x0003C06C File Offset: 0x0003A26C
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_app.For(i));
				}
			}

			// Token: 0x06000DB1 RID: 3505 RVA: 0x0003C0DF File Offset: 0x0003A2DF
			public void ScheduleTimeInitialize(TileManager componentSystem, ref TileManager.<>c__DisplayClass17_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000DB2 RID: 3506 RVA: 0x0003C0F7 File Offset: 0x0003A2F7
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000DB3 RID: 3507 RVA: 0x0003C100 File Offset: 0x0003A300
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1 ptr = ref UnsafeUtility.AsRef<TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C38 RID: 3128
			public NativeList<ValueTuple<IntVector3, Entity, OccupancyLayer, bool>> occupant_list;

			// Token: 0x04000C39 RID: 3129
			private TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C3A RID: 3130
			[NativeDisableUnsafePtrRestriction]
			private unsafe TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C3B RID: 3131
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000C3C RID: 3132
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020004B7 RID: 1207
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000DB4 RID: 3508 RVA: 0x0003C121 File Offset: 0x0003A321
				public void ScheduleTimeInitialize(TileManager componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000DB5 RID: 3509 RVA: 0x0003C14C File Offset: 0x0003A34C
				public TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C3D RID: 3133
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C3E RID: 3134
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000C3F RID: 3135
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_app;

				// Token: 0x020004B8 RID: 1208
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000C40 RID: 3136
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C41 RID: 3137
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000C42 RID: 3138
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_app;
				}
			}

			// Token: 0x020004B9 RID: 1209
			// (Invoke) Token: 0x06000DB7 RID: 3511
			public unsafe delegate void RunWithoutJobSystem_00000CA8$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020004BA RID: 1210
			internal static class RunWithoutJobSystem_00000CA8$BurstDirectCall
			{
				// Token: 0x06000DBA RID: 3514 RVA: 0x0003C1A6 File Offset: 0x0003A3A6
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.Pointer == 0)
					{
						TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.DeferredCompilation, methodof(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.Pointer;
				}

				// Token: 0x06000DBB RID: 3515 RVA: 0x0003C1D4 File Offset: 0x0003A3D4
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000DBC RID: 3516 RVA: 0x0003C1EC File Offset: 0x0003A3EC
				public unsafe static void Constructor()
				{
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000DBD RID: 3517 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06000DBE RID: 3518 RVA: 0x0003C1FD File Offset: 0x0003A3FD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000CA8$BurstDirectCall()
				{
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.Constructor();
				}

				// Token: 0x06000DBF RID: 3519 RVA: 0x0003C204 File Offset: 0x0003A404
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem_00000CA8$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000C43 RID: 3139
				private static IntPtr Pointer;

				// Token: 0x04000C44 RID: 3140
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x020004BB RID: 1211
		[BurstCompile]
		[NoAlias]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_BuildOccupanciesCache_LambdaJob2 : IJobChunk
		{
			// Token: 0x06000DC0 RID: 3520 RVA: 0x0003C238 File Offset: 0x0003A438
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CPosition pos)
			{
				ValueTuple<IntVector3, Entity, OccupancyLayer, bool> valueTuple = new ValueTuple<IntVector3, Entity, OccupancyLayer, bool>(pos.Position, e, OccupancyLayer.Default, false);
				this.occupant_list.Add(in valueTuple);
			}

			// Token: 0x06000DC1 RID: 3521 RVA: 0x0003C266 File Offset: 0x0003A466
			public void ReadFromDisplayClass(ref TileManager.<>c__DisplayClass17_0 displayClass)
			{
				this.occupant_list = displayClass.occupant_list;
			}

			// Token: 0x06000DC2 RID: 3522 RVA: 0x0003C274 File Offset: 0x0003A474
			public void WriteToDisplayClass(ref TileManager.<>c__DisplayClass17_0 displayClass)
			{
				displayClass.occupant_list = this.occupant_list;
			}

			// Token: 0x06000DC3 RID: 3523 RVA: 0x0003C284 File Offset: 0x0003A484
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000DC4 RID: 3524 RVA: 0x0003C2C8 File Offset: 0x0003A4C8
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000DC5 RID: 3525 RVA: 0x0003C32C File Offset: 0x0003A52C
			public void ScheduleTimeInitialize(TileManager componentSystem, ref TileManager.<>c__DisplayClass17_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000DC6 RID: 3526 RVA: 0x0003C344 File Offset: 0x0003A544
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000DC7 RID: 3527 RVA: 0x0003C350 File Offset: 0x0003A550
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2 ptr = ref UnsafeUtility.AsRef<TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C45 RID: 3141
			public NativeList<ValueTuple<IntVector3, Entity, OccupancyLayer, bool>> occupant_list;

			// Token: 0x04000C46 RID: 3142
			private TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C47 RID: 3143
			[NativeDisableUnsafePtrRestriction]
			private unsafe TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C48 RID: 3144
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000C49 RID: 3145
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020004BC RID: 1212
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000DC8 RID: 3528 RVA: 0x0003C371 File Offset: 0x0003A571
				public void ScheduleTimeInitialize(TileManager componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000DC9 RID: 3529 RVA: 0x0003C390 File Offset: 0x0003A590
				public TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C4A RID: 3146
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C4B RID: 3147
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x020004BD RID: 1213
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000C4C RID: 3148
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C4D RID: 3149
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}

			// Token: 0x020004BE RID: 1214
			// (Invoke) Token: 0x06000DCB RID: 3531
			public unsafe delegate void RunWithoutJobSystem_00000CB1$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020004BF RID: 1215
			internal static class RunWithoutJobSystem_00000CB1$BurstDirectCall
			{
				// Token: 0x06000DCE RID: 3534 RVA: 0x0003C3D5 File Offset: 0x0003A5D5
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.Pointer == 0)
					{
						TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.DeferredCompilation, methodof(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.Pointer;
				}

				// Token: 0x06000DCF RID: 3535 RVA: 0x0003C404 File Offset: 0x0003A604
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000DD0 RID: 3536 RVA: 0x0003C41C File Offset: 0x0003A61C
				public unsafe static void Constructor()
				{
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000DD1 RID: 3537 RVA: 0x000034D0 File Offset: 0x000016D0
				public static void Initialize()
				{
				}

				// Token: 0x06000DD2 RID: 3538 RVA: 0x0003C42D File Offset: 0x0003A62D
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000CB1$BurstDirectCall()
				{
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.Constructor();
				}

				// Token: 0x06000DD3 RID: 3539 RVA: 0x0003C434 File Offset: 0x0003A634
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem_00000CB1$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					TileManager.<>c__DisplayClass_BuildOccupanciesCache_LambdaJob2.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000C4E RID: 3150
				private static IntPtr Pointer;

				// Token: 0x04000C4F RID: 3151
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
